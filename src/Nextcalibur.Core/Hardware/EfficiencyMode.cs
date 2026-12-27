using System.Diagnostics;
using System.Runtime.InteropServices;

namespace Nextcalibur.Core.Hardware;

/// <summary>
/// Windows' "Efficiency mode" for a process - the one Task Manager offers:
/// EcoQoS (the processor runs it at its most efficient clocks), its timer
/// requests ignored, and the lowest priority. Nothing is ended and nothing
/// lasts: a process that restarts starts without it (Nextcalibur sets it
/// again for the programs on the person's list). For the programs that keep the
/// machine busy while nobody uses it (the owner's ask of 14 October 2026:
/// LG's OnScreen Control was at 2% of a core all day), and only for the ones
/// the person picks.
/// </summary>
public static class EfficiencyMode
{
    /// <summary>Puts a process into Efficiency mode, or takes it out. False when Windows refuses.</summary>
    public static bool Set(int pid, bool on)
    {
        var handle = OpenProcess(ProcessSetInformation | ProcessQueryLimitedInformation, false, pid);
        if (handle == IntPtr.Zero) return false;
        try
        {
            var state = new PowerThrottlingState
            {
                Version = 1,
                // Off is nothing controlled - Windows decides again. Controlled
                // with the state off would be "never throttle this one".
                ControlMask = on ? ExecutionSpeed | IgnoreTimerResolution : 0,
                StateMask = on ? ExecutionSpeed | IgnoreTimerResolution : 0,
            };
            var ok = SetProcessInformation(handle, ProcessPowerThrottling, ref state, Marshal.SizeOf<PowerThrottlingState>());
            ok &= SetPriorityClass(handle, on ? IdlePriorityClass : NormalPriorityClass);
            return ok;
        }
        finally
        {
            CloseHandle(handle);
        }
    }

    /// <summary>Every running process by this name, into Efficiency mode or out; how many were changed.</summary>
    public static int SetByName(string processName, bool on)
    {
        var changed = 0;
        foreach (var p in Process.GetProcessesByName(processName))
        {
            using (p)
            {
                if (Set(p.Id, on)) changed++;
            }
        }
        return changed;
    }

    /// <summary>Whether any process by this name has a window: then somebody uses the program.</summary>
    public static bool HasWindow(string processName)
    {
        var found = false;
        foreach (var p in Process.GetProcessesByName(processName))
        {
            using (p)
            {
                try { found |= p.MainWindowHandle != IntPtr.Zero; }
                catch (InvalidOperationException) { }   // gone in between
            }
        }
        return found;
    }

    private const int ProcessPowerThrottling = 4;
    private const uint ExecutionSpeed = 0x1, IgnoreTimerResolution = 0x4;
    private const uint ProcessSetInformation = 0x0200, ProcessQueryLimitedInformation = 0x1000;
    private const uint IdlePriorityClass = 0x40, NormalPriorityClass = 0x20;

    [StructLayout(LayoutKind.Sequential)]
    private struct PowerThrottlingState
    {
        public uint Version;
        public uint ControlMask;
        public uint StateMask;
    }

    [DllImport("kernel32.dll", SetLastError = true)]
    private static extern IntPtr OpenProcess(uint access, bool inherit, int pid);

    [DllImport("kernel32.dll", SetLastError = true)]
    private static extern bool SetProcessInformation(IntPtr process, int infoClass, ref PowerThrottlingState info, int size);

    [DllImport("kernel32.dll", SetLastError = true)]
    private static extern bool SetPriorityClass(IntPtr process, uint priorityClass);

    [DllImport("kernel32.dll")]
    private static extern bool CloseHandle(IntPtr handle);
}

/// <summary>
/// The automatic side of Efficiency mode: which programs a scan while nobody
/// uses the machine may put into it by itself. Careful by design - a program
/// is picked only when it is a background one (no window of its own: never
/// what the person is using), busy on two scans in a row, never a program the
/// person took out, and at most a few at a time. Windows itself, drivers,
/// security software and input helpers never reach the scan's list at all
/// (see <see cref="TestPreflight"/>).
/// </summary>
public static class IdleLoadPicker
{
    /// <summary>Share of the whole processor (all threads) a program must hold on both scans.</summary>
    public const double AutoCpuPercent = 1.0;

    /// <summary>
    /// From this many cores on, all its processes together, a program is
    /// working - a computation, an export, a build left running - and slowing
    /// it down is the last thing its owner wants. One that does it for nothing
    /// is <see cref="RunawayWatch"/>'s to name.
    /// </summary>
    public const double AutoWorkCores = 0.5;

    /// <summary>At most this many programs are added by one scan.</summary>
    public const int MostPerScan = 3;

    /// <summary>
    /// Whether the automatic side works in a mode (the owner's rule of 28
    /// December 2026): Power Saver and Balanced each by its own switch, and
    /// never in Gaming, Performance or on a plan that is none of the modes'.
    /// </summary>
    public static bool AppliesIn(Power.SystemMode? mode, bool inPowerSaver, bool inBalanced) => mode switch
    {
        Power.SystemMode.Office => inPowerSaver,
        Power.SystemMode.Balanced => inBalanced,
        _ => false,
    };

    /// <summary>The names to put into Efficiency mode now, given this scan and the one before it.</summary>
    public static IReadOnlyList<string> Choose(
        IEnumerable<RunningItem> previous, IEnumerable<RunningItem> now,
        IEnumerable<string> alreadyOn, IEnumerable<string> excluded, int? processors = null)
    {
        previous = previous.ToList();
        now = now.ToList();
        var work = AutoWorkCores / (processors ?? Environment.ProcessorCount) * 100;

        // Judged by the program, not the process: Efficiency mode is set on
        // every process by the name, so a window on one, or work spread over
        // several, counts for all of them.
        static IEnumerable<IGrouping<string, RunningItem>> Programs(IEnumerable<RunningItem> items) =>
            items.Where(i => i.Kind != RunningKind.Service)
                 .Select(i => (Name: Power.ProgramRules.Normalise(i.Name), Item: i))
                 .Where(i => i.Name is not null)
                 .GroupBy(i => i.Name!, i => i.Item, StringComparer.OrdinalIgnoreCase);
        var inUse = Programs(previous).Concat(Programs(now))
            .Where(g => g.Any(i => i.Kind != RunningKind.Background) || g.Sum(i => i.CpuPercent) >= work)
            .Select(g => g.Key);

        static IEnumerable<(string Name, int Pid, double Cpu)> Busy(IEnumerable<RunningItem> items) =>
            items.Where(i => i.Kind == RunningKind.Background && i.CpuPercent >= AutoCpuPercent)
                 .Select(i => (Name: Power.ProgramRules.Normalise(i.Name), i.Pid, Cpu: i.CpuPercent))
                 .Where(i => i.Name is not null)
                 .Select(i => (i.Name!, i.Pid, i.Cpu));

        var skip = new HashSet<string>(alreadyOn.Concat(excluded).Concat(inUse), StringComparer.OrdinalIgnoreCase);
        var before = Busy(previous).Select(b => b.Pid).ToHashSet();
        return Busy(now)
            .Where(b => before.Contains(b.Pid) && !skip.Contains(b.Name)
                        && !b.Name.Contains("Nextcalibur", StringComparison.OrdinalIgnoreCase))
            .GroupBy(b => b.Name, StringComparer.OrdinalIgnoreCase)
            .Select(g => (Name: g.Key, Cpu: g.Sum(x => x.Cpu)))
            .OrderByDescending(b => b.Cpu)
            .Take(MostPerScan)
            .Select(b => b.Name)
            .ToList();
    }
}
