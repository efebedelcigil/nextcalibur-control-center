# Graph Report - nextcalibur-control-center  (2026-12-27)

## Corpus Check
- 231 files · ~273,344 words
- Verdict: corpus is large enough that graph structure adds value.
- Unclassified: 10 file(s) not represented in the graph (top: (none) 4, .wsb 2, .iss 1)

## Summary
- 3913 nodes · 8691 edges · 208 communities (178 shown, 30 thin omitted)
- Extraction: 94% EXTRACTED · 6% INFERRED · 0% AMBIGUOUS · INFERRED: 526 edges (avg confidence: 0.84)
- Token cost: 0 input · 0 output

## Graph Freshness
- Built from commit: `ba0c7150`
- Run `git rev-parse HEAD` and compare to check if the graph is stale.
- Run `graphify update .` after code changes (no API cost).

## Community Hubs (Navigation)
- MainWindow
- AppSettings
- FnShortcut
- GpuClockReader
- ProgramRule
- .Info
- Nextcalibur.Core.Configuration
- RunawayWatchTests
- GameLibrary
- ProtectedStore
- PowerOverlayService
- .Get
- Window
- xunit
- WindowsFaults
- IShellLinkW
- RadioButton
- ProcessPresence
- Nextcalibur.Core.Hardware
- .OnLoaded
- SystemMode
- PlanTuning
- CoolingPolicyTests
- .Choose
- NetworkCostTests
- .StartSlowTimer
- .Main
- .Retirements
- .For
- .RuleRow
- .Check
- Button
- UserPresence
- NoticeHistory
- SystemInfo
- Localized
- CrashGuard
- Fact
- WindowsFaultsTests
- SystemTools
- .WireSettingsPage
- Fact
- TrayPresence
- Api
- ColourWheel
- Nextcalibur.Core.Security
- .RequestRestart
- LedState
- ResourceDictionary
- EcMailbox
- Dependency
- .Write
- .LoadDefinitionsAsync
- InstallFolderGuard
- .SignatureIsValid
- Program
- AcDc
- TestPreflight
- Integrity
- ToggleButton
- .Get
- CeilingTestWindow
- Authenticode
- .PlaceTourStep
- FirmwareInventory
- DotNetRuntimeDependency
- MachineScanRecord
- Nextcalibur.Core.csproj
- BatteryModePolicy
- RestorePoint
- .Ask
- MemoryTrimmer
- DependencyStatus
- CpuPowerReader
- .Dictionary
- DevicePowerSaving
- .CheckProgram
- .Execute
- CpuLimits
- analyse-autopsy.py
- BacklightKeyWatcher
- DarkMenuColours
- UpdateService
- TemperatureFusion
- RuntimeDependencyTests
- CoreLoad
- DevicePowerState
- Unelevated
- LedController
- CpuLimitsTests
- FanGauge
- .Set
- DonutGauge
- SettingsTests.cs
- Hardware Protocol
- SegmentedBar
- Nextcalibur Control Center
- .Measure
- StackPanel
- LedEffect
- Log
- .RunAndRecord
- microsoft_win32
- Grid
- LogInjectionTests
- StringsDictionaryTests
- ValueConverters.cs
- GPU mode ("Display Mode")
- Nextcalibur 0.5.2
- Nextcalibur 0.5.4
- .Pick
- Strings
- Border
- PackageTemperatureTests
- Nextcalibur 0.5.3
- ThemeService
- SupportVerdict
- .IsPath
- CeilingTestTests
- .Sanitised
- NvidiaDriverState
- .Parse
- WordsInCodeTests
- IntPtr
- Nextcalibur on a machine that has never had the vendor software
- README.md
- Nextcalibur 0.5.0
- .RefreshIdleRows
- .RefreshIdleLoadRows
- ThermalSample
- PawnIoDependency
- .IsSystemFileSignedBy
- Probe
- Nextcalibur 0.5.1
- Toasts
- NduFix
- IntegrityKind
- Test-Ui.ps1
- Text
- Nextcalibur 0.5.5
- Nextcalibur 0.5.9
- Nextcalibur 0.6.0
- ComboBox
- TourPage
- .Current
- .Values_are_the_ones_measured_from_the_vendor
- Log-Graphics.ps1
- Privacy
- Nextcalibur 0.6.2
- Nextcalibur 0.7.0
- Nextcalibur 0.7.3
- Nextcalibur 0.7.4
- Nextcalibur 0.7.5
- Releasing, and signing
- Security
- .OnBrightnessChanged
- LedZone
- PowerSource
- Notice
- Nextcalibur 0.5.11
- Nextcalibur 0.7.1
- Nextcalibur 0.7.2
- AppIdentity.cs
- PART_Track
- SmiSubsystem
- .Read
- .FirmwareChanged
- Grant-MailboxAccess.ps1
- Trace-ModeSwitch.ps1
- Keycaps
- DriveGauge
- Strings.cs
- 2. Command structure
- Nextcalibur 0.5.10
- Nextcalibur 0.5.12
- Nextcalibur 0.5.6
- Nextcalibur 0.6.1
- Tools
- Toggle
- 0.5.7.md
- CpuWarnValue
- DialogCheck
- EffectPanel
- PART_ContentHost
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
1. `MainWindow` - 468 edges
2. `Window` - 211 edges
3. `AppSettings` - 101 edges
4. `Nextcalibur.Core.Hardware` - 80 edges
5. `SystemMode` - 71 edges
6. `Nextcalibur.Core.Configuration` - 56 edges
7. `Nextcalibur.Core.Power` - 53 edges
8. `Nextcalibur.Core.Tests` - 48 edges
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

## Communities (208 total, 30 thin omitted)

### Community 0 - "MainWindow"
Cohesion: 0.02
Nodes (88): Added, Border, DeferredOverheat, Found, GameSession, HwndSource, ObservableCollection, PluggedIn (+80 more)

### Community 1 - "AppSettings"
Cohesion: 0.03
Nodes (74): DateTime, Dictionary, FnShortcut, JsonElement, Limits, List, ProgramRule, SystemMode (+66 more)

### Community 2 - "FnShortcut"
Cohesion: 0.05
Nodes (42): INotifyPropertyChanged, Problem, DriveRow, Detail, Name, Percent, PercentText, Dictionary (+34 more)

### Community 3 - "GpuClockReader"
Cohesion: 0.07
Nodes (25): NvmlProcessInfo, NvmlUtilisation, PdhFmtCounterValue, Detail, Func, Ok, SelfTest, DateTime (+17 more)

### Community 4 - "ProgramRule"
Cohesion: 0.05
Nodes (37): HashSet, IEnumerable, IReadOnlyDictionary, TimeSpan, GameSessions, DateTime, GeneratedRegex, IEnumerable (+29 more)

### Community 5 - ".Info"
Cohesion: 0.06
Nodes (15): CancelEventArgs, Kept, Dictionary, IReadOnlyDictionary, Task, Guid, IReadOnlyList, Plan (+7 more)

### Community 6 - "Nextcalibur.Core.Configuration"
Cohesion: 0.08
Nodes (29): Nextcalibur.App, Nextcalibur.App.Controls, Nextcalibur.Core.Configuration, system_componentmodel, system_drawing, system_linq, system_runtime_compilerservices, system_windows (+21 more)

### Community 7 - "RunawayWatchTests"
Cohesion: 0.06
Nodes (37): Cpu, CpuMs, DateTime, Dictionary, Func, HashSet, IReadOnlyDictionary, IReadOnlyList (+29 more)

### Community 8 - "GameLibrary"
Cohesion: 0.07
Nodes (20): Folder, Dictionary, GeneratedRegex, HashSet, IEnumerable, IReadOnlyDictionary, IReadOnlyList, List (+12 more)

### Community 9 - "ProtectedStore"
Cohesion: 0.09
Nodes (20): Content, DirectorySecurity, Hash, Dictionary, FileSystemAccessRule, FileSystemRights, IReadOnlyList, List (+12 more)

### Community 10 - "PowerOverlayService"
Cohesion: 0.06
Nodes (30): Option, Button, IEnumerable, TextBlock, Mutex, TimeSpan, MachineWideGate, DllImport (+22 more)

### Community 11 - ".Get"
Cohesion: 0.07
Nodes (7): PowerModeChangedEventArgs, SolidColorBrush, Task, Guid, Ours, Plan, RoutedEventArgs

### Community 12 - "Window"
Cohesion: 0.07
Nodes (50): TemperatureToDoubleConverter, Detail, Foreground, IsMouseOver, ItemsSource.Count, Name, PercentText, BannerBody (+42 more)

### Community 13 - "xunit"
Cohesion: 0.09
Nodes (6): Nextcalibur.Core.Tests, Nextcalibur.Core.Power, nextcalibur_core_power_plantuning_acdc, system_text_regularexpressions, system_xml_linq, xunit

### Community 14 - "WindowsFaults"
Cohesion: 0.07
Nodes (35): EnumWindowsProc, IO_COUNTERS, Process, PROCESS_MEMORY_COUNTERS, ProcessMetrics, Share, DateTime, Dictionary (+27 more)

### Community 15 - "IShellLinkW"
Cohesion: 0.07
Nodes (14): IPropertyStore, PropertyKey, PropVariant, DllImport, Guid, IEnumerable, IntPtr, StringBuilder (+6 more)

### Community 16 - "RadioButton"
Cohesion: 0.06
Nodes (42): FxBlink, FxBreathing, FxCycle, FxHeartbeat, FxStatic, FxWave, ModeBalanced, ModeDiscrete (+34 more)

### Community 17 - "ProcessPresence"
Cohesion: 0.09
Nodes (18): DateTime, IReadOnlyList, MachineHistory, DllImport, HashSet, IntPtr, StringBuilder, ProcessPresence (+10 more)

### Community 18 - "Nextcalibur.Core.Hardware"
Cohesion: 0.09
Nodes (8): Nextcalibur.Cli, Nextcalibur.Core.Input, Nextcalibur.Core.Hardware, microsoft_win32_safehandles, system_diagnostics, system_management, system_runtime_interopservices, system_text

### Community 19 - ".OnLoaded"
Cohesion: 0.09
Nodes (9): Asynchronous dispatcher & UI thread hardening, MessageBoxButton, MessageBoxResult, Window, Dialogs, Owner, Task, EventArgs (+1 more)

### Community 20 - "SystemMode"
Cohesion: 0.11
Nodes (18): InvalidOperationException, Dictionary, DllImport, Guid, IntPtr, IReadOnlyDictionary, IReadOnlyList, Ours (+10 more)

### Community 21 - "PlanTuning"
Cohesion: 0.14
Nodes (17): Floor, Marker, Original, AcDc, DllImport, Guid, IEnumerable, IntPtr (+9 more)

### Community 22 - "CoolingPolicyTests"
Cohesion: 0.08
Nodes (26): Margin, DateTime, Dictionary, Name, Pid, GameSession, FirstSeenUtc, Looks (+18 more)

### Community 23 - ".Choose"
Cohesion: 0.10
Nodes (22): IEnumerable, IReadOnlyList, SystemMode, IdleLoadPicker, RunningItem, RunningKind, App, Background (+14 more)

### Community 24 - "NetworkCostTests"
Cohesion: 0.11
Nodes (26): Answer, Bytes, Count, HttpMessageHandler, CancellationToken, ConcurrentDictionary, HttpClient, Task (+18 more)

### Community 25 - ".StartSlowTimer"
Cohesion: 0.07
Nodes (8): GameEnd, DllImport, IntPtr, Name, Pid, IReadOnlyList, GameEnd, Func

### Community 26 - ".Main"
Cohesion: 0.10
Nodes (9): The threat model, and what the code does about it, Application, DllImport, Mutex, App, OverlayRepairPending, RegistryKey, Footprint (+1 more)

### Community 27 - ".Retirements"
Cohesion: 0.11
Nodes (9): dynamic, Encoding, StartupRegistration, IsEnabled, DllImport, Elevation, CardSwitchTasks, Fact (+1 more)

### Community 28 - ".For"
Cohesion: 0.10
Nodes (18): AcDc, Dictionary, DllImport, Guid, IntPtr, IReadOnlyDictionary, IReadOnlyList, Baseline (+10 more)

### Community 29 - ".RuleRow"
Cohesion: 0.10
Nodes (9): AssemblyInformationalVersionAttribute, Task, ComboBox, FrameworkElement, Func, Grid, HashSet, List (+1 more)

### Community 30 - ".Check"
Cohesion: 0.10
Nodes (14): CommonAce, RawSecurityDescriptor, RegistryKey, SecurityIdentifier, MailboxAccess, MailboxAvailability, AccessNotGranted, Available (+6 more)

### Community 31 - "Button"
Cohesion: 0.06
Nodes (33): IsChecked, BannerDismissButton, BannerRestartButton, CloseButton, DialogButtonPrimary, DialogButtonSecondary, FixButton, GameScanButton (+25 more)

### Community 32 - "UserPresence"
Cohesion: 0.13
Nodes (14): LastInputInfo, MonitorInfo, NotificationState, Rect, SessionSwitchEventArgs, DateTime, DllImport, IntPtr (+6 more)

### Community 33 - "NoticeHistory"
Cohesion: 0.10
Nodes (23): Notice, DateTime, Notices, History, DateTimeOffset, IReadOnlyList, List, Notice (+15 more)

### Community 34 - "SystemInfo"
Cohesion: 0.10
Nodes (16): MemoryStatusEx, DriveUse, DllImport, IReadOnlyList, MarshalAs, DriveUse, Name, MemoryStatusEx (+8 more)

### Community 35 - "Localized"
Cohesion: 0.10
Nodes (15): ItemsControl, Property, DependencyObject, DependencyProperty, Func, List, TextBlock, Value (+7 more)

### Community 36 - "CrashGuard"
Cohesion: 0.11
Nodes (19): Session, DateTimeOffset, Exception, List, TimeSpan, CrashGuard, SafeMode, UncleanPrevious (+11 more)

### Community 37 - "Fact"
Cohesion: 0.12
Nodes (9): Func, IEnumerable, IReadOnlyList, Version, RetirementEntry, Trace, Fact, FootprintTests (+1 more)

### Community 38 - "WindowsFaultsTests"
Cohesion: 0.17
Nodes (3): FaultEvaluation, Fact, WindowsFaultsTests

### Community 39 - "SystemTools"
Cohesion: 0.10
Nodes (14): FileStream, IOException, IEnumerable, ProfileFiles, SystemTools, Cmd, Explorer, Pnputil (+6 more)

### Community 40 - ".WireSettingsPage"
Cohesion: 0.08
Nodes (10): Key, Show, Slider, ToggleButton, List, NoticeGate, ShouldWait, WaitingCount (+2 more)

### Community 41 - "Fact"
Cohesion: 0.14
Nodes (9): IList, GpuLoad, GpuConfiguration, Fact, GpuModeTests, Discrete, Hybrid, GpuSwitchProtocolTests (+1 more)

### Community 42 - "TrayPresence"
Cohesion: 0.10
Nodes (12): ContextMenuStrip, EventHandler, Icon, Item, NotifyIcon, List, Ms, Window (+4 more)

### Community 43 - "Api"
Cohesion: 0.11
Nodes (23): Api, GetSettingFn, InitializeFn, ProfileOutFn, SessionFn, SessionOutFn, Set, SetSettingFn (+15 more)

### Community 44 - "ColourWheel"
Cohesion: 0.10
Nodes (19): BitmapSource, Control, DependencyPropertyChangedEventArgs, Ellipse, Hue, Saturation, Canvas, Color (+11 more)

### Community 45 - "Nextcalibur.Core.Security"
Cohesion: 0.13
Nodes (9): Nextcalibur.Core.Dependencies, Nextcalibur.Core.Security, Nextcalibur.Core.Tests.Attacks, system_collections_concurrent, system_net, system_net_http, system_security_cryptography_x509certificates, system_text_json (+1 more)

### Community 46 - ".RequestRestart"
Cohesion: 0.12
Nodes (10): Fix GPU Switch Restart Prompt & Windows Privilege Adjustment, Nextcalibur 0.5.8, Tested on, Luid, DllImport, EventArgs, IntPtr, MarshalAs (+2 more)

### Community 47 - "LedState"
Cohesion: 0.14
Nodes (17): B, G, LedBrightness, R, LedState, ActiveProfile, BrightnessPercent, Current (+9 more)

### Community 48 - "ResourceDictionary"
Cohesion: 0.10
Nodes (27): ActualWidth, Bar, Bg, Blade, Box, CardBorder, Grip, Guard (+19 more)

### Community 49 - "EcMailbox"
Cohesion: 0.15
Nodes (12): Exception, FirmwareModeReading, IDisposable, ManagementObject, ManagementScope, EcMailbox, EcMailboxUnavailableException, Held (+4 more)

### Community 50 - "Dependency"
Cohesion: 0.11
Nodes (18): CancellationToken, HttpClient, Task, Uri, Version, Dependency, ExpectedSigner, Id (+10 more)

### Community 51 - ".Write"
Cohesion: 0.11
Nodes (14): Min, AcDc, Guid, IReadOnlyList, IdleSetting, DisplayOff, Sleep, IdleTimeouts (+6 more)

### Community 52 - ".LoadDefinitionsAsync"
Cohesion: 0.13
Nodes (15): Grid, Task, GpuPowerLimits, IEnumerable, PowerDefinition, PowerDefinitions, SetBy, Intel (+7 more)

### Community 53 - "InstallFolderGuard"
Cohesion: 0.14
Nodes (10): FileSystemAccessRule, FileSystemRights, SecurityIdentifier, InstallFolderGuard, Fact, InlineData, Theory, ElevationPolicyTests (+2 more)

### Community 54 - ".SignatureIsValid"
Cohesion: 0.15
Nodes (10): X509Certificate2, Fact, InlineData, Theory, X509Certificate2, SignatureForgeryTests, SignedByMicrosoft, Fact (+2 more)

### Community 55 - "Program"
Cohesion: 0.14
Nodes (5): ConsoleColor, B, G, R, Program

### Community 56 - "AcDc"
Cohesion: 0.16
Nodes (10): MemberData, AcDc, InlineData, Theory, Fact, InlineData, Theory, ModeProfileTests (+2 more)

### Community 57 - "TestPreflight"
Cohesion: 0.16
Nodes (12): Display, Signing: what it is and what it buys, IoCounters, ProcessLook, ConcurrentDictionary, Dictionary, DllImport, IntPtr (+4 more)

### Community 58 - "Integrity"
Cohesion: 0.12
Nodes (11): Lazy, ProcessModule, Dictionary, HashSet, IReadOnlyList, Integrity, NvapiPath, NvmlPath (+3 more)

### Community 59 - "ToggleButton"
Cohesion: 0.08
Nodes (24): LedPower, OverheatWarningToggle, SelectAll, SettingAskGameMode, SettingAutoCooling, SettingAutoFanTurbo, SettingDisableNdu, SettingFixCrossDevice (+16 more)

### Community 60 - ".Get"
Cohesion: 0.16
Nodes (12): ArgumentNullException, FirmwareModeReading, GpuMode, Discrete, Hybrid, Uma, GpuModeService, SwitchOutcome (+4 more)

### Community 61 - "CeilingTestWindow"
Cohesion: 0.16
Nodes (13): CancellationTokenSource, Button, CancellationToken, CheckBox, Func, List, StackPanel, Task (+5 more)

### Community 62 - "Authenticode"
Cohesion: 0.25
Nodes (14): CatalogInfo, DefaultDllImportSearchPaths, DllImport, Guid, IntPtr, MarshalAs, SafeFileHandle, Authenticode (+6 more)

### Community 63 - ".PlaceTourStep"
Cohesion: 0.11
Nodes (10): SizeChangedEventArgs, FrameworkElement, KeyEventArgs, RoutedEventArgs, TourStep, Body, SectionName, Title (+2 more)

### Community 64 - "FirmwareInventory"
Cohesion: 0.09
Nodes (22): IReadOnlyList, FirmwareInventory, BatteryChemistry, BatteryDesignMwh, BatteryName, BiosDate, BiosRelease, BiosVendor (+14 more)

### Community 65 - "DotNetRuntimeDependency"
Cohesion: 0.16
Nodes (15): CancellationToken, HttpClient, JsonElement, Task, Uri, Version, DotNetRuntimeDependency, ExpectedSigner (+7 more)

### Community 66 - "MachineScanRecord"
Cohesion: 0.09
Nodes (22): DateTime, List, MachineScanRecord, BiosDate, BiosRelease, BiosVendor, BiosVersion, BoardProduct (+14 more)

### Community 67 - "Nextcalibur.Core.csproj"
Cohesion: 0.11
Nodes (14): net10.0-windows10.0.19041.0, Microsoft.NET.Test.Sdk (18.13.0), System.Diagnostics.EventLog (11.0.1), System.Management (11.0.1), Velopack (1.2.161), xunit (2.9.3), xunit.runner.visualstudio (4.0.2), Microsoft.NET.Sdk (+6 more)

### Community 68 - "BatteryModePolicy"
Cohesion: 0.22
Nodes (7): BatteryModePolicy, QuietMode, Remembered, Fact, BatteryModePolicyTests, Fact, SystemModesTests

### Community 69 - "RestorePoint"
Cohesion: 0.17
Nodes (10): CreatedAt, RestorePointInfo, Sequence, DateTime, DllImport, RestorePoint, RestorePointInfo, RestorePointOutcome (+2 more)

### Community 70 - ".Ask"
Cohesion: 0.25
Nodes (10): HttpStatusCode, CancellationToken, Fact, HttpRequestMessage, HttpResponseMessage, InlineData, Task, Theory (+2 more)

### Community 71 - "MemoryTrimmer"
Cohesion: 0.15
Nodes (13): MEMORYSTATUSEX, DateTime, Dictionary, DllImport, IntPtr, MarshalAs, MEMORYSTATUSEX, MemoryTrimmer (+5 more)

### Community 72 - "DependencyStatus"
Cohesion: 0.14
Nodes (15): Message, RestartRequired, CancellationToken, HttpClient, IProgress, IReadOnlyList, Ok, Task (+7 more)

### Community 73 - "CpuPowerReader"
Cohesion: 0.24
Nodes (5): DllImport, IntPtr, SafeFileHandle, CpuPowerReader, DriverInstalled

### Community 74 - ".Dictionary"
Cohesion: 0.13
Nodes (10): IReadOnlyDictionary, IReadOnlyList, JsonSerializerOptions, AuditLog, AppVersion, Stable, Fact, AuditLogTests (+2 more)

### Community 75 - "DevicePowerSaving"
Cohesion: 0.21
Nodes (10): AcDc, Guid, IEnumerable, DevicePowerSaving, Off, DeviceSaving, Usb, Wifi (+2 more)

### Community 76 - ".CheckProgram"
Cohesion: 0.20
Nodes (5): Fact, IntegrityTests, Current, Exe, Manifest

### Community 77 - ".Execute"
Cohesion: 0.19
Nodes (7): ArgumentException, Func, SmiCommand, Fact, InlineData, Theory, SmiCommandTests

### Community 78 - "CpuLimits"
Cohesion: 0.13
Nodes (13): Bit, Now, PowerInfo, PowerLimits, Ratio, SinceBoot, IReadOnlyList, IReadOnlySet (+5 more)

### Community 79 - "analyse-autopsy.py"
Cohesion: 0.14
Nodes (17): collections, io, json, pathlib, pil, sys, describe_file(), load() (+9 more)

### Community 80 - "BacklightKeyWatcher"
Cohesion: 0.12
Nodes (12): EventArrivedEventArgs, ManagementEventWatcher, BacklightKeyWatcher, FanTurbo, LedBrightness, Full, Half, Off (+4 more)

### Community 81 - "DarkMenuColours"
Cohesion: 0.11
Nodes (19): ProfessionalColorTable, Color, DarkMenuColours, CheckBackground, CheckPressedBackground, CheckSelectedBackground, ImageMarginGradientBegin, ImageMarginGradientEnd (+11 more)

### Community 82 - "UpdateService"
Cohesion: 0.13
Nodes (12): DateTime, DispatcherTimer, HashSet, Task, TimeSpan, UpdateService, Available, AvailableVersion (+4 more)

### Community 83 - "TemperatureFusion"
Cohesion: 0.25
Nodes (9): DateTime, TimeSpan, TemperatureFusion, Offset, RegisterSetAside, Value, DateTime, Fact (+1 more)

### Community 84 - "RuntimeDependencyTests"
Cohesion: 0.24
Nodes (5): Fact, InlineData, JsonElement, Theory, RuntimeDependencyTests

### Community 85 - "CoreLoad"
Cohesion: 0.15
Nodes (7): ProcessorPerformance, DefaultDllImportSearchPaths, DllImport, IntPtr, CoreLoad, Count, ProcessorPerformance

### Community 86 - "DevicePowerState"
Cohesion: 0.25
Nodes (6): DevPropKey, Discrete GPU sleep protection in Hybrid mode, DllImport, Guid, DevicePowerState, DevPropKey

### Community 87 - "Unelevated"
Cohesion: 0.33
Nodes (7): ProcessInformation, DllImport, IntPtr, ProcessInformation, StartupInfo, Unelevated, StartupInfo

### Community 88 - "LedController"
Cohesion: 0.26
Nodes (4): LedController, EffectiveBrightnessPercent, HardwareLevel, State

### Community 89 - "CpuLimitsTests"
Cohesion: 0.18
Nodes (6): ArgumentOutOfRangeException, Offset, Fact, CpuLimitsTests, ThermFlags, TjMax

### Community 90 - "FanGauge"
Cohesion: 0.15
Nodes (13): ContentControl, Brush, DependencyProperty, DrawingContext, Pen, FanGauge, ArcBrush, BladeBrush (+5 more)

### Community 91 - ".Set"
Cohesion: 0.27
Nodes (7): PowerThrottlingState, DllImport, IntPtr, EfficiencyMode, PowerThrottlingState, Fact, EfficiencyModeTests

### Community 92 - "DonutGauge"
Cohesion: 0.15
Nodes (12): Brush, DependencyProperty, DrawingContext, Pen, Size, DonutGauge, ArcBrush, BracketBrush (+4 more)

### Community 93 - "SettingsTests.cs"
Cohesion: 0.19
Nodes (7): system_reflection, system_security_accesscontrol, system_security_cryptography, system_security_principal, InlineData, Theory, PawnIoModuleTests

### Community 94 - "Hardware Protocol"
Cohesion: 0.14
Nodes (14): 1. Transport — ACPI-WMI mailbox, 3. Thermal / fan — `a1 = 0x0200`, 4. LED — `a1 = 0x0100`, 6. Safety rules, 7. Not supported, A sweep of the registers nobody uses (read only, 11 September 2026), Brightness (`B`), Devices (`a2`) (+6 more)

### Community 95 - "SegmentedBar"
Cohesion: 0.14
Nodes (12): FrameworkElement, Brush, DependencyProperty, DrawingContext, Size, SegmentedBar, LitBrush, Maximum (+4 more)

### Community 96 - "Nextcalibur Control Center"
Cohesion: 0.14
Nodes (14): Building, Documents, Download, Hardware, Is it for your laptop?, Legal, Nextcalibur Control Center, Privacy (+6 more)

### Community 97 - ".Measure"
Cohesion: 0.26
Nodes (4): IEnumerable, TimeSpan, CeilingStep, CeilingTest

### Community 98 - "StackPanel"
Cohesion: 0.14
Nodes (14): BannerActions, CeilingRows, DefinitionRows, DialogActions, DriveTextStack, FnShortcutRows, HeatExceptionRows, IdleLoadRows (+6 more)

### Community 99 - "LedEffect"
Cohesion: 0.14
Nodes (13): Dictionary, LedProfile, BrightnessPercent, Colours, Effect, LedEffect, Blink, Breathing (+5 more)

### Community 100 - "Log"
Cohesion: 0.26
Nodes (3): Exception, Log, Folder

### Community 101 - ".RunAndRecord"
Cohesion: 0.22
Nodes (6): JsonSerializerOptions, MachineScan, Firmware, RecordPath, Fact, MachineScanTests

### Community 102 - "microsoft_win32"
Cohesion: 0.15
Nodes (6): microsoft_win32, Theme, Dark, Light, system_io, system_security

### Community 103 - "Grid"
Cohesion: 0.15
Nodes (12): DriveRowGrid, ModalDialogOverlay, PageDisplay, PageLighting, PagePower, PageSettings, PageSystem, ProgramRuleAddRow (+4 more)

### Community 104 - "LogInjectionTests"
Cohesion: 0.28
Nodes (5): Fact, InlineData, Regex, Theory, LogInjectionTests

### Community 105 - "StringsDictionaryTests"
Cohesion: 0.27
Nodes (6): Dictionary, Fact, InlineData, Theory, XNamespace, StringsDictionaryTests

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

### Community 110 - ".Pick"
Cohesion: 0.17
Nodes (7): MouseEventArgs, MouseButtonEventArgs, Size, Arrow, Point, Tick, Path

### Community 111 - "Strings"
Cohesion: 0.27
Nodes (6): ResourceDictionary, Strings, Current, UiLanguage, English, Turkish

### Community 112 - "Border"
Cohesion: 0.17
Nodes (12): Banner, Bd, DriveDivider, NoticesBadge, NoticesPanel, PreviewA, PreviewB, PreviewC (+4 more)

### Community 113 - "PackageTemperatureTests"
Cohesion: 0.41
Nodes (4): Fact, InlineData, Theory, PackageTemperatureTests

### Community 114 - "Nextcalibur 0.5.3"
Cohesion: 0.18
Nodes (10): A guided tour, A Settings page, Also, Cheaper, Everything opened for you opens as you, Installed under Program Files, Nextcalibur 0.5.3, Tested on (+2 more)

### Community 115 - "ThemeService"
Cohesion: 0.18
Nodes (8): Theme, ThemePreference, Dark, Light, System, ThemeService, Preference, Resolved

### Community 116 - "SupportVerdict"
Cohesion: 0.20
Nodes (10): IReadOnlyList, HardwareSupport, SupportLevel, ReadOnly, Supported, Unsupported, SupportVerdict, AllowsReads (+2 more)

### Community 117 - ".IsPath"
Cohesion: 0.27
Nodes (5): WindowsOwnProgram, Fact, InlineData, Theory, WindowsOwnProgramTests

### Community 118 - "CeilingTestTests"
Cohesion: 0.25
Nodes (5): IReadOnlyList, Fact, InlineData, Theory, CeilingTestTests

### Community 119 - ".Sanitised"
Cohesion: 0.33
Nodes (4): Fact, InlineData, Theory, HostileSettingsTests

### Community 120 - "NvidiaDriverState"
Cohesion: 0.29
Nodes (6): DllImport, EssentialDrivers, NvidiaDriverState, Missing, NoCard, Present

### Community 121 - ".Parse"
Cohesion: 0.29
Nodes (4): List, MemoryModule, Fact, FirmwareInventoryTests

### Community 122 - "WordsInCodeTests"
Cohesion: 0.31
Nodes (5): Fact, IEnumerable, Regex, XNamespace, WordsInCodeTests

### Community 123 - "IntPtr"
Cohesion: 0.42
Nodes (4): DllImport, IntPtr, Program, SYSTEM_HANDLE_TABLE_ENTRY_INFO_EX

### Community 124 - "Nextcalibur on a machine that has never had the vendor software"
Cohesion: 0.22
Nodes (8): Machine-wide modifications, Nextcalibur on a machine that has never had the vendor software, The mailbox is firmware; reaching it is a matter of rights, The vendor's settings are never touched, Verified, What degrades, and how, What the application depends on, What the vendor's uninstaller does to a running Nextcalibur

### Community 125 - "README.md"
Cohesion: 0.36
Nodes (3): How it works, Questions people ask, Using it

### Community 126 - "Nextcalibur 0.5.0"
Cohesion: 0.22
Nodes (8): A machine that is not this one gets nothing to click, Graphics mode, all three, Install, uninstall, start, Keyboard backlight and Fn+Space, Living beside, and after, the vendor's software, Nextcalibur 0.5.0, System mode is now the whole mode, Under the hood

### Community 127 - ".RefreshIdleRows"
Cohesion: 0.36
Nodes (4): ComboBox, Func, Grid, Guid

### Community 129 - "ThermalSample"
Cohesion: 0.33
Nodes (3): DateTimeOffset, ThermalReader, ThermalSample

### Community 130 - "PawnIoDependency"
Cohesion: 0.22
Nodes (8): Version, PawnIoDependency, ExpectedSigner, Id, Name, Purpose, SilentInstallArguments, UninstallKey

### Community 131 - ".IsSystemFileSignedBy"
Cohesion: 0.39
Nodes (3): Fact, SystemFileTrustTests, Cmd

### Community 132 - "Probe"
Cohesion: 0.22
Nodes (8): Version, Probe, ExpectedSigner, Id, Name, Purpose, SilentInstallArguments, UninstallKey

### Community 133 - "Nextcalibur 0.5.1"
Cohesion: 0.25
Nodes (7): Display Mode, Nextcalibur 0.5.1, Overheat warning, per chip, Small things, The readings, on every page, The window's own dialogues, Updates, on your terms

### Community 134 - "Toasts"
Cohesion: 0.32
Nodes (5): Action, Toasts, Balloon, windows_data_xml_dom, windows_ui_notifications

### Community 136 - "IntegrityKind"
Cohesion: 0.25
Nodes (8): IntegrityKind, FolderWritable, ModuleUnsigned, NvmlUntrusted, PawnIoUntrusted, ProgramChanged, ProgramUnverified, RuntimeUntrusted

### Community 137 - "Test-Ui.ps1"
Cohesion: 0.39
Nodes (5): Enabled(), Find(), Invoke(), Say(), Text()

### Community 138 - "Text"
Cohesion: 0.38
Nodes (7): RpmToDoubleConverter, Text, CpuFanGauge, CpuName, GpuFanGauge, GpuName, FanGauge

### Community 139 - "Nextcalibur 0.5.5"
Cohesion: 0.29
Nodes (5): Deep memory & resource leak eradication, Nextcalibur 0.5.5, Startup preferences & installer accuracy, Tested on, Zero-bottleneck gaming & heavy workload architecture

### Community 140 - "Nextcalibur 0.5.9"
Cohesion: 0.29
Nodes (6): Corrections to the 0.5.5 notes, Fixed, .NET 10, Nextcalibur 0.5.9, Nothing outside the application changes it, Tested on

### Community 141 - "Nextcalibur 0.6.0"
Cohesion: 0.29
Nodes (6): Heat, Keyboard, Nextcalibur 0.6.0, Safety and records, Smaller, Tested on

### Community 142 - "ComboBox"
Cohesion: 0.29
Nodes (7): HeatExceptionName, IdleScreenSaver, ProgramRuleMode, ProgramRuleName, SettingBatteryMode, SettingNvPower, ComboBox

### Community 143 - "TourPage"
Cohesion: 0.29
Nodes (7): TourPage, Any, Display, Lighting, Power, Settings, System

### Community 144 - ".Current"
Cohesion: 0.48
Nodes (3): DllImport, IntPtr, ScreenSaver

### Community 145 - ".Values_are_the_ones_measured_from_the_vendor"
Cohesion: 0.33
Nodes (4): Fact, InlineData, Theory, ThermalProfileTests

### Community 146 - "Log-Graphics.ps1"
Cohesion: 0.48
Nodes (5): Get-BootStamp(), Get-Nvidia(), Get-RegGpuMode(), Sample(), Write-Header()

### Community 147 - "Privacy"
Cohesion: 0.33
Nodes (6): Changes, Children of the application, Privacy, What it reads, What leaves the machine, What stays on the machine

### Community 148 - "Nextcalibur 0.6.2"
Cohesion: 0.33
Nodes (5): Fixed, New, Nextcalibur 0.6.2, Tested on, Updated

### Community 149 - "Nextcalibur 0.7.0"
Cohesion: 0.33
Nodes (5): Fixed, New, Nextcalibur 0.7.0, Tested on, Updated

### Community 150 - "Nextcalibur 0.7.3"
Cohesion: 0.33
Nodes (5): Fixed, New, Nextcalibur 0.7.3, Tested on, Updated

### Community 151 - "Nextcalibur 0.7.4"
Cohesion: 0.33
Nodes (5): Changed, Fixed, Nextcalibur 0.7.4, Tested on, Updated

### Community 152 - "Nextcalibur 0.7.5"
Cohesion: 0.33
Nodes (5): Changed, Fixed, New, Nextcalibur 0.7.5, Tested on

### Community 153 - "Releasing, and signing"
Cohesion: 0.33
Nodes (6): How a release happens, Releasing, and signing, Repository settings that matter, The history rewrite of 13 September 2026, The routes, Wiring it into the workflow

### Community 154 - "Security"
Cohesion: 0.33
Nodes (6): Attacks that were tried, How releases are made, Reporting, Security, Supported versions, What counts

### Community 155 - ".OnBrightnessChanged"
Cohesion: 0.33
Nodes (5): RoutedPropertyChangedEventArgs, BrightnessSlider, CpuWarnSlider, GpuWarnSlider, Slider

### Community 156 - "LedZone"
Cohesion: 0.33
Nodes (6): LedZone, AllKeyboard, Everything, Left, Middle, Right

### Community 157 - "PowerSource"
Cohesion: 0.40
Nodes (4): DllImport, PowerSource, SystemPowerStatus, SystemPowerStatus

### Community 158 - "Notice"
Cohesion: 0.40
Nodes (4): Interoperability, Notice, Third-party components, What this repository does not contain

### Community 159 - "Nextcalibur 0.5.11"
Cohesion: 0.40
Nodes (4): Added, Fixed, Nextcalibur 0.5.11, Tested on

### Community 160 - "Nextcalibur 0.7.1"
Cohesion: 0.40
Nodes (4): Fixed, New, Nextcalibur 0.7.1, Tested on

### Community 161 - "Nextcalibur 0.7.2"
Cohesion: 0.40
Nodes (4): Fixed, New, Nextcalibur 0.7.2, Tested on

### Community 162 - "AppIdentity.cs"
Cohesion: 0.40
Nodes (4): system_io_directory, system_io_ioexception, system_io_path, system_runtime_interopservices_comtypes

### Community 163 - "PART_Track"
Cohesion: 0.40
Nodes (5): PART_Track, RootGrid, Sword, Grid, Track

### Community 164 - "SmiSubsystem"
Cohesion: 0.40
Nodes (5): SmiSubsystem, DisplayMode, Led, Profile, Thermal

### Community 167 - "Grant-MailboxAccess.ps1"
Cohesion: 0.60
Nodes (3): Get-CurrentDescriptor(), Show-State(), Test-CanReadSecurityKey()

### Community 169 - "Trace-ModeSwitch.ps1"
Cohesion: 0.70
Nodes (4): Get-Drivers(), Get-RegistryValues(), Get-State(), Get-VendorFiles()

### Community 170 - "Keycaps"
Cohesion: 0.50
Nodes (4): Background, Keycaps, TourShade, Path

### Community 171 - "DriveGauge"
Cohesion: 0.50
Nodes (4): Percent, DriveGauge, RamGauge, DonutGauge

### Community 173 - "2. Command structure"
Cohesion: 0.50
Nodes (4): 2. Command structure, Call sequence, Command families (`a0`), Subsystems (`a1`)

### Community 174 - "Nextcalibur 0.5.10"
Cohesion: 0.50
Nodes (3): Fixed, Nextcalibur 0.5.10, Tested on

### Community 175 - "Nextcalibur 0.5.12"
Cohesion: 0.50
Nodes (3): Changed, Nextcalibur 0.5.12, Tested on

### Community 176 - "Nextcalibur 0.5.6"
Cohesion: 0.50
Nodes (3): Nextcalibur 0.5.6, Tested on, Windows Installed Apps & Control Panel registration

### Community 177 - "Nextcalibur 0.6.1"
Cohesion: 0.50
Nodes (3): Fixed, Nextcalibur 0.6.1, Tested on

### Community 178 - "Tools"
Cohesion: 0.50
Nodes (3): Captures (`trace/`), Still worth running, Tools

### Community 180 - "Toggle"
Cohesion: 0.67
Nodes (3): IsDropDownOpen, Toggle, ToggleButton

### Community 182 - "CpuWarnValue"
Cohesion: 0.67
Nodes (3): CpuWarnValue, GpuWarnValue, TextBox

### Community 183 - "DialogCheck"
Cohesion: 0.67
Nodes (3): DialogCheck, FnSelectAll, CheckBox

### Community 184 - "EffectPanel"
Cohesion: 0.67
Nodes (3): EffectPanel, ProfileRow, UniformGrid

### Community 185 - "PART_ContentHost"
Cohesion: 0.67
Nodes (3): PART_ContentHost, SettingsScroll, ScrollViewer

## Knowledge Gaps
- **639 isolated node(s):** `OverlayRepairPending`, `Accepted`, `SelectedColour`, `VisualChildrenCount`, `Diameter` (+634 more)
  These have ≤1 connection - possible missing edges or undocumented components. (Counts symbols only; 1233 node(s) total have ≤1 connection when file, concept and rationale nodes are included.)
- **30 thin communities (<3 nodes) omitted from report** — run `graphify query` to explore isolated nodes.

## Suggested Questions
_Questions this graph is uniquely positioned to answer:_

- **Why does `MainWindow` connect `MainWindow` to `.RefreshIdleLoadRows`, `AppSettings`, `FnShortcut`, `GpuClockReader`, `ThermalSample`, `.Info`, `Nextcalibur.Core.Configuration`, `RunawayWatchTests`, `ProgramRule`, `PowerOverlayService`, `Nextcalibur 0.5.5`, `.Get`, `Window`, `WindowsFaults`, `TourPage`, `RadioButton`, `.OnLoaded`, `SystemMode`, `PlanTuning`, `CoolingPolicyTests`, `.Choose`, `.StartSlowTimer`, `.OnBrightnessChanged`, `.For`, `.RuleRow`, `LedZone`, `Button`, `UserPresence`, `SystemInfo`, `Localized`, `.WireSettingsPage`, `Fact`, `TrayPresence`, `.RequestRestart`, `EcMailbox`, `.Write`, `.LoadDefinitionsAsync`, `Integrity`, `.Get`, `CeilingTestWindow`, `.PlaceTourStep`, `BatteryModePolicy`, `DependencyStatus`, `CpuPowerReader`, `DevicePowerSaving`, `BacklightKeyWatcher`, `UpdateService`, `TemperatureFusion`, `CoreLoad`, `LedController`, `LedEffect`, `Grid`, `.Pick`, `Strings`, `ThemeService`, `SupportVerdict`, `NvidiaDriverState`, `.RefreshIdleRows`?**
  _High betweenness centrality (0.507) - this node is a cross-community bridge._
- **Why does `Window` connect `Window` to `MainWindow`, `Text`, `ComboBox`, `RadioButton`, `.OnBrightnessChanged`, `Button`, `Keycaps`, `DriveGauge`, `CpuWarnValue`, `DialogCheck`, `EffectPanel`, `PART_ContentHost`, `ToggleButton`, `ColGauge`, `DialogProgress`, `DriveDot`, `DriveList`, `NoticesPopup`, `TourCanvas`, `Wheel`, `StackPanel`, `Grid`, `Border`?**
  _High betweenness centrality (0.081) - this node is a cross-community bridge._
- **Why does `DependencyStatus` connect `DependencyStatus` to `MainWindow`, `Dependency`, `.OnLoaded`, `Nextcalibur.Core.Security`?**
  _High betweenness centrality (0.063) - this node is a cross-community bridge._
- **Are the 14 inferred relationships involving `AppSettings` (e.g. with `.A_polling_interval_from_the_file_is_a_sane_one()` and `.A_warning_threshold_from_the_file_is_a_sane_one()`) actually correct?**
  _`AppSettings` has 14 INFERRED edges - model-reasoned connections that need verification._
- **What connects `OverlayRepairPending`, `Accepted`, `SelectedColour` to the rest of the system?**
  _639 weakly-connected nodes found - possible documentation gaps or missing edges._
- **Should `MainWindow` be split into smaller, more focused modules?**
  _Cohesion score 0.020199753114128607 - nodes in this community are weakly interconnected._
- **Should `AppSettings` be split into smaller, more focused modules?**
  _Cohesion score 0.027965043695380776 - nodes in this community are weakly interconnected._