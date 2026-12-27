# Graph Report - nextcalibur-control-center  (2026-12-27)

## Corpus Check
- 227 files · ~272,174 words
- Verdict: corpus is large enough that graph structure adds value.
- Unclassified: 10 file(s) not represented in the graph (top: (none) 4, .wsb 2, .iss 1)

## Summary
- 3880 nodes · 8612 edges · 213 communities (179 shown, 34 thin omitted)
- Extraction: 94% EXTRACTED · 6% INFERRED · 0% AMBIGUOUS · INFERRED: 518 edges (avg confidence: 0.84)
- Token cost: 0 input · 0 output

## Graph Freshness
- Built from commit: `f9d56c38`
- Run `git rev-parse HEAD` and compare to check if the graph is stale.
- Run `graphify update .` after code changes (no API cost).

## Community Hubs (Navigation)
- MainWindow
- AppSettings
- .Get
- CeilingTestWindow
- .OnLoaded
- ProtectedStore
- ProgramRule
- Nextcalibur.Core.Configuration
- GameLibrary
- RunawayWatchTests
- .Warn
- FnShortcut
- xunit
- UpdateService
- WindowsFaults
- IShellLinkW
- RadioButton
- Nextcalibur.Core.Hardware
- ProcessPresence
- TextBlock
- Fact
- ResourceDictionary
- PlanTuning
- UserPresence
- CoolingPolicyTests
- .Choose
- NetworkCostTests
- Localized
- Window
- GpuClockReader
- .Check
- WindowsFaultsTests
- .RequestRestart
- CrashGuard
- CpuLimits
- SystemInfo
- .Main
- InstallFolderGuard
- Api
- Fact
- Nextcalibur.Core.Security
- Elevation
- .OnClosing
- TrayPresence
- SystemModeService
- LedState
- Log
- Dependency
- .RefreshIdleRows
- EcMailbox
- .Get
- .SignatureIsValid
- .For
- Fact
- Program
- Integrity
- .LoadDefinitionsAsync
- ToggleButton
- Authenticode
- .ApplyFnShortcuts
- FirmwareInventory
- DotNetRuntimeDependency
- MachineScanRecord
- RestorePoint
- Nextcalibur.Core.csproj
- CpuPowerReader
- BacklightKeyWatcher
- .Ask
- DependencyStatus
- .Dictionary
- DevicePowerSaving
- .CheckProgram
- analyse-autopsy.py
- ModeProfileTests
- MemoryTrimmer
- DarkMenuColours
- PowerOverlayService
- NoticeHistory
- TemperatureFusion
- SmiCommand
- RuntimeDependencyTests
- ColourWheel
- .GetColour
- DevicePowerState
- Unelevated
- LedController
- FanGauge
- .Set
- DonutGauge
- ThemeService
- Integrity.cs
- BatteryModePolicy
- SegmentedBar
- SystemMode
- Nextcalibur Control Center
- .RunAndRecord
- .Write
- .PowerModeControls
- CpuClockReader
- StackPanel
- Grid
- StringsDictionaryTests
- ValueConverters.cs
- GPU mode ("Display Mode")
- Nextcalibur 0.5.2
- Nextcalibur 0.5.4
- Strings
- Border
- PackageTemperatureTests
- AcDc
- Hardware Protocol
- Nextcalibur 0.5.3
- .Run
- CoreLoad
- .ToHsv
- NvidiaDriverState
- .Parse
- SupportVerdict
- IntPtr
- Nextcalibur on a machine that has never had the vendor software
- README.md
- Nextcalibur 0.5.0
- Notices
- LedEffect
- PawnIoDependency
- EcMailbox.cs
- .IsSystemFileSignedBy
- Probe
- CeilingTests
- .ArrangeOverride
- Nextcalibur 0.5.1
- .RefreshIdleLoadRows
- Toasts
- ThermalSample
- NduFix
- .Recommended
- IntegrityKind
- Test-Ui.ps1
- Text
- 4. LED — `a1 = 0x0100`
- Nextcalibur 0.5.5
- Nextcalibur 0.5.9
- Nextcalibur 0.6.0
- Releasing, and signing
- .ForegroundProcess
- TourPage
- .Current
- Notice
- MachineWideGate
- BatteryModePolicy.cs
- .Values_are_the_ones_measured_from_the_vendor
- Log-Graphics.ps1
- Privacy
- Nextcalibur 0.6.2
- Nextcalibur 0.7.0
- Nextcalibur 0.7.3
- Nextcalibur 0.7.4
- Security
- DriveRow
- ComboBox
- LedZone
- SystemModesTests
- Notice
- Nextcalibur 0.5.11
- Nextcalibur 0.7.1
- Nextcalibur 0.7.2
- AppIdentity.cs
- .Set
- .Read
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
- .GpuAwakeFault_identifies_true_stuck_awake_conditions
- Tools
- 0.5.7.md
- CpuWarnValue
- DialogCheck
- EffectPanel
- .OnMinimiseToTrayClick
- PART_ContentHost
- .Gpu_awake_fault_condition_evaluates_correctly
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
1. `MainWindow` - 461 edges
2. `Window` - 208 edges
3. `AppSettings` - 99 edges
4. `Nextcalibur.Core.Hardware` - 77 edges
5. `SystemMode` - 71 edges
6. `Nextcalibur.Core.Configuration` - 54 edges
7. `Nextcalibur.Core.Power` - 52 edges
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
Nodes (95): Added, Border, DeferredOverheat, Found, GameEnd, GameSession, HwndSource, ObservableCollection (+87 more)

### Community 1 - "AppSettings"
Cohesion: 0.03
Nodes (70): DateTime, Dictionary, FnShortcut, JsonElement, Limits, List, ProgramRule, SystemMode (+62 more)

### Community 2 - ".Get"
Cohesion: 0.07
Nodes (10): PowerModeChangedEventArgs, Task, FrameworkElement, Func, Grid, List, Guid, Ours (+2 more)

### Community 3 - "CeilingTestWindow"
Cohesion: 0.06
Nodes (34): CancellationTokenSource, Display, IoCounters, ProcessLook, Button, CancellationToken, CheckBox, Func (+26 more)

### Community 4 - ".OnLoaded"
Cohesion: 0.07
Nodes (13): AssemblyInformationalVersionAttribute, Asynchronous dispatcher & UI thread hardening, MessageBoxButton, MessageBoxResult, Window, Dialogs, Owner, Dictionary (+5 more)

### Community 5 - "ProtectedStore"
Cohesion: 0.07
Nodes (26): Content, DirectorySecurity, Hash, IReadOnlyList, JsonSerializerOptions, AuditLog, AppVersion, Dictionary (+18 more)

### Community 6 - "ProgramRule"
Cohesion: 0.05
Nodes (36): HashSet, IEnumerable, IReadOnlyDictionary, TimeSpan, GameSessions, DateTime, GeneratedRegex, IEnumerable (+28 more)

### Community 7 - "Nextcalibur.Core.Configuration"
Cohesion: 0.08
Nodes (29): Nextcalibur.App, Nextcalibur.App.Controls, Nextcalibur.Core, Nextcalibur.Core.Configuration, system_drawing, system_globalization, system_linq, system_windows (+21 more)

### Community 8 - "GameLibrary"
Cohesion: 0.07
Nodes (20): Folder, Dictionary, GeneratedRegex, HashSet, IEnumerable, IReadOnlyDictionary, IReadOnlyList, List (+12 more)

### Community 9 - "RunawayWatchTests"
Cohesion: 0.06
Nodes (37): Cpu, CpuMs, DateTime, Dictionary, Func, HashSet, IReadOnlyDictionary, IReadOnlyList (+29 more)

### Community 10 - ".Warn"
Cohesion: 0.05
Nodes (15): Key, Show, SolidColorBrush, Guid, Ours, Plan, Task, Func (+7 more)

### Community 11 - "FnShortcut"
Cohesion: 0.07
Nodes (33): DllImport, IEnumerable, IntPtr, List, StringBuilder, FnAction, FanTurbo, KeyboardBacklight (+25 more)

### Community 12 - "xunit"
Cohesion: 0.09
Nodes (6): Nextcalibur.Core.Tests, Nextcalibur.Core.Power, nextcalibur_core_power_plantuning_acdc, system_text_regularexpressions, system_xml_linq, xunit

### Community 13 - "UpdateService"
Cohesion: 0.06
Nodes (26): FileStream, IOException, DateTime, DispatcherTimer, HashSet, Task, TimeSpan, UpdateService (+18 more)

### Community 14 - "WindowsFaults"
Cohesion: 0.08
Nodes (34): EnumWindowsProc, IO_COUNTERS, Process, PROCESS_MEMORY_COUNTERS, ProcessMetrics, Share, DateTime, Dictionary (+26 more)

### Community 15 - "IShellLinkW"
Cohesion: 0.07
Nodes (14): IPropertyStore, PropertyKey, PropVariant, DllImport, Guid, IEnumerable, IntPtr, StringBuilder (+6 more)

### Community 16 - "RadioButton"
Cohesion: 0.06
Nodes (42): FxBlink, FxBreathing, FxCycle, FxHeartbeat, FxStatic, FxWave, ModeBalanced, ModeDiscrete (+34 more)

### Community 17 - "Nextcalibur.Core.Hardware"
Cohesion: 0.08
Nodes (13): Nextcalibur.Cli, Nextcalibur.Core.Input, Nextcalibur.Core.Hardware, microsoft_win32, microsoft_win32_safehandles, system_componentmodel, system_diagnostics, system_io (+5 more)

### Community 18 - "ProcessPresence"
Cohesion: 0.09
Nodes (18): DateTime, IReadOnlyList, MachineHistory, DllImport, HashSet, IntPtr, StringBuilder, ProcessPresence (+10 more)

### Community 19 - "TextBlock"
Cohesion: 0.05
Nodes (44): Detail, PercentText, BannerBody, BannerTitle, BrightnessValue, CpuClock, CpuFan, CpuTemp (+36 more)

### Community 20 - "Fact"
Cohesion: 0.10
Nodes (10): Func, IEnumerable, IReadOnlyList, Version, RetirementEntry, Trace, Fact, FootprintTests (+2 more)

### Community 21 - "ResourceDictionary"
Cohesion: 0.07
Nodes (40): ActualWidth, IsDropDownOpen, Size, Arrow, Bar, Bg, Blade, Box (+32 more)

### Community 22 - "PlanTuning"
Cohesion: 0.14
Nodes (17): Floor, Marker, Original, AcDc, DllImport, Guid, IEnumerable, IntPtr (+9 more)

### Community 23 - "UserPresence"
Cohesion: 0.11
Nodes (14): LastInputInfo, MonitorInfo, NotificationState, Rect, SessionSwitchEventArgs, DateTime, DllImport, IntPtr (+6 more)

### Community 24 - "CoolingPolicyTests"
Cohesion: 0.08
Nodes (26): Margin, DateTime, Dictionary, Name, Pid, GameSession, FirstSeenUtc, Looks (+18 more)

### Community 25 - ".Choose"
Cohesion: 0.10
Nodes (22): IEnumerable, IReadOnlyList, SystemMode, IdleLoadPicker, RunningItem, RunningKind, App, Background (+14 more)

### Community 26 - "NetworkCostTests"
Cohesion: 0.11
Nodes (26): Answer, Bytes, Count, HttpMessageHandler, CancellationToken, ConcurrentDictionary, HttpClient, Task (+18 more)

### Community 27 - "Localized"
Cohesion: 0.09
Nodes (15): ItemsControl, Property, DependencyObject, DependencyProperty, Func, List, TextBlock, Value (+7 more)

### Community 28 - "Window"
Cohesion: 0.09
Nodes (37): TemperatureToDoubleConverter, Foreground, IsChecked, IsMouseOver, ItemsSource.Count, Name, BannerDismissButton, BannerRestartButton (+29 more)

### Community 29 - "GpuClockReader"
Cohesion: 0.13
Nodes (14): NvmlProcessInfo, NvmlUtilisation, DateTime, DllImport, Func, IntPtr, IReadOnlyList, TimeSpan (+6 more)

### Community 30 - ".Check"
Cohesion: 0.09
Nodes (15): CommonAce, RawSecurityDescriptor, RegistryKey, SecurityIdentifier, MailboxAccess, MailboxAvailability, AccessNotGranted, Available (+7 more)

### Community 31 - "WindowsFaultsTests"
Cohesion: 0.16
Nodes (3): FaultEvaluation, Fact, WindowsFaultsTests

### Community 32 - ".RequestRestart"
Cohesion: 0.10
Nodes (10): Fix GPU Switch Restart Prompt & Windows Privilege Adjustment, Nextcalibur 0.5.8, Tested on, Luid, DllImport, EventArgs, IntPtr, MarshalAs (+2 more)

### Community 33 - "CrashGuard"
Cohesion: 0.11
Nodes (19): Session, DateTimeOffset, Exception, List, TimeSpan, CrashGuard, SafeMode, UncleanPrevious (+11 more)

### Community 34 - "CpuLimits"
Cohesion: 0.09
Nodes (19): ArgumentOutOfRangeException, Bit, Now, Offset, PowerInfo, PowerLimits, Ratio, SinceBoot (+11 more)

### Community 35 - "SystemInfo"
Cohesion: 0.10
Nodes (16): MemoryStatusEx, DriveUse, DllImport, IReadOnlyList, MarshalAs, DriveUse, Name, MemoryStatusEx (+8 more)

### Community 36 - ".Main"
Cohesion: 0.12
Nodes (9): The threat model, and what the code does about it, Application, DllImport, Mutex, App, OverlayRepairPending, RegistryKey, Footprint (+1 more)

### Community 37 - "InstallFolderGuard"
Cohesion: 0.14
Nodes (10): FileSystemAccessRule, FileSystemRights, SecurityIdentifier, InstallFolderGuard, Fact, InlineData, Theory, ElevationPolicyTests (+2 more)

### Community 38 - "Api"
Cohesion: 0.11
Nodes (23): Api, GetSettingFn, InitializeFn, ProfileOutFn, SessionFn, SessionOutFn, Set, SetSettingFn (+15 more)

### Community 39 - "Fact"
Cohesion: 0.15
Nodes (9): ArgumentNullException, IList, HardwareSupport, Fact, GpuModeTests, Discrete, Hybrid, GpuSwitchProtocolTests (+1 more)

### Community 40 - "Nextcalibur.Core.Security"
Cohesion: 0.12
Nodes (9): Nextcalibur.Core.Dependencies, Nextcalibur.Core.Security, Nextcalibur.Core.Tests.Attacks, system_collections_concurrent, system_net, system_net_http, system_security_cryptography_x509certificates, system_text_json (+1 more)

### Community 41 - "Elevation"
Cohesion: 0.13
Nodes (7): dynamic, Encoding, DllImport, Elevation, CardSwitchTasks, Fact, TaskFolderTests

### Community 42 - ".OnClosing"
Cohesion: 0.08
Nodes (11): CancelEventArgs, SizeChangedEventArgs, FrameworkElement, KeyEventArgs, RoutedEventArgs, TourStep, Body, SectionName (+3 more)

### Community 43 - "TrayPresence"
Cohesion: 0.11
Nodes (13): ContextMenuStrip, EventHandler, Icon, Item, NotifyIcon, List, Ms, Window (+5 more)

### Community 44 - "SystemModeService"
Cohesion: 0.17
Nodes (8): Dictionary, DllImport, Guid, IntPtr, IReadOnlyDictionary, Ours, Plan, SystemModeService

### Community 45 - "LedState"
Cohesion: 0.11
Nodes (19): Dictionary, LedBrightness, LedProfile, BrightnessPercent, Colours, Effect, LedState, ActiveProfile (+11 more)

### Community 46 - "Log"
Cohesion: 0.13
Nodes (8): Exception, Log, Folder, Fact, InlineData, Regex, Theory, LogInjectionTests

### Community 47 - "Dependency"
Cohesion: 0.11
Nodes (18): CancellationToken, HttpClient, Task, Uri, Version, Dependency, ExpectedSigner, Id (+10 more)

### Community 48 - ".RefreshIdleRows"
Cohesion: 0.12
Nodes (9): Kept, ComboBox, Func, Grid, Guid, Guid, IReadOnlyList, Plan (+1 more)

### Community 49 - "EcMailbox"
Cohesion: 0.16
Nodes (10): Exception, FirmwareModeReading, IDisposable, ManagementObject, ManagementScope, Func, EcMailbox, EcMailboxUnavailableException (+2 more)

### Community 50 - ".Get"
Cohesion: 0.14
Nodes (12): FirmwareModeReading, GpuConfiguration, GpuMode, Discrete, Hybrid, Uma, GpuModeService, SwitchOutcome (+4 more)

### Community 51 - ".SignatureIsValid"
Cohesion: 0.15
Nodes (10): X509Certificate2, Fact, InlineData, Theory, X509Certificate2, SignatureForgeryTests, SignedByMicrosoft, Fact (+2 more)

### Community 52 - ".For"
Cohesion: 0.15
Nodes (13): AcDc, Dictionary, DllImport, Guid, IntPtr, IReadOnlyDictionary, IReadOnlyList, Baseline (+5 more)

### Community 53 - "Fact"
Cohesion: 0.11
Nodes (14): OverlayDiagnosis, GuardMissing, NeedsRepair, OverlayIsStuck, RepairOutcome, Empty, Fact, Task (+6 more)

### Community 54 - "Program"
Cohesion: 0.15
Nodes (5): ConsoleColor, B, G, R, Program

### Community 55 - "Integrity"
Cohesion: 0.12
Nodes (11): Lazy, ProcessModule, Dictionary, HashSet, IReadOnlyList, Integrity, NvapiPath, NvmlPath (+3 more)

### Community 56 - ".LoadDefinitionsAsync"
Cohesion: 0.15
Nodes (13): Task, IEnumerable, PowerDefinition, PowerDefinitions, SetBy, Intel, LaptopMaker, Nextcalibur (+5 more)

### Community 57 - "ToggleButton"
Cohesion: 0.08
Nodes (24): LedPower, OverheatWarningToggle, SelectAll, SettingAskGameMode, SettingAutoCooling, SettingAutoFanTurbo, SettingDisableNdu, SettingFixCrossDevice (+16 more)

### Community 58 - "Authenticode"
Cohesion: 0.25
Nodes (14): CatalogInfo, DefaultDllImportSearchPaths, DllImport, Guid, IntPtr, MarshalAs, SafeFileHandle, Authenticode (+6 more)

### Community 59 - ".ApplyFnShortcuts"
Cohesion: 0.13
Nodes (6): Problem, Detail, Dictionary, DllImport, IntPtr, KeyEventArgs

### Community 60 - "FirmwareInventory"
Cohesion: 0.09
Nodes (22): IReadOnlyList, FirmwareInventory, BatteryChemistry, BatteryDesignMwh, BatteryName, BiosDate, BiosRelease, BiosVendor (+14 more)

### Community 61 - "DotNetRuntimeDependency"
Cohesion: 0.16
Nodes (15): CancellationToken, HttpClient, JsonElement, Task, Uri, Version, DotNetRuntimeDependency, ExpectedSigner (+7 more)

### Community 62 - "MachineScanRecord"
Cohesion: 0.09
Nodes (22): DateTime, List, MachineScanRecord, BiosDate, BiosRelease, BiosVendor, BiosVersion, BoardProduct (+14 more)

### Community 63 - "RestorePoint"
Cohesion: 0.17
Nodes (10): CreatedAt, RestorePointInfo, Sequence, DateTime, DllImport, RestorePoint, RestorePointInfo, RestorePointOutcome (+2 more)

### Community 64 - "Nextcalibur.Core.csproj"
Cohesion: 0.11
Nodes (14): net10.0-windows10.0.19041.0, Microsoft.NET.Test.Sdk (18.13.0), System.Diagnostics.EventLog (11.0.1), System.Management (11.0.1), Velopack (1.2.161), xunit (2.9.3), xunit.runner.visualstudio (4.0.2), Microsoft.NET.Sdk (+6 more)

### Community 65 - "CpuPowerReader"
Cohesion: 0.23
Nodes (5): DllImport, IntPtr, SafeFileHandle, CpuPowerReader, DriverInstalled

### Community 66 - "BacklightKeyWatcher"
Cohesion: 0.12
Nodes (12): EventArrivedEventArgs, ManagementEventWatcher, BacklightKeyWatcher, FanTurbo, LedBrightness, Full, Half, Off (+4 more)

### Community 67 - ".Ask"
Cohesion: 0.25
Nodes (10): HttpStatusCode, CancellationToken, Fact, HttpRequestMessage, HttpResponseMessage, InlineData, Task, Theory (+2 more)

### Community 68 - "DependencyStatus"
Cohesion: 0.14
Nodes (15): Message, RestartRequired, CancellationToken, HttpClient, IProgress, IReadOnlyList, Ok, Task (+7 more)

### Community 69 - ".Dictionary"
Cohesion: 0.15
Nodes (9): IReadOnlyDictionary, Stable, Dictionary, Fact, IEnumerable, Regex, XNamespace, WordsInCodeTests (+1 more)

### Community 70 - "DevicePowerSaving"
Cohesion: 0.21
Nodes (10): AcDc, Guid, IEnumerable, DevicePowerSaving, Off, DeviceSaving, Usb, Wifi (+2 more)

### Community 71 - ".CheckProgram"
Cohesion: 0.20
Nodes (5): Fact, IntegrityTests, Current, Exe, Manifest

### Community 72 - "analyse-autopsy.py"
Cohesion: 0.14
Nodes (17): collections, io, json, pathlib, pil, sys, describe_file(), load() (+9 more)

### Community 73 - "ModeProfileTests"
Cohesion: 0.22
Nodes (7): MemberData, Fact, InlineData, Theory, ModeProfileTests, Modes, TheoryData

### Community 74 - "MemoryTrimmer"
Cohesion: 0.14
Nodes (13): MEMORYSTATUSEX, DateTime, Dictionary, DllImport, IntPtr, MarshalAs, MEMORYSTATUSEX, MemoryTrimmer (+5 more)

### Community 75 - "DarkMenuColours"
Cohesion: 0.11
Nodes (19): ProfessionalColorTable, Color, DarkMenuColours, CheckBackground, CheckPressedBackground, CheckSelectedBackground, ImageMarginGradientBegin, ImageMarginGradientEnd (+11 more)

### Community 76 - "PowerOverlayService"
Cohesion: 0.20
Nodes (7): DllImport, Guid, IReadOnlyList, PowerModeOption, PowerOverlays, All, PowerOverlayService

### Community 77 - "NoticeHistory"
Cohesion: 0.22
Nodes (9): Notice, IReadOnlyList, List, Notice, NoticeHistory, Items, Unread, Fact (+1 more)

### Community 78 - "TemperatureFusion"
Cohesion: 0.25
Nodes (9): DateTime, TimeSpan, TemperatureFusion, Offset, RegisterSetAside, Value, DateTime, Fact (+1 more)

### Community 79 - "SmiCommand"
Cohesion: 0.20
Nodes (6): ArgumentException, SmiCommand, Fact, InlineData, Theory, SmiCommandTests

### Community 80 - "RuntimeDependencyTests"
Cohesion: 0.24
Nodes (5): Fact, InlineData, JsonElement, Theory, RuntimeDependencyTests

### Community 81 - "ColourWheel"
Cohesion: 0.14
Nodes (12): Control, Ellipse, MouseEventArgs, Canvas, DependencyProperty, Image, MouseButtonEventArgs, ColourWheel (+4 more)

### Community 82 - ".GetColour"
Cohesion: 0.24
Nodes (7): B, G, R, Fact, InlineData, Theory, LedStateTests

### Community 83 - "DevicePowerState"
Cohesion: 0.25
Nodes (6): DevPropKey, Discrete GPU sleep protection in Hybrid mode, DllImport, Guid, DevicePowerState, DevPropKey

### Community 84 - "Unelevated"
Cohesion: 0.33
Nodes (7): ProcessInformation, DllImport, IntPtr, ProcessInformation, StartupInfo, Unelevated, StartupInfo

### Community 85 - "LedController"
Cohesion: 0.26
Nodes (4): LedController, EffectiveBrightnessPercent, HardwareLevel, State

### Community 86 - "FanGauge"
Cohesion: 0.15
Nodes (13): ContentControl, Brush, DependencyProperty, DrawingContext, Pen, FanGauge, ArcBrush, BladeBrush (+5 more)

### Community 87 - ".Set"
Cohesion: 0.27
Nodes (7): PowerThrottlingState, DllImport, IntPtr, EfficiencyMode, PowerThrottlingState, Fact, EfficiencyModeTests

### Community 88 - "DonutGauge"
Cohesion: 0.15
Nodes (12): Brush, DependencyProperty, DrawingContext, Pen, Size, DonutGauge, ArcBrush, BracketBrush (+4 more)

### Community 89 - "ThemeService"
Cohesion: 0.14
Nodes (11): Theme, Theme, Dark, Light, ThemePreference, Dark, Light, System (+3 more)

### Community 90 - "Integrity.cs"
Cohesion: 0.17
Nodes (7): system_reflection, system_security_accesscontrol, system_security_cryptography, system_security_principal, InlineData, Theory, PawnIoModuleTests

### Community 91 - "BatteryModePolicy"
Cohesion: 0.35
Nodes (5): BatteryModePolicy, QuietMode, Remembered, Fact, BatteryModePolicyTests

### Community 92 - "SegmentedBar"
Cohesion: 0.14
Nodes (12): FrameworkElement, Brush, DependencyProperty, DrawingContext, Size, SegmentedBar, LitBrush, Maximum (+4 more)

### Community 93 - "SystemMode"
Cohesion: 0.20
Nodes (10): InvalidOperationException, IReadOnlyList, SystemMode, Balanced, Gaming, Office, Performance, SystemModes (+2 more)

### Community 94 - "Nextcalibur Control Center"
Cohesion: 0.14
Nodes (14): Building, Documents, Download, Hardware, Is it for your laptop?, Legal, Nextcalibur Control Center, Privacy (+6 more)

### Community 95 - ".RunAndRecord"
Cohesion: 0.22
Nodes (6): JsonSerializerOptions, MachineScan, Firmware, RecordPath, Fact, MachineScanTests

### Community 96 - ".Write"
Cohesion: 0.23
Nodes (7): AcDc, Guid, IReadOnlyList, IdleSetting, DisplayOff, Sleep, IdleTimeouts

### Community 97 - ".PowerModeControls"
Cohesion: 0.17
Nodes (5): Option, Button, IEnumerable, RadioButton, TextBlock

### Community 98 - "CpuClockReader"
Cohesion: 0.26
Nodes (4): PdhFmtCounterValue, CpuClockReader, BaseMhz, PdhFmtCounterValue

### Community 99 - "StackPanel"
Cohesion: 0.15
Nodes (13): BannerActions, CeilingRows, DefinitionRows, DialogActions, DriveTextStack, FnShortcutRows, IdleLoadRows, IdleRows (+5 more)

### Community 100 - "Grid"
Cohesion: 0.15
Nodes (12): DriveRowGrid, ModalDialogOverlay, PageDisplay, PageLighting, PagePower, PageSettings, PageSystem, ProgramRuleAddRow (+4 more)

### Community 101 - "StringsDictionaryTests"
Cohesion: 0.27
Nodes (6): Dictionary, Fact, InlineData, Theory, XNamespace, StringsDictionaryTests

### Community 102 - "ValueConverters.cs"
Cohesion: 0.29
Nodes (7): CultureInfo, IValueConverter, Regex, RpmToDoubleConverter, TemperatureToDoubleConverter, system_windows_data, Type

### Community 103 - "GPU mode ("Display Mode")"
Cohesion: 0.17
Nodes (12): 5. Other interfaces (no mailbox involved), Corrected: the software *can* switch, through its kernel driver, Found: the switch is one mailbox write, GPU mode ("Display Mode"), GPU sensors, Measured: the two buttons work by entirely different means, Out of scope: the refresh rate, Power management (+4 more)

### Community 104 - "Nextcalibur 0.5.2"
Cohesion: 0.17
Nodes (11): A log of its own, A proper installer, A restart you can cancel, CPU power, Every drive, It runs as administrator now, Nextcalibur 0.5.2, Power Mode within the System mode (+3 more)

### Community 105 - "Nextcalibur 0.5.4"
Cohesion: 0.17
Nodes (11): Nextcalibur 0.5.4, Privacy, Quieter in the background, Security, Security, the second pass, Smaller, Tested on, The language row (+3 more)

### Community 106 - "Strings"
Cohesion: 0.27
Nodes (6): ResourceDictionary, Strings, Current, UiLanguage, English, Turkish

### Community 107 - "Border"
Cohesion: 0.17
Nodes (12): Banner, Bd, DriveDivider, NoticesBadge, NoticesPanel, PreviewA, PreviewB, PreviewC (+4 more)

### Community 108 - "PackageTemperatureTests"
Cohesion: 0.41
Nodes (4): Fact, InlineData, Theory, PackageTemperatureTests

### Community 109 - "AcDc"
Cohesion: 0.29
Nodes (5): AcDc, InlineData, Theory, Fact, IdleTimeoutsTests

### Community 110 - "Hardware Protocol"
Cohesion: 0.18
Nodes (11): 1. Transport — ACPI-WMI mailbox, 2. Command structure, 3. Thermal / fan — `a1 = 0x0200`, 6. Safety rules, 7. Not supported, Call sequence, Command families (`a0`), Hardware Protocol (+3 more)

### Community 111 - "Nextcalibur 0.5.3"
Cohesion: 0.18
Nodes (10): A guided tour, A Settings page, Also, Cheaper, Everything opened for you opens as you, Installed under Program Files, Nextcalibur 0.5.3, Tested on (+2 more)

### Community 112 - ".Run"
Cohesion: 0.25
Nodes (5): ProcessorPerformance, Detail, Func, Ok, SelfTest

### Community 113 - "CoreLoad"
Cohesion: 0.18
Nodes (6): DefaultDllImportSearchPaths, DllImport, IntPtr, CoreLoad, Count, ProcessorPerformance

### Community 114 - ".ToHsv"
Cohesion: 0.22
Nodes (6): DependencyPropertyChangedEventArgs, Hue, Saturation, Color, DependencyObject, Value

### Community 115 - "NvidiaDriverState"
Cohesion: 0.29
Nodes (6): DllImport, EssentialDrivers, NvidiaDriverState, Missing, NoCard, Present

### Community 116 - ".Parse"
Cohesion: 0.29
Nodes (4): List, MemoryModule, Fact, FirmwareInventoryTests

### Community 117 - "SupportVerdict"
Cohesion: 0.22
Nodes (9): IReadOnlyList, SupportLevel, ReadOnly, Supported, Unsupported, SupportVerdict, AllowsReads, AllowsWrites (+1 more)

### Community 118 - "IntPtr"
Cohesion: 0.42
Nodes (4): DllImport, IntPtr, Program, SYSTEM_HANDLE_TABLE_ENTRY_INFO_EX

### Community 119 - "Nextcalibur on a machine that has never had the vendor software"
Cohesion: 0.22
Nodes (8): Machine-wide modifications, Nextcalibur on a machine that has never had the vendor software, The mailbox is firmware; reaching it is a matter of rights, The vendor's settings are never touched, Verified, What degrades, and how, What the application depends on, What the vendor's uninstaller does to a running Nextcalibur

### Community 120 - "README.md"
Cohesion: 0.36
Nodes (3): How it works, Questions people ask, Using it

### Community 121 - "Nextcalibur 0.5.0"
Cohesion: 0.22
Nodes (8): A machine that is not this one gets nothing to click, Graphics mode, all three, Install, uninstall, start, Keyboard backlight and Fn+Space, Living beside, and after, the vendor's software, Nextcalibur 0.5.0, System mode is now the whole mode, Under the hood

### Community 122 - "Notices"
Cohesion: 0.22
Nodes (5): DateTime, Notices, History, At, Title

### Community 123 - "LedEffect"
Cohesion: 0.22
Nodes (8): LedEffect, Blink, Breathing, ColourCycle, Heartbeat, Off, Static, Wave

### Community 124 - "PawnIoDependency"
Cohesion: 0.22
Nodes (8): Version, PawnIoDependency, ExpectedSigner, Id, Name, Purpose, SilentInstallArguments, UninstallKey

### Community 125 - "EcMailbox.cs"
Cohesion: 0.22
Nodes (8): SmiFamily, Read, Write, SmiSubsystem, DisplayMode, Led, Profile, Thermal

### Community 126 - ".IsSystemFileSignedBy"
Cohesion: 0.39
Nodes (3): Fact, SystemFileTrustTests, Cmd

### Community 127 - "Probe"
Cohesion: 0.22
Nodes (8): Version, Probe, ExpectedSigner, Id, Name, Purpose, SilentInstallArguments, UninstallKey

### Community 128 - "CeilingTests"
Cohesion: 0.31
Nodes (5): Baseline, Fact, InlineData, Theory, CeilingTests

### Community 129 - ".ArrangeOverride"
Cohesion: 0.25
Nodes (3): BitmapSource, Size, Rect

### Community 130 - "Nextcalibur 0.5.1"
Cohesion: 0.25
Nodes (7): Display Mode, Nextcalibur 0.5.1, Overheat warning, per chip, Small things, The readings, on every page, The window's own dialogues, Updates, on your terms

### Community 132 - "Toasts"
Cohesion: 0.32
Nodes (5): Action, Toasts, Balloon, windows_data_xml_dom, windows_ui_notifications

### Community 133 - "ThermalSample"
Cohesion: 0.39
Nodes (3): DateTimeOffset, ThermalReader, ThermalSample

### Community 135 - ".Recommended"
Cohesion: 0.29
Nodes (5): Min, Fact, InlineData, Theory, IdleRecommendedTests

### Community 136 - "IntegrityKind"
Cohesion: 0.25
Nodes (8): IntegrityKind, FolderWritable, ModuleUnsigned, NvmlUntrusted, PawnIoUntrusted, ProgramChanged, ProgramUnverified, RuntimeUntrusted

### Community 137 - "Test-Ui.ps1"
Cohesion: 0.39
Nodes (5): Enabled(), Find(), Invoke(), Say(), Text()

### Community 138 - "Text"
Cohesion: 0.38
Nodes (7): RpmToDoubleConverter, Text, CpuFanGauge, CpuName, GpuFanGauge, GpuName, FanGauge

### Community 139 - "4. LED — `a1 = 0x0100`"
Cohesion: 0.29
Nodes (7): 4. LED — `a1 = 0x0100`, A sweep of the registers nobody uses (read only, 11 September 2026), Brightness (`B`), Devices (`a2`), Effects (`E`), Read (`a0 = 0xFA00`), Write (`a0 = 0xFB00`)

### Community 140 - "Nextcalibur 0.5.5"
Cohesion: 0.29
Nodes (5): Deep memory & resource leak eradication, Nextcalibur 0.5.5, Startup preferences & installer accuracy, Tested on, Zero-bottleneck gaming & heavy workload architecture

### Community 141 - "Nextcalibur 0.5.9"
Cohesion: 0.29
Nodes (6): Corrections to the 0.5.5 notes, Fixed, .NET 10, Nextcalibur 0.5.9, Nothing outside the application changes it, Tested on

### Community 142 - "Nextcalibur 0.6.0"
Cohesion: 0.29
Nodes (6): Heat, Keyboard, Nextcalibur 0.6.0, Safety and records, Smaller, Tested on

### Community 143 - "Releasing, and signing"
Cohesion: 0.29
Nodes (7): How a release happens, Releasing, and signing, Repository settings that matter, Signing: what it is and what it buys, The history rewrite of 13 September 2026, The routes, Wiring it into the workflow

### Community 144 - ".ForegroundProcess"
Cohesion: 0.38
Nodes (4): DllImport, IntPtr, Name, Pid

### Community 145 - "TourPage"
Cohesion: 0.29
Nodes (7): TourPage, Any, Display, Lighting, Power, Settings, System

### Community 146 - ".Current"
Cohesion: 0.48
Nodes (3): DllImport, IntPtr, ScreenSaver

### Community 147 - "Notice"
Cohesion: 0.29
Nodes (7): DateTimeOffset, Notice, ActionText, Body, Read, Times, Title

### Community 148 - "MachineWideGate"
Cohesion: 0.29
Nodes (4): Mutex, TimeSpan, MachineWideGate, system_threading

### Community 149 - "BatteryModePolicy.cs"
Cohesion: 0.33
Nodes (4): DllImport, PowerSource, SystemPowerStatus, SystemPowerStatus

### Community 150 - ".Values_are_the_ones_measured_from_the_vendor"
Cohesion: 0.33
Nodes (4): Fact, InlineData, Theory, ThermalProfileTests

### Community 151 - "Log-Graphics.ps1"
Cohesion: 0.48
Nodes (5): Get-BootStamp(), Get-Nvidia(), Get-RegGpuMode(), Sample(), Write-Header()

### Community 152 - "Privacy"
Cohesion: 0.33
Nodes (6): Changes, Children of the application, Privacy, What it reads, What leaves the machine, What stays on the machine

### Community 153 - "Nextcalibur 0.6.2"
Cohesion: 0.33
Nodes (5): Fixed, New, Nextcalibur 0.6.2, Tested on, Updated

### Community 154 - "Nextcalibur 0.7.0"
Cohesion: 0.33
Nodes (5): Fixed, New, Nextcalibur 0.7.0, Tested on, Updated

### Community 155 - "Nextcalibur 0.7.3"
Cohesion: 0.33
Nodes (5): Fixed, New, Nextcalibur 0.7.3, Tested on, Updated

### Community 156 - "Nextcalibur 0.7.4"
Cohesion: 0.33
Nodes (5): Changed, Fixed, Nextcalibur 0.7.4, Tested on, Updated

### Community 157 - "Security"
Cohesion: 0.33
Nodes (6): Attacks that were tried, How releases are made, Reporting, Security, Supported versions, What counts

### Community 158 - "DriveRow"
Cohesion: 0.33
Nodes (5): INotifyPropertyChanged, DriveRow, Name, Percent, PercentText

### Community 159 - "ComboBox"
Cohesion: 0.33
Nodes (6): IdleScreenSaver, ProgramRuleMode, ProgramRuleName, SettingBatteryMode, SettingNvPower, ComboBox

### Community 160 - "LedZone"
Cohesion: 0.33
Nodes (6): LedZone, AllKeyboard, Everything, Left, Middle, Right

### Community 162 - "Notice"
Cohesion: 0.40
Nodes (4): Interoperability, Notice, Third-party components, What this repository does not contain

### Community 163 - "Nextcalibur 0.5.11"
Cohesion: 0.40
Nodes (4): Added, Fixed, Nextcalibur 0.5.11, Tested on

### Community 164 - "Nextcalibur 0.7.1"
Cohesion: 0.40
Nodes (4): Fixed, New, Nextcalibur 0.7.1, Tested on

### Community 165 - "Nextcalibur 0.7.2"
Cohesion: 0.40
Nodes (4): Fixed, New, Nextcalibur 0.7.2, Tested on

### Community 166 - "AppIdentity.cs"
Cohesion: 0.40
Nodes (4): system_io_directory, system_io_ioexception, system_io_path, system_runtime_interopservices_comtypes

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

### Community 181 - ".GpuAwakeFault_identifies_true_stuck_awake_conditions"
Cohesion: 0.50
Nodes (3): InlineData, Theory, GpuAwakeFaultConditionTests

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

### Community 189 - "PART_ContentHost"
Cohesion: 0.67
Nodes (3): PART_ContentHost, SettingsScroll, ScrollViewer

## Knowledge Gaps
- **632 isolated node(s):** `OverlayRepairPending`, `Accepted`, `SelectedColour`, `VisualChildrenCount`, `Diameter` (+627 more)
  These have ≤1 connection - possible missing edges or undocumented components. (Counts symbols only; 1222 node(s) total have ≤1 connection when file, concept and rationale nodes are included.)
- **34 thin communities (<3 nodes) omitted from report** — run `graphify query` to explore isolated nodes.

## Suggested Questions
_Questions this graph is uniquely positioned to answer:_

- **Why does `MainWindow` connect `MainWindow` to `AppSettings`, `.Get`, `CeilingTestWindow`, `.OnLoaded`, `.RefreshIdleLoadRows`, `ThermalSample`, `Nextcalibur.Core.Configuration`, `ProgramRule`, `RunawayWatchTests`, `.Warn`, `FnShortcut`, `Nextcalibur 0.5.5`, `UpdateService`, `.ForegroundProcess`, `TourPage`, `RadioButton`, `ResourceDictionary`, `PlanTuning`, `UserPresence`, `CoolingPolicyTests`, `.Choose`, `Localized`, `Window`, `GpuClockReader`, `.RequestRestart`, `LedZone`, `SystemInfo`, `.OnClosing`, `TrayPresence`, `SystemModeService`, `.RefreshIdleRows`, `EcMailbox`, `.Get`, `.For`, `Integrity`, `.LoadDefinitionsAsync`, `.ApplyFnShortcuts`, `.OnMinimiseToTrayClick`, `CpuPowerReader`, `BacklightKeyWatcher`, `DependencyStatus`, `DevicePowerSaving`, `PowerOverlayService`, `TemperatureFusion`, `LedController`, `ThemeService`, `BatteryModePolicy`, `SystemMode`, `.Write`, `.PowerModeControls`, `CpuClockReader`, `Grid`, `Strings`, `.Run`, `CoreLoad`, `NvidiaDriverState`, `SupportVerdict`, `LedEffect`?**
  _High betweenness centrality (0.513) - this node is a cross-community bridge._
- **Why does `Window` connect `Window` to `MainWindow`, `Text`, `RadioButton`, `TextBlock`, `ComboBox`, `Keycaps`, `DriveGauge`, `BrightnessSlider`, `CpuWarnValue`, `DialogCheck`, `EffectPanel`, `.OnMinimiseToTrayClick`, `ToggleButton`, `PART_ContentHost`, `ColGauge`, `DialogProgress`, `DriveDot`, `DriveList`, `NoticesPopup`, `TourCanvas`, `Wheel`, `StackPanel`, `Grid`, `Border`?**
  _High betweenness centrality (0.095) - this node is a cross-community bridge._
- **Why does `DependencyStatus` connect `DependencyStatus` to `MainWindow`, `Nextcalibur.Core.Security`, `.OnLoaded`, `Dependency`?**
  _High betweenness centrality (0.072) - this node is a cross-community bridge._
- **Are the 13 inferred relationships involving `AppSettings` (e.g. with `.A_polling_interval_from_the_file_is_a_sane_one()` and `.A_warning_threshold_from_the_file_is_a_sane_one()`) actually correct?**
  _`AppSettings` has 13 INFERRED edges - model-reasoned connections that need verification._
- **What connects `OverlayRepairPending`, `Accepted`, `SelectedColour` to the rest of the system?**
  _632 weakly-connected nodes found - possible documentation gaps or missing edges._
- **Should `MainWindow` be split into smaller, more focused modules?**
  _Cohesion score 0.018648018648018648 - nodes in this community are weakly interconnected._
- **Should `AppSettings` be split into smaller, more focused modules?**
  _Cohesion score 0.028305028305028304 - nodes in this community are weakly interconnected._