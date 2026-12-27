# Graph Report - nextcalibur-control-center  (2026-12-27)

## Corpus Check
- 226 files · ~270,880 words
- Verdict: corpus is large enough that graph structure adds value.
- Unclassified: 10 file(s) not represented in the graph (top: (none) 4, .wsb 2, .iss 1)

## Summary
- 3855 nodes · 8563 edges · 213 communities (179 shown, 34 thin omitted)
- Extraction: 94% EXTRACTED · 6% INFERRED · 0% AMBIGUOUS · INFERRED: 516 edges (avg confidence: 0.84)
- Token cost: 0 input · 0 output

## Graph Freshness
- Built from commit: `a0ff46c2`
- Run `git rev-parse HEAD` and compare to check if the graph is stale.
- Run `graphify update .` after code changes (no API cost).

## Community Hubs (Navigation)
- MainWindow
- SystemMode
- GpuClockReader
- AppSettings
- .Get
- Nextcalibur.Core.Configuration
- ProgramRule
- .OnLoaded
- GameLibrary
- RunawayWatchTests
- WindowsFaults
- ProtectedStore
- Window
- Nextcalibur.Core.Hardware
- IShellLinkW
- RadioButton
- .InstallAsync
- system_runtime_interopservices
- .Main
- PlanTuning
- ResourceDictionary
- SystemInfo
- Fact
- CoolingPolicyTests
- NetworkCostTests
- UserPresence
- Nextcalibur.Core.Security
- EcMailbox
- Button
- CrashGuard
- WindowsFaultsTests
- Localized
- CpuLimits
- NoticeHistory
- Elevation
- Api
- .RuleRow
- .Choose
- .RequestRestart
- CeilingTestWindow
- TestPreflight
- .LoadDefinitionsAsync
- Log
- Fact
- .RefreshIdleRows
- .SignatureIsValid
- .Warn
- Integrity
- GpuModeService
- Fact
- .OnClosing
- Authenticode
- .Check
- ToggleButton
- Dependency
- FirmwareInventory
- CpuPowerReader
- .For
- DotNetRuntimeDependency
- MachineScanRecord
- Nextcalibur.Core.csproj
- DevicePowerSaving
- Timeouts
- ModeProfile
- .Dictionary
- BatteryModePolicy
- Program
- RestorePoint
- BacklightKeyWatcher
- .Ask
- MemoryTrimmer
- .ShowResult
- UpdateService
- .CheckProgram
- analyse-autopsy.py
- DarkMenuColours
- ProcessPresence
- TemperatureFusion
- .WarnAboutNewConflicts
- .GetColour
- RuntimeDependencyTests
- ColourWheel
- microsoft_win32
- .ApplyFnShortcuts
- Unelevated
- AcDc
- LedController
- LedState
- FanGauge
- DevicePowerState
- DonutGauge
- InstallFolderGuard
- MachineHistory
- SegmentedBar
- TrayPresence
- .Set
- Nextcalibur Control Center
- .RunAndRecord
- .HasAccess
- LedZone
- StackPanel
- Grid
- PawnIoDependency
- FnShortcuts
- StringsDictionaryTests
- .BuildMenu
- ValueConverters.cs
- GPU mode ("Display Mode")
- Nextcalibur 0.5.2
- Nextcalibur 0.5.4
- Strings
- Border
- VendorSoftware
- PackageTemperatureTests
- .CheckShape
- FnShortcut
- SmiCommandTests
- Hardware Protocol
- Nextcalibur 0.5.3
- .Sanitised
- SupportVerdict
- HotkeyModifiers
- .ToHsv
- NoticeGate
- ThemeService
- NvidiaDriverState
- .Parse
- WordsInCodeTests
- IntPtr
- Nextcalibur on a machine that has never had the vendor software
- README.md
- Nextcalibur 0.5.0
- CardSwitchTasks
- LedEffect
- ThermalSample
- NduFix
- .IsSystemFileSignedBy
- Probe
- CeilingTests
- .ArrangeOverride
- Nextcalibur 0.5.1
- Nextcalibur 0.5.5
- .Values_are_the_ones_measured_from_the_vendor
- IntegrityKind
- Test-Ui.ps1
- Text
- Strings.cs
- 4. LED — `a1 = 0x0100`
- Nextcalibur 0.5.9
- Nextcalibur 0.6.0
- .ForegroundProcess
- TourPage
- Log-Graphics.ps1
- Privacy
- Nextcalibur 0.6.2
- Nextcalibur 0.7.0
- Nextcalibur 0.7.3
- Releasing, and signing
- Security
- ComboBox
- .RunLighting
- .Read
- MachineWideGate
- PowerSource
- Notice
- Nextcalibur 0.5.11
- Nextcalibur 0.7.1
- Nextcalibur 0.7.2
- SmiSubsystem
- .FirmwareChanged
- .A_polling_interval_from_the_file_is_a_sane_one
- Grant-MailboxAccess.ps1
- Trace-ModeSwitch.ps1
- Keycaps
- DriveGauge
- Nextcalibur 0.5.10
- Nextcalibur 0.5.12
- Nextcalibur 0.5.6
- Nextcalibur 0.6.1
- BrightnessSlider
- .Modules_are_the_released_ones
- Tools
- 0.5.7.md
- CpuWarnValue
- DialogCheck
- EffectPanel
- PART_ContentHost
- Toasts.cs
- .Paint
- ColGauge
- DialogProgress
- DriveDot
- DriveList
- NoticesPopup
- TourCanvas
- Wheel
- Icons.xaml
- Palette.xaml
- Palette.Dark.xaml
- Palette.Light.xaml
- Strings.en.xaml
- Strings.tr.xaml
- Typography.xaml

## God Nodes (most connected - your core abstractions)
1. `MainWindow` - 460 edges
2. `Window` - 207 edges
3. `AppSettings` - 96 edges
4. `Nextcalibur.Core.Hardware` - 77 edges
5. `SystemMode` - 69 edges
6. `Nextcalibur.Core.Configuration` - 54 edges
7. `Nextcalibur.Core.Power` - 51 edges
8. `Nextcalibur.Core.Tests` - 47 edges
9. `TextBlock` - 43 edges
10. `RadioButton` - 41 edges

## Surprising Connections (you probably didn't know these)
- `Deep memory & resource leak eradication` --references--> `MainWindow`  [INFERRED]
  docs/releases/0.5.5.md → src/Nextcalibur.App/MainWindow.Audit.cs
- `Deep memory & resource leak eradication` --references--> `CpuPowerReader`  [INFERRED]
  docs/releases/0.5.5.md → src/Nextcalibur.Core/Hardware/CpuPowerReader.cs
- `Zero-bottleneck gaming & heavy workload architecture` --references--> `MemoryTrimmer`  [INFERRED]
  docs/releases/0.5.5.md → src/Nextcalibur.Core/Hardware/MemoryTrimmer.cs
- `Zero-bottleneck gaming & heavy workload architecture` --references--> `WindowsFaults`  [INFERRED]
  docs/releases/0.5.5.md → src/Nextcalibur.Core/Hardware/WindowsFaults.cs
- `Fix GPU Switch Restart Prompt & Windows Privilege Adjustment` --references--> `TokenPrivileges`  [INFERRED]
  docs/releases/0.5.8.md → src/Nextcalibur.App/MainWindow.xaml.cs

## Import Cycles
- None detected.

## Communities (213 total, 34 thin omitted)

### Community 0 - "MainWindow"
Cohesion: 0.02
Nodes (100): Added, Border, DeferredOverheat, Found, GameEnd, GameSession, HwndSource, ObservableCollection (+92 more)

### Community 1 - "SystemMode"
Cohesion: 0.06
Nodes (31): InvalidOperationException, PowerModeChangedEventArgs, IReadOnlyList, GameEnd, Guid, Ours, Plan, DllImport (+23 more)

### Community 2 - "GpuClockReader"
Cohesion: 0.06
Nodes (29): NvmlProcessInfo, NvmlUtilisation, PdhFmtCounterValue, ProcessorPerformance, Detail, Func, Ok, SelfTest (+21 more)

### Community 3 - "AppSettings"
Cohesion: 0.03
Nodes (68): DateTime, Dictionary, FnShortcut, JsonElement, Limits, List, ProgramRule, SystemMode (+60 more)

### Community 4 - ".Get"
Cohesion: 0.07
Nodes (12): Kept, SolidColorBrush, Task, Plan, Guid, Ours, Plan, Task (+4 more)

### Community 5 - "Nextcalibur.Core.Configuration"
Cohesion: 0.08
Nodes (29): Nextcalibur.App, Nextcalibur.App.Controls, Nextcalibur.Core.Configuration, system_componentmodel, system_drawing, system_linq, system_runtime_compilerservices, system_windows (+21 more)

### Community 6 - "ProgramRule"
Cohesion: 0.05
Nodes (36): HashSet, IEnumerable, IReadOnlyDictionary, TimeSpan, GameSessions, DateTime, GeneratedRegex, IEnumerable (+28 more)

### Community 7 - ".OnLoaded"
Cohesion: 0.06
Nodes (18): AssemblyInformationalVersionAttribute, Asynchronous dispatcher & UI thread hardening, MessageBoxButton, MessageBoxResult, Window, Dialogs, Owner, Dictionary (+10 more)

### Community 8 - "GameLibrary"
Cohesion: 0.07
Nodes (20): Folder, Dictionary, GeneratedRegex, HashSet, IEnumerable, IReadOnlyDictionary, IReadOnlyList, List (+12 more)

### Community 9 - "RunawayWatchTests"
Cohesion: 0.07
Nodes (34): Cpu, CpuMs, DateTime, Dictionary, Func, IReadOnlyDictionary, IReadOnlyList, ISet (+26 more)

### Community 10 - "WindowsFaults"
Cohesion: 0.06
Nodes (38): EnumWindowsProc, IO_COUNTERS, Process, PROCESS_MEMORY_COUNTERS, ProcessMetrics, Share, CoreLoad, Count (+30 more)

### Community 11 - "ProtectedStore"
Cohesion: 0.09
Nodes (20): Content, DirectorySecurity, Hash, Dictionary, FileSystemAccessRule, FileSystemRights, IReadOnlyList, List (+12 more)

### Community 12 - "Window"
Cohesion: 0.07
Nodes (50): TemperatureToDoubleConverter, Detail, Foreground, IsMouseOver, ItemsSource.Count, Name, PercentText, BannerBody (+42 more)

### Community 13 - "Nextcalibur.Core.Hardware"
Cohesion: 0.11
Nodes (6): Nextcalibur.Core.Tests, Nextcalibur.Core.Power, Nextcalibur.Core.Hardware, nextcalibur_core_power_plantuning_acdc, system_xml_linq, xunit

### Community 14 - "IShellLinkW"
Cohesion: 0.07
Nodes (14): IPropertyStore, PropertyKey, PropVariant, DllImport, Guid, IEnumerable, IntPtr, StringBuilder (+6 more)

### Community 15 - "RadioButton"
Cohesion: 0.06
Nodes (42): FxBlink, FxBreathing, FxCycle, FxHeartbeat, FxStatic, FxWave, ModeBalanced, ModeDiscrete (+34 more)

### Community 16 - ".InstallAsync"
Cohesion: 0.07
Nodes (25): FileStream, IOException, Message, RestartRequired, CancellationToken, HttpClient, IProgress, IReadOnlyList (+17 more)

### Community 17 - "system_runtime_interopservices"
Cohesion: 0.07
Nodes (13): Nextcalibur.Cli, Nextcalibur.Core.Input, system_diagnostics, system_io_directory, system_io_ioexception, system_io_path, system_management, system_runtime_interopservices (+5 more)

### Community 18 - ".Main"
Cohesion: 0.08
Nodes (12): The threat model, and what the code does about it, Application, DllImport, Mutex, App, OverlayRepairPending, StartupRegistration, IsEnabled (+4 more)

### Community 19 - "PlanTuning"
Cohesion: 0.14
Nodes (17): Floor, Marker, Original, AcDc, DllImport, Guid, IEnumerable, IntPtr (+9 more)

### Community 20 - "ResourceDictionary"
Cohesion: 0.07
Nodes (40): ActualWidth, IsDropDownOpen, Size, Arrow, Bar, Bg, Blade, Box (+32 more)

### Community 21 - "SystemInfo"
Cohesion: 0.08
Nodes (21): MemoryStatusEx, DriveUse, INotifyPropertyChanged, DriveRow, Name, Percent, PercentText, DllImport (+13 more)

### Community 22 - "Fact"
Cohesion: 0.11
Nodes (10): Func, IEnumerable, IReadOnlyList, Version, RetirementEntry, Trace, Fact, FootprintTests (+2 more)

### Community 23 - "CoolingPolicyTests"
Cohesion: 0.08
Nodes (26): Margin, DateTime, Dictionary, Name, Pid, GameSession, FirstSeenUtc, Looks (+18 more)

### Community 24 - "NetworkCostTests"
Cohesion: 0.11
Nodes (26): Answer, Bytes, Count, HttpMessageHandler, CancellationToken, ConcurrentDictionary, HttpClient, Task (+18 more)

### Community 25 - "UserPresence"
Cohesion: 0.12
Nodes (14): LastInputInfo, MonitorInfo, NotificationState, Rect, SessionSwitchEventArgs, DateTime, DllImport, IntPtr (+6 more)

### Community 26 - "Nextcalibur.Core.Security"
Cohesion: 0.09
Nodes (10): Nextcalibur.Core.Dependencies, Nextcalibur.Core.Security, Nextcalibur.Core.Tests.Attacks, system_collections_concurrent, system_net, system_net_http, system_security_cryptography_x509certificates, system_text_json (+2 more)

### Community 27 - "EcMailbox"
Cohesion: 0.13
Nodes (14): Exception, FirmwareModeReading, IDisposable, ManagementObject, ManagementScope, Func, EcMailbox, EcMailboxUnavailableException (+6 more)

### Community 28 - "Button"
Cohesion: 0.06
Nodes (29): IsChecked, BannerDismissButton, BannerRestartButton, CloseButton, DialogButtonPrimary, DialogButtonSecondary, FixButton, GameScanButton (+21 more)

### Community 29 - "CrashGuard"
Cohesion: 0.11
Nodes (19): Session, DateTimeOffset, Exception, List, TimeSpan, CrashGuard, SafeMode, UncleanPrevious (+11 more)

### Community 30 - "WindowsFaultsTests"
Cohesion: 0.17
Nodes (3): FaultEvaluation, Fact, WindowsFaultsTests

### Community 31 - "Localized"
Cohesion: 0.10
Nodes (14): ItemsControl, Property, DependencyObject, DependencyProperty, Func, List, TextBlock, Value (+6 more)

### Community 32 - "CpuLimits"
Cohesion: 0.09
Nodes (18): Bit, Now, Offset, PowerInfo, PowerLimits, Ratio, SinceBoot, IReadOnlyList (+10 more)

### Community 33 - "NoticeHistory"
Cohesion: 0.11
Nodes (21): Notice, DateTime, Notices, History, DateTimeOffset, IReadOnlyList, List, Notice (+13 more)

### Community 34 - "Elevation"
Cohesion: 0.12
Nodes (10): dynamic, Elevation, Fact, InlineData, Theory, ElevationPolicyTests, Profile, ProgramFiles (+2 more)

### Community 35 - "Api"
Cohesion: 0.10
Nodes (23): Api, GetSettingFn, InitializeFn, ProfileOutFn, SessionFn, SessionOutFn, Set, SetSettingFn (+15 more)

### Community 36 - ".RuleRow"
Cohesion: 0.12
Nodes (7): Task, FrameworkElement, Func, Grid, HashSet, List, ModeChoice

### Community 37 - ".Choose"
Cohesion: 0.12
Nodes (19): IEnumerable, IReadOnlyList, IdleLoadPicker, RunningItem, RunningKind, App, Background, Service (+11 more)

### Community 38 - ".RequestRestart"
Cohesion: 0.12
Nodes (10): Fix GPU Switch Restart Prompt & Windows Privilege Adjustment, Nextcalibur 0.5.8, Tested on, Luid, DllImport, EventArgs, IntPtr, MarshalAs (+2 more)

### Community 39 - "CeilingTestWindow"
Cohesion: 0.14
Nodes (13): CancellationTokenSource, Button, CancellationToken, CheckBox, Func, List, StackPanel, Task (+5 more)

### Community 40 - "TestPreflight"
Cohesion: 0.12
Nodes (14): Display, Signing: what it is and what it buys, IoCounters, ProcessLook, ConcurrentDictionary, Dictionary, DllImport, IntPtr (+6 more)

### Community 41 - ".LoadDefinitionsAsync"
Cohesion: 0.12
Nodes (15): Grid, Task, GpuPowerLimits, IEnumerable, PowerDefinition, PowerDefinitions, SetBy, Intel (+7 more)

### Community 42 - "Log"
Cohesion: 0.13
Nodes (8): Exception, Log, Folder, Fact, InlineData, Regex, Theory, LogInjectionTests

### Community 43 - "Fact"
Cohesion: 0.16
Nodes (8): ArgumentNullException, IList, Fact, GpuModeTests, Discrete, Hybrid, GpuSwitchProtocolTests, HardwareSupportTests

### Community 44 - ".RefreshIdleRows"
Cohesion: 0.13
Nodes (9): ComboBox, Func, Grid, Guid, Guid, IReadOnlyList, DllImport, IntPtr (+1 more)

### Community 45 - ".SignatureIsValid"
Cohesion: 0.14
Nodes (10): X509Certificate2, Fact, InlineData, Theory, X509Certificate2, SignatureForgeryTests, SignedByMicrosoft, Fact (+2 more)

### Community 46 - ".Warn"
Cohesion: 0.12
Nodes (4): Func, MessageBoxButton, MessageBoxResult, Task

### Community 47 - "Integrity"
Cohesion: 0.12
Nodes (11): Lazy, ProcessModule, Dictionary, HashSet, IReadOnlyList, Integrity, NvapiPath, NvmlPath (+3 more)

### Community 48 - "GpuModeService"
Cohesion: 0.16
Nodes (10): GpuLoad, FirmwareModeReading, GpuConfiguration, GpuMode, Discrete, Hybrid, Uma, GpuModeService (+2 more)

### Community 49 - "Fact"
Cohesion: 0.11
Nodes (14): OverlayDiagnosis, GuardMissing, NeedsRepair, OverlayIsStuck, RepairOutcome, Empty, Fact, Task (+6 more)

### Community 50 - ".OnClosing"
Cohesion: 0.09
Nodes (5): CancelEventArgs, Slider, ToggleButton, Action, TextBox

### Community 51 - "Authenticode"
Cohesion: 0.25
Nodes (14): CatalogInfo, DefaultDllImportSearchPaths, DllImport, Guid, IntPtr, MarshalAs, SafeFileHandle, Authenticode (+6 more)

### Community 52 - ".Check"
Cohesion: 0.14
Nodes (9): CommonAce, RegistryKey, MailboxAccess, MailboxAvailability, AccessNotGranted, Available, NotSupported, IdempotenceTests (+1 more)

### Community 53 - "ToggleButton"
Cohesion: 0.09
Nodes (22): OverheatWarningToggle, SelectAll, SettingAskGameMode, SettingAutoCooling, SettingAutoFanTurbo, SettingDisableNdu, SettingFixCrossDevice, SettingFixTextInputHost (+14 more)

### Community 54 - "Dependency"
Cohesion: 0.13
Nodes (15): CancellationToken, HttpClient, Task, Uri, Version, Dependency, ExpectedSigner, Id (+7 more)

### Community 55 - "FirmwareInventory"
Cohesion: 0.09
Nodes (22): IReadOnlyList, FirmwareInventory, BatteryChemistry, BatteryDesignMwh, BatteryName, BiosDate, BiosRelease, BiosVendor (+14 more)

### Community 56 - "CpuPowerReader"
Cohesion: 0.21
Nodes (6): ArgumentOutOfRangeException, DllImport, IntPtr, SafeFileHandle, CpuPowerReader, DriverInstalled

### Community 57 - ".For"
Cohesion: 0.22
Nodes (8): MemberData, Baseline, Fact, InlineData, Theory, ModeProfileTests, Modes, TheoryData

### Community 58 - "DotNetRuntimeDependency"
Cohesion: 0.16
Nodes (15): CancellationToken, HttpClient, JsonElement, Task, Uri, Version, DotNetRuntimeDependency, ExpectedSigner (+7 more)

### Community 59 - "MachineScanRecord"
Cohesion: 0.09
Nodes (22): DateTime, List, MachineScanRecord, BiosDate, BiosRelease, BiosVendor, BiosVersion, BoardProduct (+14 more)

### Community 60 - "Nextcalibur.Core.csproj"
Cohesion: 0.11
Nodes (14): net10.0-windows10.0.19041.0, Microsoft.NET.Test.Sdk (18.13.0), System.Diagnostics.EventLog (10.0.16), System.Management (10.0.16), Velopack (1.2.161), xunit (2.9.3), xunit.runner.visualstudio (4.0.2), Microsoft.NET.Sdk (+6 more)

### Community 61 - "DevicePowerSaving"
Cohesion: 0.20
Nodes (10): AcDc, Guid, IEnumerable, DevicePowerSaving, Off, DeviceSaving, Usb, Wifi (+2 more)

### Community 62 - "Timeouts"
Cohesion: 0.15
Nodes (12): Min, AcDc, Guid, IdleSetting, DisplayOff, Sleep, IdleTimeouts, Timeouts (+4 more)

### Community 63 - "ModeProfile"
Cohesion: 0.15
Nodes (12): AcDc, Dictionary, DllImport, Guid, IntPtr, IReadOnlyDictionary, IReadOnlyList, Baseline (+4 more)

### Community 64 - ".Dictionary"
Cohesion: 0.12
Nodes (10): IReadOnlyDictionary, IReadOnlyList, JsonSerializerOptions, AuditLog, AppVersion, Stable, Fact, AuditLogTests (+2 more)

### Community 65 - "BatteryModePolicy"
Cohesion: 0.22
Nodes (7): BatteryModePolicy, QuietMode, Remembered, Fact, BatteryModePolicyTests, Fact, SystemModesTests

### Community 66 - "Program"
Cohesion: 0.17
Nodes (5): ConsoleColor, B, G, R, Program

### Community 67 - "RestorePoint"
Cohesion: 0.17
Nodes (10): CreatedAt, RestorePointInfo, Sequence, DateTime, DllImport, RestorePoint, RestorePointInfo, RestorePointOutcome (+2 more)

### Community 68 - "BacklightKeyWatcher"
Cohesion: 0.12
Nodes (12): EventArrivedEventArgs, ManagementEventWatcher, BacklightKeyWatcher, FanTurbo, LedBrightness, Full, Half, Off (+4 more)

### Community 69 - ".Ask"
Cohesion: 0.25
Nodes (10): HttpStatusCode, CancellationToken, Fact, HttpRequestMessage, HttpResponseMessage, InlineData, Task, Theory (+2 more)

### Community 70 - "MemoryTrimmer"
Cohesion: 0.15
Nodes (13): MEMORYSTATUSEX, DateTime, Dictionary, DllImport, IntPtr, MarshalAs, MEMORYSTATUSEX, MemoryTrimmer (+5 more)

### Community 71 - ".ShowResult"
Cohesion: 0.20
Nodes (7): IEnumerable, IReadOnlyList, TimeSpan, CeilingStep, CeilingTest, Fact, CeilingTestTests

### Community 72 - "UpdateService"
Cohesion: 0.13
Nodes (13): DateTime, DispatcherTimer, HashSet, IProgress, Task, TimeSpan, UpdateService, Available (+5 more)

### Community 73 - ".CheckProgram"
Cohesion: 0.20
Nodes (5): Fact, IntegrityTests, Current, Exe, Manifest

### Community 74 - "analyse-autopsy.py"
Cohesion: 0.14
Nodes (17): collections, io, json, pathlib, pil, sys, describe_file(), load() (+9 more)

### Community 75 - "DarkMenuColours"
Cohesion: 0.11
Nodes (19): ProfessionalColorTable, Color, DarkMenuColours, CheckBackground, CheckPressedBackground, CheckSelectedBackground, ImageMarginGradientBegin, ImageMarginGradientEnd (+11 more)

### Community 76 - "ProcessPresence"
Cohesion: 0.23
Nodes (8): DllImport, HashSet, IntPtr, StringBuilder, ProcessPresence, Fact, ProcessPresenceTests, Self

### Community 77 - "TemperatureFusion"
Cohesion: 0.25
Nodes (9): DateTime, TimeSpan, TemperatureFusion, Offset, RegisterSetAside, Value, DateTime, Fact (+1 more)

### Community 78 - ".WarnAboutNewConflicts"
Cohesion: 0.17
Nodes (12): Problem, Detail, Dictionary, KeyEventArgs, ShortcutProblem, Duplicate, NotAKey, ReservedBySystem (+4 more)

### Community 79 - ".GetColour"
Cohesion: 0.22
Nodes (7): B, G, R, Fact, InlineData, Theory, LedStateTests

### Community 80 - "RuntimeDependencyTests"
Cohesion: 0.24
Nodes (5): Fact, InlineData, JsonElement, Theory, RuntimeDependencyTests

### Community 81 - "ColourWheel"
Cohesion: 0.14
Nodes (12): Control, Ellipse, MouseEventArgs, Canvas, DependencyProperty, Image, MouseButtonEventArgs, ColourWheel (+4 more)

### Community 82 - "microsoft_win32"
Cohesion: 0.12
Nodes (8): microsoft_win32, microsoft_win32_safehandles, Theme, Dark, Light, system_io, system_reflection, system_security

### Community 84 - "Unelevated"
Cohesion: 0.33
Nodes (7): ProcessInformation, DllImport, IntPtr, ProcessInformation, StartupInfo, Unelevated, StartupInfo

### Community 85 - "AcDc"
Cohesion: 0.19
Nodes (6): IReadOnlyList, AcDc, InlineData, Theory, Fact, IdleTimeoutsTests

### Community 86 - "LedController"
Cohesion: 0.26
Nodes (4): LedController, EffectiveBrightnessPercent, HardwareLevel, State

### Community 87 - "LedState"
Cohesion: 0.13
Nodes (15): Dictionary, LedBrightness, LedProfile, BrightnessPercent, Colours, Effect, LedState, ActiveProfile (+7 more)

### Community 88 - "FanGauge"
Cohesion: 0.15
Nodes (13): ContentControl, Brush, DependencyProperty, DrawingContext, Pen, FanGauge, ArcBrush, BladeBrush (+5 more)

### Community 89 - "DevicePowerState"
Cohesion: 0.28
Nodes (5): DevPropKey, DllImport, Guid, DevicePowerState, DevPropKey

### Community 90 - "DonutGauge"
Cohesion: 0.15
Nodes (12): Brush, DependencyProperty, DrawingContext, Pen, Size, DonutGauge, ArcBrush, BracketBrush (+4 more)

### Community 91 - "InstallFolderGuard"
Cohesion: 0.29
Nodes (4): FileSystemAccessRule, FileSystemRights, SecurityIdentifier, InstallFolderGuard

### Community 92 - "MachineHistory"
Cohesion: 0.28
Nodes (6): DateTime, IReadOnlyList, MachineHistory, DateTime, Fact, MachineHistoryTests

### Community 93 - "SegmentedBar"
Cohesion: 0.14
Nodes (12): FrameworkElement, Brush, DependencyProperty, DrawingContext, Size, SegmentedBar, LitBrush, Maximum (+4 more)

### Community 94 - "TrayPresence"
Cohesion: 0.15
Nodes (9): Icon, Item, NotifyIcon, List, Ms, Window, TrayPresence, Dark (+1 more)

### Community 95 - ".Set"
Cohesion: 0.30
Nodes (7): PowerThrottlingState, DllImport, IntPtr, EfficiencyMode, PowerThrottlingState, Fact, EfficiencyModeTests

### Community 96 - "Nextcalibur Control Center"
Cohesion: 0.14
Nodes (14): Building, Documents, Download, Hardware, Is it for your laptop?, Legal, Nextcalibur Control Center, Privacy (+6 more)

### Community 97 - ".RunAndRecord"
Cohesion: 0.22
Nodes (6): JsonSerializerOptions, MachineScan, Firmware, RecordPath, Fact, MachineScanTests

### Community 98 - ".HasAccess"
Cohesion: 0.25
Nodes (6): RawSecurityDescriptor, SecurityIdentifier, RawSecurityDescriptor, SecurityIdentifier, MailboxAccessCoverageTests, Me

### Community 99 - "LedZone"
Cohesion: 0.17
Nodes (8): RoutedPropertyChangedEventArgs, Color, LedZone, AllKeyboard, Everything, Left, Middle, Right

### Community 100 - "StackPanel"
Cohesion: 0.15
Nodes (13): BannerActions, CeilingRows, DefinitionRows, DialogActions, DriveTextStack, FnShortcutRows, IdleLoadRows, IdleRows (+5 more)

### Community 101 - "Grid"
Cohesion: 0.15
Nodes (12): DriveRowGrid, ModalDialogOverlay, PageDisplay, PageLighting, PagePower, PageSettings, PageSystem, ProgramRuleAddRow (+4 more)

### Community 102 - "PawnIoDependency"
Cohesion: 0.15
Nodes (11): CancellationToken, HttpClient, Task, Version, PawnIoDependency, ExpectedSigner, Id, Name (+3 more)

### Community 103 - "FnShortcuts"
Cohesion: 0.36
Nodes (4): DllImport, IntPtr, StringBuilder, FnShortcuts

### Community 104 - "StringsDictionaryTests"
Cohesion: 0.27
Nodes (6): Dictionary, Fact, InlineData, Theory, XNamespace, StringsDictionaryTests

### Community 105 - ".BuildMenu"
Cohesion: 0.23
Nodes (3): ContextMenuStrip, EventHandler, ToolStripMenuItem

### Community 106 - "ValueConverters.cs"
Cohesion: 0.29
Nodes (7): CultureInfo, IValueConverter, Regex, RpmToDoubleConverter, TemperatureToDoubleConverter, system_windows_data, Type

### Community 107 - "GPU mode ("Display Mode")"
Cohesion: 0.17
Nodes (12): 5. Other interfaces (no mailbox involved), Corrected: the software *can* switch, through its kernel driver, Found: the switch is one mailbox write, GPU mode ("Display Mode"), GPU sensors, Measured: the two buttons work by entirely different means, Out of scope: the refresh rate, Power management (+4 more)

### Community 108 - "Nextcalibur 0.5.2"
Cohesion: 0.17
Nodes (11): A log of its own, A proper installer, A restart you can cancel, CPU power, Every drive, It runs as administrator now, Nextcalibur 0.5.2, Power Mode within the System mode (+3 more)

### Community 109 - "Nextcalibur 0.5.4"
Cohesion: 0.17
Nodes (11): Nextcalibur 0.5.4, Privacy, Quieter in the background, Security, Security, the second pass, Smaller, Tested on, The language row (+3 more)

### Community 110 - "Strings"
Cohesion: 0.27
Nodes (6): ResourceDictionary, Strings, Current, UiLanguage, English, Turkish

### Community 111 - "Border"
Cohesion: 0.17
Nodes (12): Banner, Bd, DriveDivider, NoticesBadge, NoticesPanel, PreviewA, PreviewB, PreviewC (+4 more)

### Community 112 - "VendorSoftware"
Cohesion: 0.23
Nodes (4): DateTime, TimeSpan, VendorSoftware, UninstallCommand

### Community 113 - "PackageTemperatureTests"
Cohesion: 0.41
Nodes (4): Fact, InlineData, Theory, PackageTemperatureTests

### Community 114 - ".CheckShape"
Cohesion: 0.36
Nodes (3): IEnumerable, Fact, FnShortcutsTests

### Community 115 - "FnShortcut"
Cohesion: 0.17
Nodes (10): List, FnAction, FanTurbo, KeyboardBacklight, SystemMode, FnShortcut, Action, Enabled (+2 more)

### Community 116 - "SmiCommandTests"
Cohesion: 0.27
Nodes (5): ArgumentException, Fact, InlineData, Theory, SmiCommandTests

### Community 117 - "Hardware Protocol"
Cohesion: 0.18
Nodes (11): 1. Transport — ACPI-WMI mailbox, 2. Command structure, 3. Thermal / fan — `a1 = 0x0200`, 6. Safety rules, 7. Not supported, Call sequence, Command families (`a0`), Hardware Protocol (+3 more)

### Community 118 - "Nextcalibur 0.5.3"
Cohesion: 0.18
Nodes (10): A guided tour, A Settings page, Also, Cheaper, Everything opened for you opens as you, Installed under Program Files, Nextcalibur 0.5.3, Tested on (+2 more)

### Community 119 - ".Sanitised"
Cohesion: 0.29
Nodes (4): Fact, InlineData, Theory, HostileSettingsTests

### Community 120 - "SupportVerdict"
Cohesion: 0.20
Nodes (10): IReadOnlyList, HardwareSupport, SupportLevel, ReadOnly, Supported, Unsupported, SupportVerdict, AllowsReads (+2 more)

### Community 121 - "HotkeyModifiers"
Cohesion: 0.22
Nodes (8): HotkeyModifiers, Alt, Control, None, Shift, Windows, InlineData, Theory

### Community 122 - ".ToHsv"
Cohesion: 0.22
Nodes (6): DependencyPropertyChangedEventArgs, Hue, Saturation, Color, DependencyObject, Value

### Community 123 - "NoticeGate"
Cohesion: 0.20
Nodes (6): Key, Show, List, NoticeGate, ShouldWait, WaitingCount

### Community 124 - "ThemeService"
Cohesion: 0.20
Nodes (8): Theme, ThemePreference, Dark, Light, System, ThemeService, Preference, Resolved

### Community 125 - "NvidiaDriverState"
Cohesion: 0.29
Nodes (6): DllImport, EssentialDrivers, NvidiaDriverState, Missing, NoCard, Present

### Community 126 - ".Parse"
Cohesion: 0.29
Nodes (4): List, MemoryModule, Fact, FirmwareInventoryTests

### Community 127 - "WordsInCodeTests"
Cohesion: 0.31
Nodes (5): Fact, IEnumerable, Regex, XNamespace, WordsInCodeTests

### Community 128 - "IntPtr"
Cohesion: 0.42
Nodes (4): DllImport, IntPtr, Program, SYSTEM_HANDLE_TABLE_ENTRY_INFO_EX

### Community 129 - "Nextcalibur on a machine that has never had the vendor software"
Cohesion: 0.22
Nodes (8): Machine-wide modifications, Nextcalibur on a machine that has never had the vendor software, The mailbox is firmware; reaching it is a matter of rights, The vendor's settings are never touched, Verified, What degrades, and how, What the application depends on, What the vendor's uninstaller does to a running Nextcalibur

### Community 130 - "README.md"
Cohesion: 0.36
Nodes (3): How it works, Questions people ask, Using it

### Community 131 - "Nextcalibur 0.5.0"
Cohesion: 0.22
Nodes (8): A machine that is not this one gets nothing to click, Graphics mode, all three, Install, uninstall, start, Keyboard backlight and Fn+Space, Living beside, and after, the vendor's software, Nextcalibur 0.5.0, System mode is now the whole mode, Under the hood

### Community 133 - "LedEffect"
Cohesion: 0.22
Nodes (8): LedEffect, Blink, Breathing, ColourCycle, Heartbeat, Off, Static, Wave

### Community 134 - "ThermalSample"
Cohesion: 0.33
Nodes (3): DateTimeOffset, ThermalReader, ThermalSample

### Community 136 - ".IsSystemFileSignedBy"
Cohesion: 0.39
Nodes (3): Fact, SystemFileTrustTests, Cmd

### Community 137 - "Probe"
Cohesion: 0.22
Nodes (8): Version, Probe, ExpectedSigner, Id, Name, Purpose, SilentInstallArguments, UninstallKey

### Community 138 - "CeilingTests"
Cohesion: 0.31
Nodes (5): Baseline, Fact, InlineData, Theory, CeilingTests

### Community 139 - ".ArrangeOverride"
Cohesion: 0.25
Nodes (3): BitmapSource, Size, Rect

### Community 140 - "Nextcalibur 0.5.1"
Cohesion: 0.25
Nodes (7): Display Mode, Nextcalibur 0.5.1, Overheat warning, per chip, Small things, The readings, on every page, The window's own dialogues, Updates, on your terms

### Community 141 - "Nextcalibur 0.5.5"
Cohesion: 0.25
Nodes (6): Deep memory & resource leak eradication, Discrete GPU sleep protection in Hybrid mode, Nextcalibur 0.5.5, Startup preferences & installer accuracy, Tested on, Zero-bottleneck gaming & heavy workload architecture

### Community 142 - ".Values_are_the_ones_measured_from_the_vendor"
Cohesion: 0.32
Nodes (4): Fact, InlineData, Theory, ThermalProfileTests

### Community 143 - "IntegrityKind"
Cohesion: 0.25
Nodes (8): IntegrityKind, FolderWritable, ModuleUnsigned, NvmlUntrusted, PawnIoUntrusted, ProgramChanged, ProgramUnverified, RuntimeUntrusted

### Community 144 - "Test-Ui.ps1"
Cohesion: 0.39
Nodes (5): Enabled(), Find(), Invoke(), Say(), Text()

### Community 145 - "Text"
Cohesion: 0.38
Nodes (7): RpmToDoubleConverter, Text, CpuFanGauge, CpuName, GpuFanGauge, GpuName, FanGauge

### Community 146 - "Strings.cs"
Cohesion: 0.33
Nodes (5): Nextcalibur.Core, Func, Words, Resolver, system_globalization

### Community 147 - "4. LED — `a1 = 0x0100`"
Cohesion: 0.29
Nodes (7): 4. LED — `a1 = 0x0100`, A sweep of the registers nobody uses (read only, 11 September 2026), Brightness (`B`), Devices (`a2`), Effects (`E`), Read (`a0 = 0xFA00`), Write (`a0 = 0xFB00`)

### Community 148 - "Nextcalibur 0.5.9"
Cohesion: 0.29
Nodes (6): Corrections to the 0.5.5 notes, Fixed, .NET 10, Nextcalibur 0.5.9, Nothing outside the application changes it, Tested on

### Community 149 - "Nextcalibur 0.6.0"
Cohesion: 0.29
Nodes (6): Heat, Keyboard, Nextcalibur 0.6.0, Safety and records, Smaller, Tested on

### Community 150 - ".ForegroundProcess"
Cohesion: 0.38
Nodes (4): DllImport, IntPtr, Name, Pid

### Community 151 - "TourPage"
Cohesion: 0.29
Nodes (7): TourPage, Any, Display, Lighting, Power, Settings, System

### Community 152 - "Log-Graphics.ps1"
Cohesion: 0.48
Nodes (5): Get-BootStamp(), Get-Nvidia(), Get-RegGpuMode(), Sample(), Write-Header()

### Community 153 - "Privacy"
Cohesion: 0.33
Nodes (6): Changes, Children of the application, Privacy, What it reads, What leaves the machine, What stays on the machine

### Community 154 - "Nextcalibur 0.6.2"
Cohesion: 0.33
Nodes (5): Fixed, New, Nextcalibur 0.6.2, Tested on, Updated

### Community 155 - "Nextcalibur 0.7.0"
Cohesion: 0.33
Nodes (5): Fixed, New, Nextcalibur 0.7.0, Tested on, Updated

### Community 156 - "Nextcalibur 0.7.3"
Cohesion: 0.33
Nodes (5): Fixed, New, Nextcalibur 0.7.3, Tested on, Updated

### Community 157 - "Releasing, and signing"
Cohesion: 0.33
Nodes (6): How a release happens, Releasing, and signing, Repository settings that matter, The history rewrite of 13 September 2026, The routes, Wiring it into the workflow

### Community 158 - "Security"
Cohesion: 0.33
Nodes (6): Attacks that were tried, How releases are made, Reporting, Security, Supported versions, What counts

### Community 159 - "ComboBox"
Cohesion: 0.33
Nodes (6): IdleScreenSaver, ProgramRuleMode, ProgramRuleName, SettingBatteryMode, SettingNvPower, ComboBox

### Community 162 - "MachineWideGate"
Cohesion: 0.33
Nodes (4): Mutex, TimeSpan, MachineWideGate, system_threading

### Community 163 - "PowerSource"
Cohesion: 0.40
Nodes (4): DllImport, PowerSource, SystemPowerStatus, SystemPowerStatus

### Community 164 - "Notice"
Cohesion: 0.40
Nodes (4): Interoperability, Notice, Third-party components, What this repository does not contain

### Community 165 - "Nextcalibur 0.5.11"
Cohesion: 0.40
Nodes (4): Added, Fixed, Nextcalibur 0.5.11, Tested on

### Community 166 - "Nextcalibur 0.7.1"
Cohesion: 0.40
Nodes (4): Fixed, New, Nextcalibur 0.7.1, Tested on

### Community 167 - "Nextcalibur 0.7.2"
Cohesion: 0.40
Nodes (4): Fixed, New, Nextcalibur 0.7.2, Tested on

### Community 168 - "SmiSubsystem"
Cohesion: 0.40
Nodes (5): SmiSubsystem, DisplayMode, Led, Profile, Thermal

### Community 171 - "Grant-MailboxAccess.ps1"
Cohesion: 0.60
Nodes (3): Get-CurrentDescriptor(), Show-State(), Test-CanReadSecurityKey()

### Community 173 - "Trace-ModeSwitch.ps1"
Cohesion: 0.70
Nodes (4): Get-Drivers(), Get-RegistryValues(), Get-State(), Get-VendorFiles()

### Community 174 - "Keycaps"
Cohesion: 0.50
Nodes (4): Background, Keycaps, TourShade, Path

### Community 175 - "DriveGauge"
Cohesion: 0.50
Nodes (4): Percent, DriveGauge, RamGauge, DonutGauge

### Community 176 - "Nextcalibur 0.5.10"
Cohesion: 0.50
Nodes (3): Fixed, Nextcalibur 0.5.10, Tested on

### Community 177 - "Nextcalibur 0.5.12"
Cohesion: 0.50
Nodes (3): Changed, Nextcalibur 0.5.12, Tested on

### Community 178 - "Nextcalibur 0.5.6"
Cohesion: 0.50
Nodes (3): Nextcalibur 0.5.6, Tested on, Windows Installed Apps & Control Panel registration

### Community 179 - "Nextcalibur 0.6.1"
Cohesion: 0.50
Nodes (3): Fixed, Nextcalibur 0.6.1, Tested on

### Community 180 - "BrightnessSlider"
Cohesion: 0.50
Nodes (4): BrightnessSlider, CpuWarnSlider, GpuWarnSlider, Slider

### Community 181 - ".Modules_are_the_released_ones"
Cohesion: 0.50
Nodes (3): InlineData, Theory, PawnIoModuleTests

### Community 182 - "Tools"
Cohesion: 0.50
Nodes (3): Captures (`trace/`), Still worth running, Tools

### Community 185 - "CpuWarnValue"
Cohesion: 0.67
Nodes (3): CpuWarnValue, GpuWarnValue, TextBox

### Community 186 - "DialogCheck"
Cohesion: 0.67
Nodes (3): DialogCheck, FnSelectAll, CheckBox

### Community 187 - "EffectPanel"
Cohesion: 0.67
Nodes (3): EffectPanel, ProfileRow, UniformGrid

### Community 188 - "PART_ContentHost"
Cohesion: 0.67
Nodes (3): PART_ContentHost, SettingsScroll, ScrollViewer

## Knowledge Gaps
- **626 isolated node(s):** `OverlayRepairPending`, `Accepted`, `SelectedColour`, `VisualChildrenCount`, `Diameter` (+621 more)
  These have ≤1 connection - possible missing edges or undocumented components. (Counts symbols only; 1208 node(s) total have ≤1 connection when file, concept and rationale nodes are included.)
- **34 thin communities (<3 nodes) omitted from report** — run `graphify query` to explore isolated nodes.

## Suggested Questions
_Questions this graph is uniquely positioned to answer:_

- **Why does `MainWindow` connect `MainWindow` to `SystemMode`, `GpuClockReader`, `AppSettings`, `.Get`, `Nextcalibur.Core.Configuration`, `LedEffect`, `.OnLoaded`, `ThermalSample`, `RunawayWatchTests`, `WindowsFaults`, `ProgramRule`, `Window`, `Nextcalibur 0.5.5`, `IShellLinkW`, `RadioButton`, `PlanTuning`, `ResourceDictionary`, `SystemInfo`, `.ForegroundProcess`, `CoolingPolicyTests`, `TourPage`, `UserPresence`, `EcMailbox`, `Button`, `Localized`, `.RunLighting`, `.RuleRow`, `.Choose`, `.RequestRestart`, `CeilingTestWindow`, `.LoadDefinitionsAsync`, `.RefreshIdleRows`, `.Warn`, `Integrity`, `GpuModeService`, `.OnClosing`, `ToggleButton`, `CpuPowerReader`, `DevicePowerSaving`, `Timeouts`, `ModeProfile`, `BatteryModePolicy`, `BacklightKeyWatcher`, `UpdateService`, `TemperatureFusion`, `.WarnAboutNewConflicts`, `.ApplyFnShortcuts`, `AcDc`, `LedController`, `TrayPresence`, `LedZone`, `Grid`, `Strings`, `VendorSoftware`, `FnShortcut`, `SupportVerdict`, `ThemeService`, `NvidiaDriverState`?**
  _High betweenness centrality (0.494) - this node is a cross-community bridge._
- **Why does `Window` connect `Window` to `MainWindow`, `.OnLoaded`, `RadioButton`, `Text`, `Button`, `ComboBox`, `.RunLighting`, `Keycaps`, `DriveGauge`, `BrightnessSlider`, `ToggleButton`, `CpuWarnValue`, `DialogCheck`, `EffectPanel`, `PART_ContentHost`, `ColGauge`, `DialogProgress`, `DriveDot`, `DriveList`, `NoticesPopup`, `TourCanvas`, `Wheel`, `StackPanel`, `Grid`, `Border`?**
  _High betweenness centrality (0.096) - this node is a cross-community bridge._
- **Why does `DependencyStatus` connect `.OnLoaded` to `MainWindow`, `.InstallAsync`, `Nextcalibur.Core.Security`, `Dependency`?**
  _High betweenness centrality (0.065) - this node is a cross-community bridge._
- **Are the 12 inferred relationships involving `AppSettings` (e.g. with `.A_polling_interval_from_the_file_is_a_sane_one()` and `.A_warning_threshold_from_the_file_is_a_sane_one()`) actually correct?**
  _`AppSettings` has 12 INFERRED edges - model-reasoned connections that need verification._
- **What connects `OverlayRepairPending`, `Accepted`, `SelectedColour` to the rest of the system?**
  _626 weakly-connected nodes found - possible documentation gaps or missing edges._
- **Should `MainWindow` be split into smaller, more focused modules?**
  _Cohesion score 0.01833839918946302 - nodes in this community are weakly interconnected._
- **Should `SystemMode` be split into smaller, more focused modules?**
  _Cohesion score 0.057813911472448055 - nodes in this community are weakly interconnected._