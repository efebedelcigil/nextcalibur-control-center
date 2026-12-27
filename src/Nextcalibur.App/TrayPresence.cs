using System.Drawing;
using System.Windows;
using Nextcalibur.Core.Configuration;
using Nextcalibur.Core.Power;
using Forms = System.Windows.Forms;

namespace Nextcalibur.App;

/// <summary>
/// The notification-area icon and its menu.
///
/// WPF has no tray primitive, so this wraps the Windows Forms one. The icon also
/// carries the current CPU temperature in its tooltip, which is the whole point
/// of leaving the app running with its window closed.
/// </summary>
public sealed class TrayPresence : IDisposable
{
    private readonly Forms.NotifyIcon _icon;
    private readonly Window _window;
    private readonly AppSettings _settings;
    private Forms.ToolStripMenuItem _startupItem = null!;
    private bool _disposed;

    /// <summary>Raised by the menu's "Check for updates now"; the window runs the check and makes the offer.</summary>
    public event EventHandler? CheckForUpdatesRequested;

    /// <summary>Raised when the person clicks a notification balloon; the window is already shown.</summary>
    public event EventHandler? BalloonClicked;

    /// <summary>Raised when the tray changed the overheat setting, so the window's switch can follow.</summary>
    public event EventHandler? OverheatSettingChanged;

    public TrayPresence(Window window, AppSettings settings)
    {
        _window = window;
        _settings = settings;

        _icon = new Forms.NotifyIcon
        {
            Icon = LoadIcon(),
            Visible = true,
            Text = "Nextcalibur Control Center",
            ContextMenuStrip = BuildMenu(),
        };
        _icon.DoubleClick += (_, _) => ShowWindow();
        _icon.BalloonTipClicked += (_, _) => { ShowWindow(); BalloonClicked?.Invoke(this, EventArgs.Empty); };
    }

    /// <summary>
    /// The menu, in the current language. Built once at start and again on
    /// a language swap (<see cref="RebuildMenu"/>): WinForms items carry
    /// their text as a plain string, so the whole menu is remade rather
    /// than each item retitled - it is a dozen items and takes a moment.
    /// </summary>
    private Forms.ContextMenuStrip BuildMenu()
    {
        _startupItem = new Forms.ToolStripMenuItem(Strings.Get("S.Tray.StartWithWindows"))
        {
            CheckOnClick = true,
            Checked = StartupRegistration.IsEnabled,
        };
        _startupItem.CheckedChanged += OnStartupToggled;

        var menu = new Forms.ContextMenuStrip();
        menu.Items.Add(Strings.Get("S.Tray.Open"), null, (_, _) => ShowWindow());
        menu.Items.Add(new Forms.ToolStripSeparator());
        menu.Items.Add(_startupItem);
        menu.Items.Add(QuietOnBatteryItem());
        menu.Items.Add(OverheatWarningMenu());
        menu.Items.Add(ReadingIntervalMenu());
        menu.Items.Add(new Forms.ToolStripSeparator());
        menu.Items.Add(Strings.Get("S.Tray.CheckNow"), null, (_, _) => CheckForUpdatesRequested?.Invoke(this, EventArgs.Empty));
        menu.Items.Add(Strings.Get("S.Tray.OpenLog"), null, (_, _) =>
        {
            try { Unelevated.Open(Log.Folder); }
            catch (Exception ex) when (ex is System.ComponentModel.Win32Exception or InvalidOperationException) { }
        });
        menu.Items.Add(new Forms.ToolStripSeparator());
        menu.Items.Add(Strings.Get("S.Tray.Exit"), null, (_, _) => ExitRequested?.Invoke(this, EventArgs.Empty));
        Paint(menu);
        return menu;
    }

    /// <summary>The window's theme, for the menu: WinForms draws Windows' light menu unless told otherwise.</summary>
    public static bool Dark { get; set; } = true;

    /// <summary>The menu in the theme the window has just taken.</summary>
    public void ApplyTheme(bool dark)
    {
        Dark = dark;
        if (_disposed || _icon.ContextMenuStrip is not { } menu) return;
        Paint(menu);
    }

    private static void Paint(Forms.ToolStrip menu)
    {
        menu.Renderer = Dark ? new Forms.ToolStripProfessionalRenderer(new DarkMenuColours()) { RoundedEdges = false } : new Forms.ToolStripProfessionalRenderer();
        var fore = Dark ? DarkMenuColours.Text : System.Drawing.SystemColors.MenuText;
        var back = Dark ? DarkMenuColours.Back : System.Drawing.SystemColors.Menu;
        void Walk(Forms.ToolStripItemCollection items)
        {
            foreach (Forms.ToolStripItem item in items)
            {
                item.ForeColor = fore;
                item.BackColor = back;
                if (item is Forms.ToolStripMenuItem { DropDown: { } drop } sub && sub.HasDropDownItems)
                {
                    drop.Renderer = menu.Renderer;
                    drop.BackColor = back;
                    Walk(sub.DropDownItems);
                }
            }
        }
        menu.BackColor = back;
        Walk(menu.Items);
    }

    /// <summary>The dark palette's colours for a WinForms menu (Palette.Dark.xaml).</summary>
    private sealed class DarkMenuColours : Forms.ProfessionalColorTable
    {
        public static readonly System.Drawing.Color Back = System.Drawing.Color.FromArgb(0x14, 0x16, 0x1C);
        public static readonly System.Drawing.Color Text = System.Drawing.Color.FromArgb(0xE6, 0xE8, 0xEE);
        private static readonly System.Drawing.Color Hover = System.Drawing.Color.FromArgb(0x1E, 0x22, 0x2D);
        private static readonly System.Drawing.Color Border = System.Drawing.Color.FromArgb(0x22, 0x25, 0x30);
        public override System.Drawing.Color ToolStripDropDownBackground => Back;
        public override System.Drawing.Color ImageMarginGradientBegin => Back;
        public override System.Drawing.Color ImageMarginGradientMiddle => Back;
        public override System.Drawing.Color ImageMarginGradientEnd => Back;
        public override System.Drawing.Color MenuBorder => Border;
        public override System.Drawing.Color MenuItemBorder => Hover;
        public override System.Drawing.Color MenuItemSelected => Hover;
        public override System.Drawing.Color MenuItemSelectedGradientBegin => Hover;
        public override System.Drawing.Color MenuItemSelectedGradientEnd => Hover;
        public override System.Drawing.Color MenuItemPressedGradientBegin => Hover;
        public override System.Drawing.Color MenuItemPressedGradientEnd => Hover;
        public override System.Drawing.Color SeparatorDark => Border;
        public override System.Drawing.Color SeparatorLight => Border;
        public override System.Drawing.Color CheckBackground => Hover;
        public override System.Drawing.Color CheckSelectedBackground => Hover;
        public override System.Drawing.Color CheckPressedBackground => Hover;
    }

    /// <summary>Remakes the menu in the current language; the old one is disposed.</summary>
    public void RebuildMenu()
    {
        if (_disposed) return;
        var old = _icon.ContextMenuStrip;
        _intervalItems.Clear();
        _icon.ContextMenuStrip = BuildMenu();
        old?.Dispose();
    }

    /// <summary>Raised when the user chooses Exit.</summary>
    public event EventHandler? ExitRequested;

    /// <summary>
    /// Raised after any setting is changed from this menu, so the window's
    /// settings page can re-read. The reverse direction is
    /// <see cref="SyncFromSettings"/>. Both surfaces write the one
    /// <see cref="AppSettings"/>; neither caches.
    /// </summary>
    public event EventHandler? SettingsChanged;

    private readonly List<(Forms.ToolStripMenuItem Item, SystemMode? Mode)> _batteryItems = new();
    private readonly List<(Forms.ToolStripMenuItem Item, int Ms)> _intervalItems = new();

    /// <summary>Re-ticks every item from the settings, for when the window changed one.</summary>
    public void SyncFromSettings()
    {
        if (_disposed) return;
        Quietly(_startupItem, OnStartupToggled, StartupRegistration.IsEnabled);
        foreach (var (item, mode) in _batteryItems) item.Checked = mode == _settings.ModeOnBattery;
        foreach (var (item, ms) in _intervalItems) item.Checked = _settings.PollIntervalMs == ms;
        SyncOverheatMenu();
    }

    private static void Quietly(Forms.ToolStripMenuItem item, EventHandler handler, bool value)
    {
        item.CheckedChanged -= handler;
        item.Checked = value;
        item.CheckedChanged += handler;
    }

    // ------------------------------------------------------------- settings
    //
    // These three settings were honoured by the application and reachable only
    // by hand-editing the settings file — the overheat threshold in particular,
    // fixed at 90 °C on machines that idle warmer than that. They live here
    // rather than in the window because this is a tray application and it is
    // where Windows users look for its preferences; adding a fifth page would
    // also break the deliberate resemblance to the software this replaces.
    //
    // Nothing has to be told about a change: this is the same settings object
    // the window holds, and the window reads these values as it needs them
    // rather than caching them. The close behaviour applies immediately, the
    // warning threshold at the next slow tick, and the sampling interval when
    // that tick next reconsiders it — a few seconds at worst.

    /// <summary>The mode on battery - Power Saver, Balanced, or leave it - as the Settings page has it.</summary>
    private Forms.ToolStripMenuItem QuietOnBatteryItem()
    {
        var menu = new Forms.ToolStripMenuItem(Strings.Get("S.Tray.OnBattery"));
        _batteryItems.Clear();
        foreach (var (mode, label) in new (SystemMode?, string)[]
                 {
                     (SystemMode.Office, MainWindow.ModeName(SystemMode.Office)),
                     (SystemMode.Balanced, MainWindow.ModeName(SystemMode.Balanced)),
                     (null, Strings.Get("S.Settings.BatteryModeOff")),
                 })
        {
            var item = new Forms.ToolStripMenuItem(label) { Checked = mode == _settings.ModeOnBattery };
            var chosen = mode;
            item.Click += (_, _) =>
            {
                _settings.BatteryMode = chosen;
                _settings.BatteryModeSet = true;
                _settings.QuietOnBattery = chosen is not null;
                _settings.Save();
                SyncFromSettings();
                SettingsChanged?.Invoke(this, EventArgs.Empty);
            };
            _batteryItems.Add((item, mode));
            menu.DropDownItems.Add(item);
        }
        return menu;
    }

    private Forms.ToolStripMenuItem? _overheatItem;

    /// <summary>Re-reads the overheat setting into the menu, for when the window changed it.</summary>
    public void SyncOverheatMenu()
    {
        if (_overheatItem is null) return;
        _overheatItem.CheckedChanged -= OnOverheatToggled;
        _overheatItem.Checked = _settings.OverheatWarningEnabled;
        _overheatItem.CheckedChanged += OnOverheatToggled;
    }

    /// <summary>
    /// On or off only. The two thresholds - one per chip - are sliders on the
    /// System page, where the temperatures they apply to are on screen.
    /// </summary>
    private Forms.ToolStripMenuItem OverheatWarningMenu()
    {
        _overheatItem = new Forms.ToolStripMenuItem(Strings.Get("S.Tray.OverheatWarning"))
        {
            CheckOnClick = true,
            Checked = _settings.OverheatWarningEnabled,
        };
        _overheatItem.CheckedChanged += OnOverheatToggled;
        return _overheatItem;
    }

    private void OnOverheatToggled(object? sender, EventArgs e)
    {
        _settings.OverheatWarningEnabled = _overheatItem!.Checked;
        _settings.Save();
        OverheatSettingChanged?.Invoke(this, EventArgs.Empty);
        SettingsChanged?.Invoke(this, EventArgs.Empty);
    }

    private Forms.ToolStripMenuItem ReadingIntervalMenu()
    {
        var menu = new Forms.ToolStripMenuItem(Strings.Get("S.Tray.ReadEvery"));
        var choices = new (string Label, int Ms)[]
        {
            (Strings.Get("S.Tray.Interval.1"), 1000), (Strings.Get("S.Tray.Interval.2"), 2000),
            (Strings.Get("S.Tray.Interval.5"), 5000), (Strings.Get("S.Tray.Interval.10"), 10000),
        };

        foreach (var (label, ms) in choices)
        {
            var choice = new Forms.ToolStripMenuItem(label)
            {
                Checked = _settings.PollIntervalMs == ms,
            };

            choice.Click += (_, _) =>
            {
                _settings.PollIntervalMs = ms;
                _settings.Save();
                Tick(menu, choice);
                SettingsChanged?.Invoke(this, EventArgs.Empty);
            };

            menu.DropDownItems.Add(choice);
            _intervalItems.Add((choice, ms));
        }

        return menu;
    }

    /// <summary>Leaves exactly one item in a group ticked.</summary>
    private static void Tick(Forms.ToolStripMenuItem group, Forms.ToolStripMenuItem chosen)
    {
        foreach (Forms.ToolStripMenuItem item in group.DropDownItems)
            item.Checked = ReferenceEquals(item, chosen);
    }

    /// <summary>
    /// Updates the tooltip. Windows truncates tray tooltips at 63 characters, so
    /// this stays deliberately terse.
    /// </summary>
    public void UpdateStatus(int cpuC, int gpuC, int cpuRpm)
    {
        if (_disposed) return;
        var text = Strings.Get("S.Tray.Tooltip", cpuC, gpuC, cpuRpm);
        if (text.Length > 63) text = text[..63];
        _icon.Text = text;
    }

    public void ShowMessage(string title, string body)
    {
        Notices.Said(title, body);
        if (NoticeGate.Defer(title, body, () => ShowBalloon(title, body))) return;
        ShowBalloon(title, body);
    }

    private void ShowBalloon(string title, string body)
    {
        if (_disposed) return;
        _icon.ShowBalloonTip(5000, title, body, Forms.ToolTipIcon.Warning);
    }

    /// <summary>
    /// The tour's last step: a balloon so the person finds the icon, and the
    /// menu opened where the notification area is, so every item can be
    /// read while the card describes it. Windows keeps the icon's exact
    /// position to itself; the corner of the working area is where the
    /// menu would open from it anyway.
    /// </summary>
    public void ShowMenuForTour()
    {
        if (_disposed) return;
        _icon.ShowBalloonTip(8000, Strings.Get("S.Tray.TourBalloonTitle"), Strings.Get("S.Tray.TourBalloonBody"), Forms.ToolTipIcon.Info);
        var area = Forms.Screen.PrimaryScreen?.WorkingArea ?? Forms.SystemInformation.WorkingArea;
        _icon.ContextMenuStrip?.Show(new System.Drawing.Point(area.Right - 8, area.Bottom - 8), Forms.ToolStripDropDownDirection.AboveLeft);
    }

    /// <summary>Brings the window up for something that is not the tray icon - a toast, say.</summary>
    public void ShowWindowFromOutside()
    {
        if (_disposed) return;
        if (_window.Dispatcher.CheckAccess())
            ShowWindow();
        else
            _window.Dispatcher.BeginInvoke((Action)ShowWindow);
    }

    private void ShowWindow()
    {
        if (_disposed || _window.Dispatcher.HasShutdownStarted) return;
        _window.Show();
        _window.WindowState = WindowState.Normal;
        _window.Activate();
    }

    private void OnStartupToggled(object? sender, EventArgs e)
    {
        try
        {
            var exe = Environment.ProcessPath
                ?? throw new InvalidOperationException("Could not determine the executable path.");
            StartupRegistration.Set(_startupItem.Checked, exe);
            _settings.Save();
            SettingsChanged?.Invoke(this, EventArgs.Empty);
        }
        catch (Exception ex)
        {
            Dialogs.Warn("Nextcalibur", ex.Message);
            _startupItem.CheckedChanged -= OnStartupToggled;
            _startupItem.Checked = StartupRegistration.IsEnabled;
            _startupItem.CheckedChanged += OnStartupToggled;
        }
    }

    private static Icon LoadIcon()
    {
        using var stream = Application.GetResourceStream(
            new Uri("pack://application:,,,/Assets/app.ico"))?.Stream;

        // SystemIcons.Application is a shared instance and must not be disposed,
        // but it is only reached when the packed resource is missing.
        return stream is null ? SystemIcons.Application : new Icon(stream);
    }

    public void Dispose()
    {
        if (_disposed) return;
        _disposed = true;
        _icon.Visible = false;
        _icon.ContextMenuStrip?.Dispose();
        var icon = _icon.Icon;
        _icon.Dispose();
        if (icon is not null && icon != SystemIcons.Application)
        {
            icon.Dispose();
        }
    }
}
