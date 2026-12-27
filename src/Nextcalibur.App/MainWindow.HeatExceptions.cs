using System.Windows;
using System.Windows.Controls;
using Nextcalibur.Core.Configuration;
using Nextcalibur.Core.Hardware;
using Nextcalibur.Core.Power;
using Button = System.Windows.Controls.Button;
using ComboBox = System.Windows.Controls.ComboBox;

namespace Nextcalibur.App;

/// <summary>
/// Programs the person knows to work hard in the background - a computation, a
/// render - and does not want to be told about: added from the notice itself or
/// in Settings, one program at a time (the owner's ask of 28 December 2026).
/// Only the notice about a program heating the machine; the warning about the
/// temperature itself has no exceptions.
/// </summary>
public partial class MainWindow
{
    private StackPanel? _heatExceptionRows;
    private ComboBox? _heatExceptionName;

    private void WireHeatExceptions()
    {
        _heatExceptionRows = FindName("HeatExceptionRows") as StackPanel;
        _heatExceptionName = FindName("HeatExceptionName") as ComboBox;
        if (_heatExceptionName is not null)
            _heatExceptionName.DropDownOpened += (_, _) => FillRunningPrograms(_heatExceptionName);
        if (FindName("HeatExceptionAdd") is Button add)
            add.Click += (_, _) =>
            {
                if (ProgramRules.Normalise(_heatExceptionName?.Text) is not { } name)
                {
                    Dialogs.Tell(Strings.Get("S.HeatExceptions.Title"), Strings.Get("S.Rules.BadName"));
                    return;
                }
                _heatExceptionName!.Text = string.Empty;
                SetHeatException(name, on: true);
            };
        RefreshHeatExceptionRows();
    }

    private void SetHeatException(string program, bool on)
    {
        _settings.HeatExceptions.RemoveAll(p => string.Equals(p, program, StringComparison.OrdinalIgnoreCase));
        if (on) _settings.HeatExceptions.Add(program);
        _settings.Save();
        Log.Info("runaway", $"{program}: {(on ? "not named again when it keeps the machine busy" : "named again")}");
        RefreshHeatExceptionRows();
    }

    private void RefreshHeatExceptionRows()
    {
        if (_heatExceptionRows is null) return;
        _heatExceptionRows.Children.Clear();
        foreach (var name in _settings.HeatExceptions)
        {
            var program = name;
            var remove = Localized.Tip(IconButton("\uE74D"), () => Strings.Get("S.HeatExceptions.Remove"));
            Localized.Bind(remove, System.Windows.Automation.AutomationProperties.NameProperty, () => Strings.Get("S.HeatExceptions.Remove") + " " + program);
            remove.Click += (_, _) => SetHeatException(program, on: false);
            DockPanel.SetDock(remove, Dock.Right);
            var text = new TextBlock { Text = program, FontSize = 12, VerticalAlignment = VerticalAlignment.Center };
            text.SetResourceReference(TextBlock.ForegroundProperty, "Ink");
            _heatExceptionRows.Children.Add(new DockPanel { Margin = new Thickness(0, 3, 0, 3), Children = { remove, text } });
        }
    }

    /// <summary>Says it, with the Task Manager and "not for this program" at hand; not for an exception, nor Windows' own.</summary>
    private void SayRunaway(Runaway r)
    {
        if (_settings.HeatExceptions.Contains(r.Name, StringComparer.OrdinalIgnoreCase) || WindowsOwnProgram.Is(r.Name)) return;

        var minutes = (int)Math.Round(r.For.TotalMinutes);
        var body = r.OnGpu
            ? Strings.Get("S.Runaway.Gpu", r.Name, minutes)
            : Strings.Get("S.Runaway.Cpu", r.Name, r.Cores.ToString("0.0"), minutes);
        Log.Info("runaway", body);
        if (UserPresence.WouldRatherNotBeDisturbed()) return;

        var program = ProgramRules.Normalise(r.Name);
        if (!Toasts.TryShow(Strings.Get("S.Runaway.Title"), body, Strings.Get("S.Runaway.TaskManager"), OpenTaskManager,
                program is null ? null : Strings.Get("S.Runaway.NotThisOne"),
                program is null ? null : () => Dispatcher.BeginInvoke(() => SetHeatException(program, on: true))))
            _tray?.ShowMessage(Strings.Get("S.Runaway.Title"), body);
    }
}
