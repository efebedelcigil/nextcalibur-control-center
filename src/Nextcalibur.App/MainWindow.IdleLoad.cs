using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using Nextcalibur.Core.Configuration;
using Nextcalibur.Core.Hardware;
using Nextcalibur.Core.Power;
using CheckBox = System.Windows.Controls.CheckBox;

namespace Nextcalibur.App;

/// <summary>
/// Settings > Programs busy at idle: what keeps the machine working while
/// nobody uses it, found on a scan, and Windows' Efficiency mode for the ones
/// picked (see <see cref="EfficiencyMode"/>). Never Windows itself, drivers'
/// or security software - the same rules as the ceiling test's list. The
/// picked ones are set again at every start and whenever they start again.
///
/// The automatic side (the owner's ask of 14 October 2026), by a switch for
/// each mode it may work in - Power Saver, on at first, and Balanced: every quarter of an hour, only while nobody has touched the
/// machine for a few minutes and nothing is full screen, a five-second scan
/// on a low-priority thread; a background program busy on two such scans in
/// a row is put into Efficiency mode (<see cref="IdleLoadPicker"/>) - never one
/// with a window or doing real work, and out again as soon as it opens one.
/// Never in Gaming or Performance. One
/// the person unticks is never added again.
/// </summary>
public partial class MainWindow
{
    private static readonly TimeSpan AutoScanEvery = TimeSpan.FromMinutes(15);
    private static readonly TimeSpan AutoScanAfterIdle = TimeSpan.FromMinutes(3);

    private StackPanel? _idleLoadRows;
    private IReadOnlyList<RunningItem> _idleLoadFound = [];
    private DateTime? _idleLoadScannedAt;
    private IReadOnlyList<RunningItem> _autoScanPrevious = [];
    private DateTime _autoScanPreviousAt = DateTime.MinValue;
    private DateTime _autoScannedAt = DateTime.MinValue;
    private bool _autoScanRunning;
    private DateTime _efficiencyAppliedAt = DateTime.MinValue;

    /// <summary>Whether the automatic picks are in force; null until the mode is first known.</summary>
    private bool? _autoPicksApply;

    private void WireIdleLoadPage()
    {
        _idleLoadRows = FindName("IdleLoadRows") as StackPanel;
        if (FindName("IdleLoadScan") is System.Windows.Controls.Button scan)
            scan.Click += async (_, _) =>
            {
                scan.IsEnabled = false;
                try
                {
                    var found = await Task.Run(() => TestPreflight.Scan(TimeSpan.FromSeconds(5)));
                    // Busy without a window in front: the background load, not what the person is using.
                    _idleLoadFound = found.ToClose
                        .Where(i => i.Kind is RunningKind.Background or RunningKind.App && i.CpuPercent >= 0.3)
                        .OrderByDescending(i => i.CpuPercent).ToList();
                    _idleLoadScannedAt = DateTime.Now;
                    Log.Info("idle-load", "Scan: " + string.Join("; ", _idleLoadFound.Select(i => $"{i.Name} {i.CpuPercent:0.0}%")));
                    RefreshIdleLoadRows();
                }
                finally
                {
                    scan.IsEnabled = true;
                }
            };

        WireAutoSwitch("SettingIdleLoadAutoOffice", SystemMode.Office,
            () => _settings.EfficiencyModeAutoPowerSaver, on => _settings.EfficiencyModeAutoPowerSaver = on);
        WireAutoSwitch("SettingIdleLoadAutoBalanced", SystemMode.Balanced,
            () => _settings.EfficiencyModeAutoBalanced, on => _settings.EfficiencyModeAutoBalanced = on);

        if (_settings.EfficiencyModeAutoRules < 1)
        {
            foreach (var program in _settings.EfficiencyModeAutoAdded.ToList()) SetEfficiency(program, on: false, byHand: false);
            _settings.EfficiencyModeAutoRules = 1;
            _settings.Save();
        }

        RefreshIdleLoadRows();
        ApplyEfficiencyModes();
    }

    /// <summary>One mode's own switch: it says that mode's setting, whichever mode is on.</summary>
    private void WireAutoSwitch(string name, SystemMode mode, Func<bool> read, Action<bool> write)
    {
        if (FindName(name) is not ToggleButton box) return;
        box.IsChecked = read();
        box.Click += (_, _) =>
        {
            var on = box.IsChecked == true;
            write(on);
            _settings.Save();
            _autoScanPrevious = [];
            _autoScannedAt = DateTime.MinValue;
            Log.Info("idle-load", $"Automatic Efficiency mode {(on ? "on" : "off")} in {mode}");
            Audit("efficiency-mode-auto", on ? "on" : "off", ("mode", mode.ToString()));
            MatchAutoPicksToMode();
        };
    }

    private void RefreshIdleLoadRows()
    {
        if (_idleLoadRows is null) return;
        _idleLoadRows.Children.Clear();
        var names = _settings.EfficiencyModePrograms
            .Concat(_idleLoadFound.Select(i => ProgramRules.Normalise(i.Name)).OfType<string>())
            .Distinct(StringComparer.OrdinalIgnoreCase).ToList();
        if (names.Count == 0)
        {
            // Scanned and nothing busy is an answer, not "not scanned yet".
            var scannedAt = _idleLoadScannedAt;
            _idleLoadRows.Children.Add(Localized.Text(new TextBlock { Style = (Style)FindResource("StatusTextStyle") },
                () => scannedAt is { } at ? Strings.Get("S.IdleLoad.NoneFound", at.ToString("HH:mm")) : Strings.Get("S.IdleLoad.NothingYet")));
            return;
        }
        foreach (var name in names)
        {
            var found = _idleLoadFound.FirstOrDefault(i => string.Equals(ProgramRules.Normalise(i.Name), name, StringComparison.OrdinalIgnoreCase));
            var on = _settings.EfficiencyModePrograms.Contains(name, StringComparer.OrdinalIgnoreCase);
            var auto = _settings.EfficiencyModeAutoAdded.Contains(name, StringComparer.OrdinalIgnoreCase);
            var rowName = name;
            var box = Localized.Content(new CheckBox
            {
                IsChecked = on, Margin = new Thickness(0, 3, 0, 3), Foreground = (System.Windows.Media.Brush)FindResource("Ink"),
            }, () =>
            {
                var text = found is null ? rowName : Strings.Get("S.IdleLoad.Row", rowName, found.CpuPercent.ToString("0.0"));
                return auto ? Strings.Get("S.IdleLoad.RowAuto", text) : text;
            });
            var program = name;
            box.Click += (_, _) => SetEfficiency(program, box.IsChecked == true, byHand: true);
            var row = new DockPanel { LastChildFill = true };
            if (FolderButton(found?.Path) is { } open)
            {
                DockPanel.SetDock(open, Dock.Right);
                row.Children.Add(open);
            }
            row.Children.Add(box);
            _idleLoadRows.Children.Add(row);
        }
    }

    private void SetEfficiency(string program, bool on, bool byHand)
    {
        var comparer = StringComparer.OrdinalIgnoreCase;
        if (on && !_settings.EfficiencyModePrograms.Contains(program, comparer))
            _settings.EfficiencyModePrograms.Add(program);
        if (!on)
        {
            _settings.EfficiencyModePrograms.RemoveAll(p => comparer.Equals(p, program));
            _settings.EfficiencyModeAutoAdded.RemoveAll(p => comparer.Equals(p, program));
        }

        if (byHand)
        {
            // A hand on it decides: taken out, the automatic scan leaves it be
            // for good; put back, it is the person's own pick.
            _settings.EfficiencyModeAutoAdded.RemoveAll(p => comparer.Equals(p, program));
            if (!on && !_settings.EfficiencyModeExcluded.Contains(program, comparer)) _settings.EfficiencyModeExcluded.Add(program);
            if (on) _settings.EfficiencyModeExcluded.RemoveAll(p => comparer.Equals(p, program));
        }
        else if (on && !_settings.EfficiencyModeAutoAdded.Contains(program, comparer))
        {
            _settings.EfficiencyModeAutoAdded.Add(program);
        }
        _settings.Save();

        var changed = EfficiencyMode.SetByName(program, on);
        Log.Info("idle-load", $"Efficiency mode {(on ? "on" : "off")} for {program}{(byHand ? "" : " (automatic)")}: {changed} process(es)");
        Audit("efficiency-mode", on ? "on" : "off", ("program", program), ("processes", changed), ("automatic", !byHand));
    }

    /// <summary>The picked programs into Efficiency mode, at start and then once a minute (a restarted program starts without it).</summary>
    private void ApplyEfficiencyModes()
    {
        if (_settings.EfficiencyModePrograms.Count == 0 || DateTime.UtcNow - _efficiencyAppliedAt < TimeSpan.FromMinutes(1)) return;
        _efficiencyAppliedAt = DateTime.UtcNow;
        // One the scan added and that has a window now is being used: out of
        // Efficiency mode at once, whatever is full screen - it may be that one.
        // The person's own picks stay as they were picked.
        var inUse = _settings.EfficiencyModeAutoAdded.Where(EfficiencyMode.HasWindow).ToList();
        foreach (var program in inUse) SetEfficiency(program, on: false, byHand: false);
        if (inUse.Count > 0) RefreshIdleLoadRows();

        // During a game nothing new is looked for; what is already set stays set.
        if (NoticeGate.ShouldWait) return;
        foreach (var program in _settings.EfficiencyModePrograms)
            if (_autoPicksApply == true || !_settings.EfficiencyModeAutoAdded.Contains(program, StringComparer.OrdinalIgnoreCase))
                EfficiencyMode.SetByName(program, true);
    }

    /// <summary>
    /// After every change of mode or of a mode's switch: where the automatic
    /// side does not work, what the scan added runs at full speed at once - it
    /// stays on the list, and is slowed again back in a mode where it works.
    /// </summary>
    private void MatchAutoPicksToMode()
    {
        var apply = IdleLoadPicker.AppliesIn(_currentMode, _settings.EfficiencyModeAutoPowerSaver, _settings.EfficiencyModeAutoBalanced);
        if (apply == _autoPicksApply) return;
        _autoPicksApply = apply;
        _efficiencyAppliedAt = DateTime.MinValue;
        if (apply || _settings.EfficiencyModeAutoAdded.Count == 0) return;
        foreach (var program in _settings.EfficiencyModeAutoAdded) EfficiencyMode.SetByName(program, false);
        Log.Info("idle-load", $"{_currentMode?.ToString() ?? "No"} mode: the automatic picks run at full speed");
    }

    /// <summary>From the slow timer: the automatic scan, when it is time and nobody is using the machine.</summary>
    private async void AutoEfficiencyTick()
    {
        if (_autoPicksApply != true || _autoScanRunning || CeilingTestRunning) return;
        if (DateTime.UtcNow - _autoScannedAt < AutoScanEvery) return;
        if (UserPresence.SinceLastInput() < AutoScanAfterIdle || NoticeGate.ShouldWait || _cooling.Engaged) return;

        _autoScanRunning = true;
        _autoScannedAt = DateTime.UtcNow;
        try
        {
            var now = await Task.Run(() =>
            {
                // Below everything else the machine is doing: this is the
                // one part of Nextcalibur that looks for work to save.
                Thread.CurrentThread.Priority = ThreadPriority.Lowest;
                try { return TestPreflight.Scan(TimeSpan.FromSeconds(5)).ToClose; }
                finally { Thread.CurrentThread.Priority = ThreadPriority.Normal; }
            });
            // Someone came back during the five seconds: what was measured was them.
            if (UserPresence.SinceLastInput() < TimeSpan.FromSeconds(10) || _autoPicksApply != true) return;

            var previous = DateTime.UtcNow - _autoScanPreviousAt <= AutoScanEvery * 2.5 ? _autoScanPrevious : [];
            var picked = IdleLoadPicker.Choose(previous, now, _settings.EfficiencyModePrograms, _settings.EfficiencyModeExcluded);
            _autoScanPrevious = now;
            _autoScanPreviousAt = DateTime.UtcNow;
            foreach (var name in picked) SetEfficiency(name, on: true, byHand: false);
            if (picked.Count > 0) RefreshIdleLoadRows();
            Log.Info("idle-load", $"Automatic scan: {now.Count(i => i.Kind == RunningKind.Background)} busy in the background, {picked.Count} put into Efficiency mode");
        }
        catch (Exception ex) when (ex is not OutOfMemoryException)
        {
            Log.Warn("idle-load", "Automatic scan: " + ex.Message);
        }
        finally
        {
            _autoScanRunning = false;
        }
    }
}
