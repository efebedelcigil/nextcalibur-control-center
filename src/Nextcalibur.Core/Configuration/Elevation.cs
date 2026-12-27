using System.Diagnostics;
using System.Runtime.InteropServices;
using System.Security.Principal;
using Nextcalibur.Core.Hardware;

namespace Nextcalibur.Core.Configuration;

/// <summary>
/// The application runs elevated, and asks for it once.
///
/// Decided by the owner on 12 September 2026, the way the vendor's software
/// does it: the process holds administrator rights for its whole life. That
/// is what reading the CPU's power through PawnIO needs, and it retires a
/// row of workarounds - the permission grant on the firmware mailbox, the
/// card-switch tasks, the elevated helper copies.
///
/// Elevation without a prompt every time is a scheduled task: one that
/// runs this executable at the highest level available, registered once
/// (that registration is the one prompt) and run on demand from then on.
/// An unelevated start - the Start menu, a pin, Velopack's restart after an
/// update - runs the task and exits; the task starts the real one. A second
/// task with a logon trigger is "start with Windows", since a <c>Run</c>
/// entry cannot start an elevated program.
/// </summary>
public static class Elevation
{
    /// <summary>The on-demand task: the executable at the highest level, no arguments.</summary>
    public const string OpenTask = @"\Nextcalibur\Open";

    /// <summary>The logon task: the same, with <c>--tray</c>, at sign-in.</summary>
    public const string StartupTask = @"\Nextcalibur\Start with Windows";

    /// <summary>Passed by the tasks so the elevated copy knows how it was started.</summary>
    public const string ViaTaskArgument = "--via-task";

    public static bool IsElevated()
    {
        using var identity = WindowsIdentity.GetCurrent();
        return new WindowsPrincipal(identity).IsInRole(WindowsBuiltInRole.Administrator);
    }

    /// <summary>
    /// Ensures the process that continues is elevated. Returns true to carry
    /// on - this process is elevated. Returns false when another process has
    /// been started to take over, or the person declined, and this one must
    /// exit without doing anything.
    /// </summary>
    public static bool EnsureElevated(string[] args, string executablePath)
    {
        if (IsElevated()) return true;

        var tray = args.Contains("--tray", StringComparer.OrdinalIgnoreCase);

        // Started by the task and still not elevated: the task cannot give
        // more than the account has (a demoted account, a policy). Running
        // the task again from here would start another copy that finds the
        // same thing and runs it again - a chain of processes with no end,
        // at every logon. So from here it is the prompt or nothing.
        var viaTask = args.Contains(ViaTaskArgument, StringComparer.OrdinalIgnoreCase);

        // This start came from the person (a click, a key), so it may bring a
        // window forward; the copy that will - the one already running, woken by
        // the task's copy - gets that right too, or Windows only flashes its button.
        AllowSetForegroundWindow(AnyProcess);

        // The icon pressed again while an earlier press is still being passed
        // on: that one is enough. On a busy disk each of these took half a
        // minute and started an elevated copy of its own (28 December 2026).
        if (!tray && !viaTask && AnotherIsAsking("Nextcalibur.Opening", TimeSpan.FromSeconds(5), out _askingTurn)) return false;

        // The prompt-free way, when the tasks exist and point at this copy.
        if (!viaTask
            && TaskPointsAt(tray ? StartupTask : OpenTask, executablePath)
            && CardSwitchTasks.Schtasks($"/run /tn \"{(tray ? StartupTask : OpenTask)}\"") == 0)
            return false;

        // The one prompt: relaunch elevated. The elevated copy registers the
        // tasks, so this is the last time.
        //
        // Only --tray is carried over. The command line of the unelevated
        // start belongs to whoever started it, and passing it on would let
        // anything running as the account choose what the elevated copy is
        // asked to do - the person seeing only Nextcalibur's own name on the
        // prompt. A quote inside an argument used to survive unquoted, which
        // is how one argument becomes two.
        try
        {
            using var process = Process.Start(new ProcessStartInfo
            {
                FileName = executablePath,
                Arguments = tray ? "--tray" : string.Empty,
                UseShellExecute = true,
                Verb = "runas",
            });
        }
        catch (System.ComponentModel.Win32Exception)
        {
            // Declined. Nothing runs; nothing to clean up.
        }
        return false;
    }

    /// <summary>Held until this process ends, so the next press sees it.</summary>
    private static Mutex? _askingTurn;

    /// <summary>
    /// True when another copy was passing on the same request and has done so.
    /// The name can be taken by anything running as the account, so it is
    /// waited for only so long: after that this copy asks for itself, and
    /// nobody can keep the application from opening by holding it.
    /// </summary>
    internal static bool AnotherIsAsking(string name, TimeSpan atMost, out Mutex? turn)
    {
        turn = null;
        try
        {
            var mutex = new Mutex(false, name);
            bool waited = false, mine;
            try
            {
                mine = mutex.WaitOne(0);
                if (!mine) { waited = true; mine = mutex.WaitOne(atMost); }
            }
            catch (AbandonedMutexException) { mine = true; }   // it ended without letting go: it had asked

            if (mine && !waited) { turn = mutex; return false; }
            if (mine) mutex.ReleaseMutex();
            mutex.Dispose();
            return mine;
        }
        catch (Exception ex) when (ex is UnauthorizedAccessException or WaitHandleCannotBeOpenedException or IOException)
        {
            return false;
        }
    }

    /// <summary>
    /// Registers (or repoints) the on-demand task. Elevated only. Idempotent:
    /// a task that already runs this executable is left alone.
    /// </summary>
    public static bool RegisterOpenTask(string executablePath)
    {
        if (!MayStartWithoutPrompt(executablePath)) return false;
        // Also re-registered when it still refuses a second run: tasks made
        // before 0.7 did ("IgnoreNew"), and see Create for what that broke.
        if (TaskPointsAt(OpenTask, executablePath) && RunsInParallel(OpenTask)) return false;
        return Create(OpenTask, executablePath, ViaTaskArgument, logon: false);
    }

    /// <summary>
    /// Whether this executable is an installed copy - one with the updater
    /// beside its <c>current\</c> folder - as opposed to a build output or
    /// a copy somebody dropped in a folder.
    /// </summary>
    public static bool IsInstalledCopy(string executablePath) =>
        InstallFolderGuard.RootOf(executablePath) is { } root
        && File.Exists(Path.Combine(root, "Update.exe"));

    /// <summary>
    /// Whether this executable may be started elevated without a prompt: an
    /// installed copy under Program Files, and nothing else.
    ///
    /// The tasks run whatever file they point at as administrator, with no
    /// question asked. That is only safe when nothing running as the
    /// account can change what the file is - and under Program Files
    /// nothing can. A folder in the profile is not enough even when its
    /// own permissions are tightened: the folder above it is the account's,
    /// and an account that may delete or rename entries in a folder may
    /// swap a hardened subfolder for another one with the same name while
    /// the application is not running. So a copy in the profile - an
    /// earlier version's install, the portable zip, a build output - is
    /// prompted at every start, which is the honest price, and the wizard
    /// puts it under Program Files for good.
    /// </summary>
    public static bool MayStartWithoutPrompt(string executablePath) =>
        IsInstalledCopy(executablePath)
        && InstallFolderGuard.RootOf(executablePath) is { } root
        && InstallFolderGuard.IsUnderProgramFiles(root);

    /// <summary>
    /// Removes any no-prompt task that points at this executable when it
    /// may not have one (see <see cref="MayStartWithoutPrompt"/>): a task
    /// registered by an earlier version for a copy in the profile. Elevated
    /// only. Returns whether anything was removed.
    /// </summary>
    public static bool RetireTasksNotAllowed(string executablePath)
    {
        if (MayStartWithoutPrompt(executablePath)) return false;
        var removed = false;
        foreach (var task in new[] { OpenTask, StartupTask })
        {
            if (!TaskPointsAt(task, executablePath)) continue;
            CardSwitchTasks.Schtasks($"/delete /tn \"{task}\" /f");
            removed = true;
        }
        return removed;
    }

    /// <summary>Whether the logon task exists and points at this executable.</summary>
    public static bool StartsWithWindows(string executablePath) => TaskPointsAt(StartupTask, executablePath);

    /// <summary>Whether the no-prompt open task exists and points at this executable.</summary>
    public static bool OpenTaskPointsAt(string executablePath) => TaskPointsAt(OpenTask, executablePath);

    /// <summary>Enables or disables start at sign-in. Elevated only.</summary>
    /// <returns>False when nothing needed changing.</returns>
    public static bool SetStartWithWindows(bool enabled, string executablePath)
    {
        if (enabled == StartsWithWindows(executablePath)) return false;
        if (!enabled) return CardSwitchTasks.Schtasks($"/delete /tn \"{StartupTask}\" /f") == 0;
        if (!MayStartWithoutPrompt(executablePath))
            throw new InvalidOperationException(Words.Get("S.Core.Startup.NotInstalled",
                "Start with Windows is for a copy installed under Program Files. This one runs from a folder " +
                "the account can change, and starting it as administrator at sign-in without a prompt would let " +
                "anything running as the account run as administrator. Install Nextcalibur with its installer " +
                "to start it with Windows."));
        return Create(StartupTask, executablePath, $"--tray {ViaTaskArgument}", logon: true);
    }

    /// <summary>Removes both tasks. Elevated only; part of the uninstall.</summary>
    public static void RemoveTasks()
    {
        CardSwitchTasks.Schtasks($"/delete /tn \"{OpenTask}\" /f");
        CardSwitchTasks.Schtasks($"/delete /tn \"{StartupTask}\" /f");
    }

    /// <summary>Whether a task exists whose command is this executable - so a moved or updated copy re-registers.</summary>
    private static bool TaskPointsAt(string task, string executablePath)
    {
        var xml = CardSwitchTasks.SchtasksOutput($"/query /tn \"{task}\" /xml");
        // schtasks writes the path XML-escaped; compare like with like, or a
        // folder with an ampersand in its name never matches and every
        // start asks for elevation again.
        return xml is not null && xml.Contains($"<Command>{Xml(executablePath)}</Command>", StringComparison.OrdinalIgnoreCase);
    }

    /// <summary>
    /// The three characters a text node cannot carry, escaped - a path can
    /// have an ampersand. Only those three: schtasks writes quotes and
    /// apostrophes back as they are, and the comparison must match its output.
    /// </summary>
    private static string Xml(string text) => text.Replace("&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;");

    /// <summary>
    /// The Task Scheduler folder, or null when there is none. The missing
    /// folder comes back as HRESULT 0x80070002, which the COM binder turned
    /// into a COMException on .NET 8 and into a FileNotFoundException on .NET
    /// 10 - uncaught, it ended the process on the first start of every fresh
    /// install (the sandbox, 23 September 2026), where \Nextcalibur does
    /// not exist yet.
    /// </summary>
    internal static dynamic? TryGetFolder(dynamic service, string path)
    {
        try
        {
            return service.GetFolder(path);
        }
        catch (Exception ex) when (ex is COMException or FileNotFoundException or DirectoryNotFoundException)
        {
            return null;
        }
    }

    /// <summary>
    /// Registers the task through the Task Scheduler's own interface, with
    /// the definition handed over in memory. It used to be written to a
    /// file in the account's temporary folder and given to schtasks by
    /// path; anything running as the account could have rewritten that
    /// file between the write and the read, and registered a task of its
    /// own choosing at the highest level.
    /// </summary>
    /// <summary>
    /// Whether a task lets a second run start while one is running. The
    /// on-demand task has to: the copy it started stays running for as long
    /// as the application does, and with "IgnoreNew" a second start - the
    /// desktop icon pressed while the window was in the tray - was dropped
    /// by Windows without a word, so the window never came forward (the
    /// owner's report, 14 October 2026). The second copy only finds the first
    /// and asks it to show its window, then exits.
    /// </summary>
    private static bool RunsInParallel(string task)
    {
        var slash = task.LastIndexOf('\\');
        try
        {
            var type = Type.GetTypeFromProgID("Schedule.Service");
            if (type is null) return true;
            dynamic service = Activator.CreateInstance(type)!;
            service.Connect();
            dynamic registered = service.GetFolder(slash <= 0 ? "\\" : task[..slash]).GetTask(task[(slash + 1)..]);
            const int parallel = 0;   // TASK_INSTANCES_PARALLEL
            return (int)registered.Definition.Settings.MultipleInstances == parallel;
        }
        catch (Exception ex) when (ex is COMException or InvalidOperationException or UnauthorizedAccessException or IOException or Microsoft.CSharp.RuntimeBinder.RuntimeBinderException)
        {
            return true;   // cannot tell: leave the task as it is
        }
    }

    private static bool Create(string task, string executablePath, string arguments, bool logon)
    {
        var sid = WindowsIdentity.GetCurrent().User?.Value;
        if (sid is null) return false;

        var trigger = logon
            ? $"""
                  <Triggers>
                    <LogonTrigger>
                      <Enabled>true</Enabled>
                      <UserId>{sid}</UserId>
                    </LogonTrigger>
                  </Triggers>
              """
            : "  <Triggers />";

        var xml = $"""
            <?xml version="1.0" encoding="UTF-16"?>
            <Task version="1.4" xmlns="http://schemas.microsoft.com/windows/2004/02/mit/task">
              <RegistrationInfo>
                <Description>Starts Nextcalibur with the rights it runs with, without a prompt. Registered by Nextcalibur; removed by its uninstaller.</Description>
              </RegistrationInfo>
            {trigger}
              <Principals>
                <Principal id="Author">
                  <UserId>{sid}</UserId>
                  <LogonType>InteractiveToken</LogonType>
                  <RunLevel>HighestAvailable</RunLevel>
                </Principal>
              </Principals>
              <Settings>
                <AllowStartOnDemand>true</AllowStartOnDemand>
                <DisallowStartIfOnBatteries>false</DisallowStartIfOnBatteries>
                <StopIfGoingOnBatteries>false</StopIfGoingOnBatteries>
                <ExecutionTimeLimit>PT0S</ExecutionTimeLimit>
                <MultipleInstancesPolicy>Parallel</MultipleInstancesPolicy>
                <StartWhenAvailable>false</StartWhenAvailable>
                <Hidden>false</Hidden>
              </Settings>
              <Actions Context="Author">
                <Exec>
                  <Command>{Xml(executablePath)}</Command>
                  <Arguments>{Xml(arguments)}</Arguments>
                  <WorkingDirectory>{Xml(Path.GetDirectoryName(executablePath) ?? string.Empty)}</WorkingDirectory>
                </Exec>
              </Actions>
            </Task>
            """;

        var slash = task.LastIndexOf('\\');
        var folderPath = slash <= 0 ? "\\" : task[..slash];
        var name = task[(slash + 1)..];
        try
        {
            var type = Type.GetTypeFromProgID("Schedule.Service") ?? throw new InvalidOperationException("The Task Scheduler is not available.");
            dynamic service = Activator.CreateInstance(type)!;
            service.Connect();
            dynamic folder = TryGetFolder(service, folderPath)
                ?? service.GetFolder("\\").CreateFolder(folderPath.TrimStart('\\'));
            dynamic definition = service.NewTask(0);
            definition.XmlText = xml;
            const int createOrUpdate = 6;         // TASK_CREATE_OR_UPDATE
            const int interactiveToken = 3;       // TASK_LOGON_INTERACTIVE_TOKEN
            folder.RegisterTaskDefinition(name, definition, createOrUpdate, null, null, interactiveToken, null);
            return true;
        }
        catch (Exception ex) when (ex is COMException or InvalidOperationException or UnauthorizedAccessException or IOException or Microsoft.CSharp.RuntimeBinder.RuntimeBinderException)
        {
            Log.Warn("tasks", $"Could not register {task}: {ex.Message}");
            return false;
        }
    }

    private const uint AnyProcess = unchecked((uint)-1);   // ASFW_ANY

    [System.Runtime.InteropServices.DllImport("user32.dll")]
    private static extern bool AllowSetForegroundWindow(uint processId);
}
