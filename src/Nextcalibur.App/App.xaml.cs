using System.ComponentModel;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices;
using System.Windows;
using Nextcalibur.Core.Configuration;
using Nextcalibur.Core.Hardware;
using Nextcalibur.Core.Power;
using Velopack;

namespace Nextcalibur.App;

public partial class App : Application
{
    /// <summary>
    /// Names for the single-instance handshake. Both are per-session rather than
    /// global: two people signed in at once should each get their own window,
    /// not fight over one.
    /// </summary>
    private const string InstanceMutexName = "Nextcalibur.SingleInstance";
    private const string ShowWindowEventName = "Nextcalibur.ShowWindow";

    private static Mutex? _instanceLock;

    /// <summary>
    /// The single-instance lock, and what to do when it cannot be had.
    ///
    /// The name lives in the session's own namespace, where anything running
    /// as this account can create it first - with a security descriptor that
    /// refuses everyone, if it likes. Believing that blindly would hand any
    /// unprivileged process a way to stop this application from ever
    /// starting. So a lock that cannot be taken is only believed when there
    /// is another copy of this application actually running; otherwise the
    /// name has been squatted and the start goes ahead without it.
    /// </summary>
    private static Mutex? TakeInstanceLock(out bool isFirst)
    {
        try
        {
            var mutex = new Mutex(initiallyOwned: true, InstanceMutexName, out isFirst);
            if (isFirst) return mutex;
            mutex.Dispose();
            if (AnotherCopyIsRunning()) return null;
            Log.Warn("start", "The single-instance name was already taken, and no other copy is running: starting anyway");
        }
        catch (Exception ex) when (ex is UnauthorizedAccessException or WaitHandleCannotBeOpenedException or IOException)
        {
            Log.Warn("start", "The single-instance name is held by something that will not share it: " + ex.Message);
            if (AnotherCopyIsRunning()) { isFirst = false; return null; }
        }

        // Squatted, or held by something that is not us. Start anyway.
        isFirst = true;
        return null;
    }

    private static bool AnotherCopyIsRunning()
    {
        try
        {
            var mine = Environment.ProcessId;
            var others = false;
            foreach (var process in Process.GetProcessesByName("Nextcalibur"))
            {
                // Each one is a handle; the question is answered by their
                // existence, not by anything inside them.
                if (process.Id != mine) others = true;
                process.Dispose();
            }
            return others;
        }
        catch (Exception ex) when (ex is InvalidOperationException or Win32Exception)
        {
            return false;
        }
    }

    /// <summary>
    /// Asks this process, elevated, to undo the two machine-wide changes.
    /// Reached only from the uninstall hook, after the person has said yes.
    /// </summary>
    public const string CleanUpArgument = "--remove-system-changes";

    /// <summary>With <see cref="CleanUpArgument"/>: take the tasks and the permission, leave the power repair.</summary>
    public const string KeepRepairArgument = "--keep-repair";

    /// <summary>
    /// With <see cref="CleanUpArgument"/>: also uninstall one dependency, named
    /// by its <see cref="Nextcalibur.Core.Dependencies.Dependency.Id"/> in the
    /// next argument. Repeated once per dependency the person agreed to remove.
    /// </summary>
    public const string RemoveDependencyArgument = "--remove-dependency";

    /// <summary>
    /// The Inno Setup uninstaller's way in: the same questions and the same
    /// removal as Velopack's uninstall hook - the power plans, the repairs
    /// and each dependency asked about - from an uninstaller that is already
    /// elevated. Before this, Inno's uninstaller called
    /// <see cref="CleanUpArgument"/> directly, which undid the repairs
    /// without asking and never offered to remove PawnIO.
    /// </summary>
    public const string UninstallFromSetupArgument = "--uninstall-from-setup";

    /// <summary>Setup's machine scan: records the verdict and answers it in the exit code.</summary>
    public const string ScanArgument = "--scan";

    /// <summary>With <see cref="UninstallFromSetupArgument"/>: the person chose to keep settings and logs.</summary>
    public const string KeepSettingsArgument = "--keep-settings";

    /// <summary>
    /// Velopack runs this executable with one of its own switches for the
    /// install, update and uninstall hooks. Those runs must not elevate:
    /// the uninstall hook in particular was being handed to the scheduled
    /// task, which started an ordinary copy of the application in the
    /// middle of the uninstall and never ran the hook at all.
    /// </summary>
    private static bool IsVelopackHook(string[] args) =>
        args.Any(a => a.StartsWith("--veloapp-", StringComparison.OrdinalIgnoreCase));

    private static void HardenSearchPaths()
    {
        try { Directory.SetCurrentDirectory(AppContext.BaseDirectory); }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or ArgumentException) { }
        // LOAD_LIBRARY_SEARCH_DEFAULT_DIRS: the application's folder, the
        // system folder, and folders added with AddDllDirectory - never the
        // current directory, never PATH.
        try { SetDefaultDllDirectories(0x00001000); }
        catch (Exception ex) when (ex is EntryPointNotFoundException or DllNotFoundException) { }
    }

    [DllImport("kernel32.dll", SetLastError = true, ExactSpelling = true)]
    private static extern bool SetDefaultDllDirectories(uint flags);

    [STAThread]
    public static void Main(string[] args)
    {
        // This process runs elevated. Two places Windows would otherwise look
        // in for things this process asks for by name are the account's to
        // fill: the current directory (inherited from whatever unelevated
        // thing started this) and PATH. Neither is searched from here on -
        // libraries come from the application's folder and the system's,
        // and the current directory is the application's own.
        HardenSearchPaths();

        // First, before anything that can fail: everything from here to the
        // window - elevation, the settings, the retirement pass, the tasks,
        // the first run - used to run before these were registered, and a
        // fault there ended the process without a line anywhere (seen in the
        // sandbox, 23 September 2026: started, logged its start, and nothing).
        AppDomain.CurrentDomain.UnhandledException += (_, e) =>
        {
            // The last lines: what killed it, and a note in the session marker
            // so the next start can say so and, if it keeps happening, start safe.
            Log.Fatal("crash", $"Unhandled exception; terminating {e.IsTerminating}", e.ExceptionObject as Exception);
            CrashGuard.RecordFault(e.ExceptionObject as Exception);
        };
        TaskScheduler.UnobservedTaskException += (_, e) =>
        {
            Log.Error("task", "Unobserved task exception", e.Exception);
            e.SetObserved();
        };

        // One taskbar identity, claimed before anything can create a window -
        // Velopack's hooks included, since they may show one.
        AppIdentity.Claim();

        // The application runs elevated. An unelevated start hands over to
        // the scheduled task (no prompt) or to a relaunch (one prompt), and
        // exits. Helper modes below are already elevated when they run.
        var self = Environment.ProcessPath;
        if (self is not null && !args.Contains(CleanUpArgument) && !args.Contains(UninstallFromSetupArgument)
            && !args.Contains(CardSwitchTasks.Argument) && !args.Contains(ScanArgument) && !IsVelopackHook(args)
            && !Elevation.EnsureElevated(args, self))
            return;

        // The protected folder before anything reads or logs into it, with
        // its permissions checked and put back. Unelevated (a Velopack hook)
        // this only looks. See Security.ProtectedStore.
        Nextcalibur.Core.Security.ProtectedStore.EnsureFolder();

        // The words, before anything can show one: the uninstall hook and
        // the first-run repair ask their questions before the window exists.
        // Read before the uninstall removes the settings file.
        Strings.Apply(Strings.Initial(AppSettings.Load()));
        Nextcalibur.Core.Words.Resolver = Strings.TryGet;   // the library's words come from the same dictionaries
        Log.Info("language", $"Words in {Strings.Current}");

        // A short-lived elevated copy of the application doing the uninstall's
        // machine-wide work and exiting. It must not run installer hooks, take
        // the single-instance mutex, or put a second icon in the notification area.
        //
        // Elevated only, and not because it needs the rights: this switch
        // deletes the shortcuts, the registry entry and the install folder,
        // and it asks nobody. Anything running as the account could have
        // started the application with it and taken the installation apart.
        if (args.Contains(CleanUpArgument))
        {
            if (!Elevation.IsElevated()) return;
            Footprint.RemoveMachineTraces(removeRepair: !args.Contains(KeepRepairArgument));
            // The settings live where only administrators can write, so the
            // unelevated uninstall hook cannot take them; this does.
            if (!args.Contains(KeepSettingsArgument)) Footprint.RemoveUserTraces();
            for (var i = 0; i + 1 < args.Length; i++)
            {
                if (args[i] != RemoveDependencyArgument) continue;
                var id = args[i + 1];
                foreach (var dependency in Nextcalibur.Core.Dependencies.DependencyManager.All)
                    if (dependency.Id == id && dependency.MayBeRemoved && dependency.InstalledVersion() is not null)
                        dependency.Uninstall();
            }
            FinishUninstall(self);
            Environment.Exit(0);
            return;
        }

        // Elevated only, for the same reason as the switch above.
        if (args.Contains(UninstallFromSetupArgument))
        {
            if (!Elevation.IsElevated()) return;
            CleanUpOnUninstall(keepSettings: args.Contains(KeepSettingsArgument));
            Environment.Exit(0);
            return;
        }

        // Run by Setup after installing: which parts of the application this
        // machine may have, kept for every later start to compare with, and
        // said in the exit code - 0 everything, 1 readings only, 2 nothing -
        // so the wizard can tell the person before they ever open it.
        if (args.Contains(ScanArgument))
        {
            if (!Elevation.IsElevated()) { Environment.Exit(3); return; }
            var verdict = MachineScan.RunAndRecord("setup", typeof(App).Assembly.GetName().Version?.ToString(3) ?? "");
            Log.Info("support", $"Setup scan: {verdict.Level}: {string.Join(" | ", verdict.Reasons)}");
            Environment.Exit(verdict.Level switch { SupportLevel.Supported => 0, SupportLevel.ReadOnly => 1, _ => 2 });
            return;
        }

        // Run by the scheduled task, already elevated: switch the card and go.
        // No window, no mutex, no tray icon - this copy lives for a second.
        var cardIndex = Array.IndexOf(args, CardSwitchTasks.Argument);
        if (cardIndex >= 0 && cardIndex + 1 < args.Length)
        {
            if (!Elevation.IsElevated()) return;
            var enable = string.Equals(args[cardIndex + 1], "on", StringComparison.OrdinalIgnoreCase);
            Environment.Exit(GpuModeService.RunPnputil(enable) ? 0 : 1);
            return;
        }

        // Velopack takes over the process during install, update and uninstall
        // hooks, so this must run before any UI is created.
        var afterUpdate = false;
        VelopackApp.Build()
            .OnFirstRun(_ => FirstRun())
            .OnRestarted(_ => afterUpdate = true)
            .OnBeforeUninstallFastCallback(_ => CleanUpOnUninstall())
            .Run();

        // One copy at a time. Two would drive the same firmware mailbox and put
        // two icons in the notification area, and the mailbox holds one command
        // at a time — a write from one can land between another's, which is the
        // failure the lighting code takes a lock to avoid within a process.
        _instanceLock = TakeInstanceLock(out var isFirst);
        if (!isFirst)
        {
            // Someone asked for the application while it was already running,
            // most likely from the Start menu with the window in the tray. Ask
            // the copy that is running to show itself, rather than dying
            // silently and looking like nothing happened.
            WakeRunningInstance();
            return;
        }

        if (!args.Contains("--tray", StringComparer.OrdinalIgnoreCase)
            && !args.Contains(UpdateService.StayHiddenArgument, StringComparer.OrdinalIgnoreCase))
            StartingNotice.Begin(atOnce: afterUpdate, dark: new ThemeService { Preference = AppSettings.Load().Theme }.Resolved != Theme.Light);

        // Once, what earlier versions left in the profile is carried over
        // into the protected folder. See Security.ProtectedStore.
        Footprint.MoveSettingsOutOfProfile();

        Log.Start("Nextcalibur", typeof(App).Assembly.GetName().Version?.ToString(3) ?? "?");
        Nextcalibur.Core.Security.AuditLog.AppVersion = typeof(App).Assembly.GetName().Version?.ToString(3) ?? "?";
        // Did the last run end cleanly? A loop of early crashes makes this a safe start (see CrashGuard).
        CrashGuard.Begin(typeof(App).Assembly.GetName().Version?.ToString(3) ?? "?");

        // The retirement pass cleans up traces of features that have been dropped in this
        // or earlier versions (see Footprint.RetireOldVersions and docs/BRIEF.md §32).
        var retired = Footprint.RetireOldVersions(executablePath: self);
        Log.Info("start", $"Retirement pass: {retired.Count} trace(s) removed");

        // Elevated now. The on-demand task is what makes the next start
        // prompt-free; registering it is idempotent and costs a schtasks call.
        // Only a copy under Program Files gets one.
        if (self is not null)
        {
            // Before the task: an uninstall that stopped after handing the
            // folder to the account left it writable. See InstallFolderGuard.Reclaim.
            try
            {
                if (InstallFolderGuard.RootOf(self) is { } pfRoot && InstallFolderGuard.Reclaim(pfRoot))
                    Log.Warn("install", $"Took back the account's write access to {pfRoot}, left by an unfinished uninstall");
            }
            catch (Exception ex) when (ex is UnauthorizedAccessException or IOException or InvalidOperationException or System.Security.SecurityException)
            {
                Log.Warn("install", "Could not check the install folder's permissions: " + ex.Message);
            }

            Log.Info("start", Elevation.RegisterOpenTask(self) ? "No-prompt task registered" : "No-prompt task already in place, or not allowed for this copy");
            Footprint.EnsureUninstallRegistration(self);

            // An installed copy in the profile (the earlier versions' place)
            // is put out of the account's reach; see InstallFolderGuard. Only
            // an installed copy - a development build's output folder must
            // stay writable to the person building it.
            try
            {
                if (InstallFolderGuard.RootOf(self) is { } root
                    && File.Exists(System.IO.Path.Combine(root, "Update.exe"))
                    && InstallFolderGuard.Harden(root))
                    Log.Info("install", $"Protected the install folder against the account: {root}");
            }
            catch (Exception ex) when (ex is UnauthorizedAccessException or IOException or InvalidOperationException or System.Security.SecurityException)
            {
                Log.Warn("install", "Could not protect the install folder: " + ex.Message);
            }
        }

        // The wizard's install: Velopack's Setup ran silently and never
        // launched us, so its first-run hook never fires. The wizard leaves
        // a marker beside the executable instead; that is the first run.
        if (self is not null && FirstRunMarker(self) is { } marker && File.Exists(marker))
        {
            Log.Info("first-run", "Marker from the installer found");
            FirstRun();
        }

        // Drawn by the processor, not the graphics card. A window this size with
        // nothing moving gains nothing from the card, and for it Windows loaded
        // the whole NVIDIA driver into this process: 30 MB, and a reason to keep
        // awake a card this application is meant to let sleep. Measured on 28
        // December 2026: nothing at rest either way, pages and scrolling as smooth.
        System.Windows.Media.RenderOptions.ProcessRenderMode = System.Windows.Interop.RenderMode.SoftwareOnly;

        var app = new App();
        app.InitializeComponent();
        var faultsThisMinute = 0;
        var faultMinute = DateTime.MinValue;
        app.DispatcherUnhandledException += (_, e) =>
        {
            // On the interface thread a fault is logged and shown, and the
            // application goes on: one bad click must not take the tray
            // icon and the temperature warning with it.
            //
            // But a timer that faults every tick would raise a dialogue every
            // tick and fill the log for as long as the machine is up. So:
            // the dialogue once a minute, the log line for the first few in a
            // minute and one saying how many were dropped.
            var minute = DateTime.UtcNow.Date.AddMinutes((int)DateTime.UtcNow.TimeOfDay.TotalMinutes);
            if (minute != faultMinute) { faultMinute = minute; faultsThisMinute = 0; }
            faultsThisMinute++;

            if (faultsThisMinute <= 5)
                Log.Error("ui", "Unhandled exception on the interface thread", e.Exception);
            else if (faultsThisMinute == 6)
                Log.Error("ui", "More of the same this minute; not logging each");

            StartingNotice.Done();
            if (faultsThisMinute == 1)
                Dialogs.Warn(Strings.Get("S.Fault.Title"),
                    Strings.Get("S.Fault.Body") + Environment.NewLine + Environment.NewLine + e.Exception.Message);
            e.Handled = true;
        };
        ListenForWakeRequests(app);
        app.Run();
        StartingNotice.Done();
        CrashGuard.End();

        _instanceLock?.ReleaseMutex();
        _instanceLock?.Dispose();
    }

    /// <summary>Signals the running copy to bring its window forward.</summary>
    private static void WakeRunningInstance()
    {
        try
        {
            using var wake = EventWaitHandle.OpenExisting(ShowWindowEventName);
            wake.Set();
        }
        catch (WaitHandleCannotBeOpenedException)
        {
            // The other copy is starting or stopping and has no handle yet.
            // Nothing useful to do; it is about to have a window of its own.
        }
        catch (UnauthorizedAccessException)
        {
            // A copy running as another user. Not ours to talk to.
        }
    }

    /// <summary>
    /// Waits for another copy to ask us to show ourselves.
    ///
    /// A background thread rather than a timer: it costs nothing while nothing
    /// happens, which is the normal case for the whole life of the process.
    /// </summary>
    private static void ListenForWakeRequests(Application app)
    {
        EventWaitHandle wake;
        try
        {
            wake = new EventWaitHandle(false, EventResetMode.AutoReset, ShowWindowEventName);
        }
        catch (Exception ex) when (ex is UnauthorizedAccessException or WaitHandleCannotBeOpenedException)
        {
            // Same story as the instance lock: the name is the session's and
            // anything as this account can take it. Without it, opening the
            // window from a second start does not work; everything else does.
            Log.Warn("start", "The wake event could not be created: " + ex.Message);
            return;
        }

        var listener = new Thread(() =>
        {
            try
            {
                while (true)
                {
                    if (!wake.WaitOne()) break;
                    if (app.Dispatcher.HasShutdownStarted || app.Dispatcher.HasShutdownFinished) break;
                    try
                    {
                        app.Dispatcher.Invoke(() =>
                        {
                            if (app.MainWindow is not { } window) return;
                            window.Show();
                            window.WindowState = WindowState.Normal;
                            window.Activate();
                            // Brought to the top for a moment: Activate alone can leave
                            // a window behind the one in front, with only its button flashing.
                            window.Topmost = true;
                            window.Topmost = false;
                            window.Focus();
                            Log.Info("wake", "Asked to show the window: shown");
                        });
                    }
                    catch (Exception ex) when (ex is OperationCanceledException or InvalidOperationException)
                    {
                        break;
                    }
                    catch (Exception ex) when (ex is not OutOfMemoryException)
                    {
                        // Showing the window failed for some other reason: logged, and
                        // the listener keeps listening rather than taking the process down.
                        Log.Error("wake", "Could not bring the window forward", ex);
                    }
                }
            }
            catch (Exception ex) when (ex is ObjectDisposedException or ThreadAbortException)
            {
            }
            finally
            {
                wake.Dispose();
            }
        })
        {
            IsBackground = true,
            Name = "Nextcalibur wake listener",
        };

        listener.Start();
    }

    /// <summary>
    /// Takes Nextcalibur's changes back off the machine as it is uninstalled.
    ///
    /// Written against what the vendor's own uninstaller does. That one is
    /// thorough - files, driver, service, scheduled task, power plans, its
    /// registry keys, all gone - and then leaves a single permission behind on
    /// the machine for ever. Weeks later that leftover is what silently stopped
    /// every reading here.
    ///
    /// So: leave nothing. But ask first about anything somebody might want to
    /// keep, because the power-mode repair is a fix to Windows rather than a
    /// part of this application, and quietly undoing it on the way out would
    /// leave a machine worse than it was found.
    ///
    /// Velopack kills this callback after thirty seconds. Everything that needs
    /// no permission is therefore done first and without asking, and the
    /// question that remains has a safe default: no answer means keep, because
    /// an unanswered dialogue must not undo a repair.
    /// </summary>
    private static void CleanUpOnUninstall(bool keepSettings = false)
    {
        Log.Info("uninstall", "Uninstall hook running");
        if (keepSettings) Footprint.RemoveRunEntry();
        else Footprint.RemoveUserTraces();

        var present = Footprint.Survey().Where(t => t.Present).ToList();
        var ours = present.Where(t => !t.KeepingIsReasonable).ToList();       // tasks, permission: always go
        var keepable = present.Where(t => t.KeepingIsReasonable).ToList();    // plans, the repair: asked

        // The owner's rule: the uninstall leaves nothing of ours behind and
        // does not ask about that; it asks only about what somebody may
        // want to keep - the power plans, which show in Windows' own power
        // options, and the repair, which fixes a Windows fault whether or
        // not this is installed.
        var removeKeepable = keepable.Count > 0 && Dialogs.Ask(Strings.Get("S.Uninstall.KeepTitle"),
            Strings.Get("S.Uninstall.KeepBody", string.Join(Environment.NewLine, keepable.Select(t => "    - " + t.Name))),
            defaultNo: true);

        if (removeKeepable) Footprint.RemoveOwnPowerPlans();

        // The dependencies, a question each: a driver another program may be
        // using is not removed on a nod, and there may be several one day.
        var dependenciesToRemove = new List<Nextcalibur.Core.Dependencies.Dependency>();
        foreach (var dependency in Nextcalibur.Core.Dependencies.DependencyManager.All)
        {
            // The .NET runtime is not ours to take away: every other .NET
            // application on the machine is using it, and we are the ones
            // who asked for it in the first place.
            if (!dependency.MayBeRemoved) continue;
            if (dependency.InstalledVersion() is null) continue;
            if (Dialogs.Ask(Strings.Get("S.Uninstall.DependencyTitle", dependency.Name),
                    Strings.Get("S.Uninstall.DependencyBody", dependency.Name, dependency.Purpose),
                    defaultNo: true))
                dependenciesToRemove.Add(dependency);
        }

        var needsElevation = ours.Any(t => t.NeedsElevation) || (removeKeepable && keepable.Any(t => t.NeedsElevation)) || dependenciesToRemove.Count > 0;
        if (!needsElevation) return;

        if (MailboxAccess.IsElevated())
        {
            Footprint.RemoveMachineTraces(removeRepair: removeKeepable);
            foreach (var dependency in dependenciesToRemove) dependency.Uninstall();
            FinishUninstall(Environment.ProcessPath);
            return;
        }

        try
        {
            var self = Environment.ProcessPath;
            if (self is null) return;
            using var elevated = Process.Start(new ProcessStartInfo
            {
                FileName = self,
                Arguments = string.Join(' ', new[]
                    {
                        CleanUpArgument,
                        removeKeepable ? null : KeepRepairArgument,
                    }
                    .Concat(dependenciesToRemove.Select(d => $"{RemoveDependencyArgument} {d.Id}"))
                    .Where(a => a is not null)),
                UseShellExecute = true,
                Verb = "runas",
            });
            elevated?.WaitForExit(15000);
        }
        catch (Win32Exception)
        {
            Log.Warn("uninstall", "Elevation declined; the scheduled tasks and the permission stay");
        }
    }
    /// <summary>
    /// What Velopack's uninstaller leaves when the copy lived under Program
    /// Files: the folder (it runs as the account and cannot delete there)
    /// and, having stopped at that, the shortcuts. This helper is elevated,
    /// so it takes the shortcuts now and leaves a script to take the folder
    /// once the uninstaller - which runs from inside it - has exited. Seen
    /// in the sandbox 12 September 2026: folder, desktop and Start-menu
    /// shortcuts all still there after "uninstall".
    /// </summary>
    private static void FinishUninstall(string? self)
    {
        if (self is null || InstallFolderGuard.RootOf(self) is not { } root) return;
        if (!File.Exists(System.IO.Path.Combine(root, "Update.exe"))) return;   // not an installed copy

        var shortcuts = AppIdentity.RemoveShortcutsPointingAt(root);
        Log.Info("uninstall", $"Removed {shortcuts} shortcut(s) pointing into {root}");

        try
        {
            // Retries for two minutes: the uninstaller and this process are
            // still running from the folder when the script starts.
            // cmd reads a batch file as it runs it, line by line, for the two
            // minutes this one may take - so it lives where only
            // administrators can reach it, under a name nobody can guess.
            string script;
            using (var file = Nextcalibur.Core.Security.SystemTools.CreateProtectedTemporaryFile(".cmd", out script))
            using (var writer = new StreamWriter(file, new System.Text.UTF8Encoding(false)))
                writer.Write(
                "@echo off\r\n" +
                "set n=0\r\n" +
                ":again\r\n" +
                "timeout /t 3 /nobreak >nul\r\n" +
                $"rmdir /s /q \"{root}\" 2>nul\r\n" +
                $"if not exist \"{root}\" goto done\r\n" +
                "set /a n+=1\r\n" +
                "if %n% lss 40 goto again\r\n" +
                ":done\r\n" +
                "reg delete \"HKCU\\Software\\Microsoft\\Windows\\CurrentVersion\\Uninstall\\Nextcalibur\" /f >nul 2>&1\r\n" +
                "del \"%~f0\"\r\n");
            using var cmdProcess = Process.Start(new ProcessStartInfo(Nextcalibur.Core.Security.SystemTools.Cmd, $"/c \"{script}\"")
            {
                UseShellExecute = false,
                CreateNoWindow = true,
                WindowStyle = ProcessWindowStyle.Hidden,
                // Not inherited: this process's current directory is its own
                // folder (HardenSearchPaths), and a folder that is some
                // process's current directory cannot be removed. The script
                // spent its two minutes failing to delete the folder it was
                // standing in, and left current\ and the root behind - the
                // root still carrying the account's full control (sandbox,
                // 23 September 2026).
                WorkingDirectory = Environment.SystemDirectory,
            });
            Log.Info("uninstall", "Folder removal scheduled: " + root);
        }
        catch (Exception ex) when (ex is IOException or Win32Exception or UnauthorizedAccessException)
        {
            Log.Warn("uninstall", "Could not schedule the folder's removal: " + ex.Message);
        }
    }

    /// <summary>
    /// The two things done once after install - and neither on a machine
    /// without the firmware mailbox. Seen in the sandbox, 11 September 2026:
    /// a laptop this application does not understand was handed a power
    /// repair and a Run entry before the window had a chance to lock itself.
    /// "Nothing to click" has to include the installer's own first minute.
    /// </summary>
    private static void FirstRun()
    {
        if (MailboxAccess.Check() == MailboxAvailability.NotSupported)
        {
            // Nothing on a machine this does not understand - not even a
            // start-up task. The marker still goes, so this is not repeated.
            if (Environment.ProcessPath is { } exe && FirstRunMarker(exe) is { } m)
                try { File.Delete(m); } catch (IOException) { }
            return;
        }
        StartWithWindowsOnFirstRun();

        // Not here: before the window, there is no restore point yet. The
        // window makes one first and then repairs (see FirstChangesGateAsync).
        OverlayRepairPending = true;
    }

    /// <summary>The first run's power-mode repair, waiting for the restore point the window makes first.</summary>
    internal static bool OverlayRepairPending { get; set; }

    /// <summary>The first run's power-mode repair, once the restore point is there.</summary>
    internal static void RunPendingOverlayRepair()
    {
        if (!OverlayRepairPending) return;
        OverlayRepairPending = false;
        RepairPowerOverlayOnFirstRun();
    }

    /// <summary>The wizard's one-line file beside the install root: {app}\first-run.ini.</summary>
    private static string? FirstRunMarker(string executablePath)
    {
        var root = System.IO.Path.GetDirectoryName(System.IO.Path.GetDirectoryName(executablePath))
                   ?? System.IO.Path.GetDirectoryName(executablePath);
        return root is null ? null : System.IO.Path.Combine(root, "first-run.ini");
    }

    /// <summary>
    /// Starts with Windows from the first install onwards, as the vendor's
    /// software does through its logon task. A control centre that is not
    /// running cannot warn about heat or answer the tray. The choice stays
    /// the person's: the tray menu's "Start with Windows" turns it off, and
    /// once they have touched it this is never set again.
    /// </summary>
    private static void StartWithWindowsOnFirstRun()
    {
        try
        {
            if (Environment.ProcessPath is not { } self) return;

            // The installer's wizard asks; its answer is a one-line file
            // beside the executable, read once and removed. No file - the
            // plain Velopack Setup, which asks nothing - means yes, as before.
            var wanted = true;
            var marker = FirstRunMarker(self);
            var keep = false;
            if (marker is not null && File.Exists(marker))
            {
                var text = File.ReadAllText(marker);
                wanted = !text.Contains("StartWithWindows=0", StringComparison.OrdinalIgnoreCase);
                // A repair: the person's choice stands; only re-register what is there.
                keep = text.Contains("StartWithWindows=keep", StringComparison.OrdinalIgnoreCase);
                try { File.Delete(marker); } catch (IOException) { }
            }

            if (keep) wanted = StartupRegistration.IsEnabled;
            StartupRegistration.Set(wanted, self);
        }
        catch
        {
            // A Run entry that could not be written is a setting, not a fault;
            // the tray menu shows it unchecked and the person can retry there.
        }
    }

    /// <summary>
    /// Repairs the stuck power-overlay fault the first time the app runs after
    /// installation.
    ///
    /// This is the one fault worth fixing without being asked: on an affected
    /// machine the CPU is pinned at maximum frequency at idle, and nothing in
    /// the vendor software can change it. The repair is reversible and is
    /// reported to the user rather than done silently.
    /// </summary>
    private static void RepairPowerOverlayOnFirstRun()
    {
        try
        {
            var service = new PowerOverlayService();
            if (!service.Diagnose().NeedsRepair) return;

            var outcome = service.Repair();
            if (outcome.Empty) return;

            // Half a repair is still a repair, and saying so is the difference
            // between somebody knowing what state their machine is in and not.
            var body = outcome.Done.Count > 0
                ? Strings.Get("S.FirstRun.Repaired") +
                  Environment.NewLine + Environment.NewLine + string.Join(Environment.NewLine + Environment.NewLine, outcome.Done)
                : Strings.Get("S.FirstRun.Found");

            if (outcome.Blocked is { } blocked)
                body += Environment.NewLine + Environment.NewLine + blocked;
            else
                body += Environment.NewLine + Environment.NewLine + Strings.Get("S.FirstRun.Undo");

            Dialogs.Tell(
                Strings.Get(outcome.Blocked is null ? "S.FirstRun.RepairedTitle" : "S.FirstRun.PartlyTitle"),
                body);
        }
        catch (Exception ex)
        {
            // Never let a failed repair block startup.
            Dialogs.Warn("Nextcalibur",
                Strings.Get("S.FirstRun.Failed") +
                Environment.NewLine + Environment.NewLine + ex.Message +
                Environment.NewLine + Environment.NewLine + Strings.Get("S.FirstRun.Retry"));
        }
    }
}
