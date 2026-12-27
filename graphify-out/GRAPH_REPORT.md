# Graph Report - nextcalibur-control-center  (2026-12-27)

## Corpus Check
- 234 files · ~274,807 words
- Verdict: corpus is large enough that graph structure adds value.
- Unclassified: 10 file(s) not represented in the graph (top: (none) 4, .wsb 2, .iss 1)

## Summary
- 3946 nodes · 8745 edges · 209 communities (178 shown, 31 thin omitted)
- Extraction: 94% EXTRACTED · 6% INFERRED · 0% AMBIGUOUS · INFERRED: 528 edges (avg confidence: 0.84)
- Token cost: 0 input · 0 output

## Graph Freshness
- Built from commit: `63057f90`
- Run `git rev-parse HEAD` and compare to check if the graph is stale.
- Run `graphify update .` after code changes (no API cost).

## Community Hubs (Navigation)
- MainWindow
- AppSettings
- FnShortcut
- .OnLoaded
- GpuClockReader
- SystemModeService
- Nextcalibur.Core.Configuration
- .RuleRow
- ProgramRule
- RunawayWatchTests
- GameLibrary
- .Info
- ProtectedStore
- .Get
- SystemMode
- xunit
- Fact
- Window
- UpdateService
- WindowsFaults
- IShellLinkW
- RadioButton
- ProcessPresence
- ResourceDictionary
- Nextcalibur.Core.Hardware
- .Main
- PlanTuning
- CoolingPolicyTests
- .Choose
- NetworkCostTests
- UserPresence
- Button
- .RequestRestart
- NoticeHistory
- WindowsFaultsTests
- SystemInfo
- CrashGuard
- Elevation
- .Check
- Integrity
- Nextcalibur.Core.Security
- Api
- EcMailbox
- .WireSettingsPage
- LedState
- Dependency
- Fact
- .LoadDefinitionsAsync
- TrayPresence
- .SignatureIsValid
- .Get
- Authenticode
- Program
- TestPreflight
- ToggleButton
- FirmwareInventory
- CeilingTestWindow
- DotNetRuntimeDependency
- MachineScanRecord
- Nextcalibur.Core.csproj
- .CheckProgram
- BatteryModePolicy
- RestorePoint
- .Ask
- ModeProfileTests
- DependencyStatus
- .ShowResult
- CpuPowerReader
- .Dictionary
- DevicePowerSaving
- .For
- CpuLimits
- analyse-autopsy.py
- BacklightKeyWatcher
- DarkMenuColours
- .MayStartWithoutPrompt
- TemperatureFusion
- MemoryTrimmer
- RuntimeDependencyTests
- SmiCommand
- ColourWheel
- .GetColour
- Unelevated
- .PlanFor
- LedController
- CpuLimitsTests
- FanGauge
- DevicePowerState
- .Set
- DonutGauge
- SettingsTests.cs
- SegmentedBar
- microsoft_win32
- Nextcalibur Control Center
- StackPanel
- Log
- .RunAndRecord
- .Write
- AcDc
- Grid
- .AnotherIsAsking
- LogInjectionTests
- StringsDictionaryTests
- ValueConverters.cs
- GPU mode ("Display Mode")
- Nextcalibur 0.5.2
- Strings
- Border
- InstallFolderGuard
- PackageTemperatureTests
- Hardware Protocol
- Nextcalibur 0.5.3
- ThemeService
- .IsPath
- AuditLog
- .ToHsv
- NvidiaDriverState
- .Parse
- SupportVerdict
- IntPtr
- Nextcalibur on a machine that has never had the vendor software
- README.md
- Nextcalibur 0.5.0
- StartingNotice
- LedEffect
- ThermalSample
- PawnIoDependency
- .IsSystemFileSignedBy
- Probe
- CeilingTests
- .ArrangeOverride
- Nextcalibur 0.5.1
- Nextcalibur 0.5.5
- Toasts
- Test-Ui.ps1
- Text
- Strings.cs
- 4. LED — `a1 = 0x0100`
- Nextcalibur 0.5.9
- Nextcalibur 0.6.0
- Releasing, and signing
- .ForegroundProcess
- ComboBox
- TourPage
- .Current
- CoreLoad
- MachineWideGate
- .Values_are_the_ones_measured_from_the_vendor
- Log-Graphics.ps1
- Privacy
- Nextcalibur 0.6.2
- Nextcalibur 0.7.0
- Nextcalibur 0.7.3
- Nextcalibur 0.7.4
- Nextcalibur 0.7.5
- Nextcalibur 0.7.6
- .OnBrightnessChanged
- LedZone
- PowerSource
- Notice
- Nextcalibur 0.5.11
- Nextcalibur 0.7.1
- Nextcalibur 0.7.2
- AppIdentity.cs
- TourStep
- .Read
- .FirmwareChanged
- Grant-MailboxAccess.ps1
- Trace-ModeSwitch.ps1
- Keycaps
- DriveGauge
- Nextcalibur 0.5.10
- Nextcalibur 0.5.12
- Nextcalibur 0.5.6
- Nextcalibur 0.6.1
- .Quietly
- Tools
- 0.5.7.md
- Nextcalibur 0.5.8
- CpuWarnValue
- DialogCheck
- EffectPanel
- PART_ContentHost
- SmiFamily
- .Work_that_must_not_be_interrupted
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
1. `MainWindow` - 469 edges
2. `Window` - 211 edges
3. `AppSettings` - 101 edges
4. `Nextcalibur.Core.Hardware` - 80 edges
5. `SystemMode` - 71 edges
6. `Nextcalibur.Core.Configuration` - 57 edges
7. `Nextcalibur.Core.Power` - 53 edges
8. `Nextcalibur.Core.Tests` - 49 edges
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

## Communities (209 total, 31 thin omitted)

### Community 0 - "MainWindow"
Cohesion: 0.02
Nodes (93): Added, Border, DeferredOverheat, Found, GameSession, HwndSource, ObservableCollection, PluggedIn (+85 more)

### Community 1 - "AppSettings"
Cohesion: 0.03
Nodes (74): DateTime, Dictionary, FnShortcut, JsonElement, Limits, List, ProgramRule, SystemMode (+66 more)

### Community 2 - "FnShortcut"
Cohesion: 0.05
Nodes (43): INotifyPropertyChanged, Problem, DriveRow, Detail, Name, Percent, PercentText, Dictionary (+35 more)

### Community 3 - ".OnLoaded"
Cohesion: 0.05
Nodes (14): Asynchronous dispatcher & UI thread hardening, MessageBoxButton, MessageBoxResult, Window, Dialogs, Owner, Dictionary, IReadOnlyDictionary (+6 more)

### Community 4 - "GpuClockReader"
Cohesion: 0.06
Nodes (29): NvmlProcessInfo, NvmlUtilisation, PdhFmtCounterValue, ProcessorPerformance, Detail, Func, Ok, SelfTest (+21 more)

### Community 5 - "SystemModeService"
Cohesion: 0.06
Nodes (31): InvalidOperationException, DllImport, Guid, IReadOnlyList, OverlayDiagnosis, GuardMissing, NeedsRepair, OverlayIsStuck (+23 more)

### Community 6 - "Nextcalibur.Core.Configuration"
Cohesion: 0.08
Nodes (31): Nextcalibur.App, Nextcalibur.App.Controls, Nextcalibur.Core.Configuration, system_componentmodel, system_drawing, system_drawing_color, system_drawing_rectangle, system_linq (+23 more)

### Community 7 - ".RuleRow"
Cohesion: 0.06
Nodes (23): AssemblyInformationalVersionAttribute, ItemsControl, Property, DependencyObject, DependencyProperty, Func, List, TextBlock (+15 more)

### Community 8 - "ProgramRule"
Cohesion: 0.05
Nodes (36): HashSet, IEnumerable, TimeSpan, GameSessions, DateTime, GeneratedRegex, IEnumerable, IReadOnlyDictionary (+28 more)

### Community 9 - "RunawayWatchTests"
Cohesion: 0.06
Nodes (38): Cpu, CpuMs, DateTime, Dictionary, Func, HashSet, IReadOnlyDictionary, IReadOnlyList (+30 more)

### Community 10 - "GameLibrary"
Cohesion: 0.07
Nodes (20): Folder, Dictionary, GeneratedRegex, HashSet, IEnumerable, IReadOnlyDictionary, IReadOnlyList, List (+12 more)

### Community 11 - ".Info"
Cohesion: 0.07
Nodes (14): CancelEventArgs, Kept, ComboBox, Func, Grid, Guid, Func, Guid (+6 more)

### Community 12 - "ProtectedStore"
Cohesion: 0.09
Nodes (20): Content, DirectorySecurity, Hash, Dictionary, FileSystemAccessRule, FileSystemRights, IReadOnlyList, List (+12 more)

### Community 13 - ".Get"
Cohesion: 0.07
Nodes (6): GameEnd, SolidColorBrush, Task, Func, MessageBoxButton, MessageBoxResult

### Community 14 - "SystemMode"
Cohesion: 0.06
Nodes (22): Option, PowerModeChangedEventArgs, IReadOnlyList, GameEnd, Button, Guid, IEnumerable, Ours (+14 more)

### Community 15 - "xunit"
Cohesion: 0.09
Nodes (6): Nextcalibur.Core.Tests, Nextcalibur.Core.Power, nextcalibur_core_power_plantuning_acdc, system_text_regularexpressions, system_xml_linq, xunit

### Community 16 - "Fact"
Cohesion: 0.07
Nodes (22): Nextcalibur 0.5.4, Privacy, Quieter in the background, Security, Security, the second pass, Smaller, Tested on, The language row (+14 more)

### Community 17 - "Window"
Cohesion: 0.07
Nodes (50): TemperatureToDoubleConverter, Detail, Foreground, IsMouseOver, ItemsSource.Count, Name, PercentText, BannerBody (+42 more)

### Community 18 - "UpdateService"
Cohesion: 0.06
Nodes (26): FileStream, IOException, DateTime, DispatcherTimer, HashSet, Task, TimeSpan, UpdateService (+18 more)

### Community 19 - "WindowsFaults"
Cohesion: 0.07
Nodes (35): EnumWindowsProc, IO_COUNTERS, Process, PROCESS_MEMORY_COUNTERS, ProcessMetrics, Share, DateTime, Dictionary (+27 more)

### Community 20 - "IShellLinkW"
Cohesion: 0.07
Nodes (14): IPropertyStore, PropertyKey, PropVariant, DllImport, Guid, IEnumerable, IntPtr, StringBuilder (+6 more)

### Community 21 - "RadioButton"
Cohesion: 0.06
Nodes (42): FxBlink, FxBreathing, FxCycle, FxHeartbeat, FxStatic, FxWave, ModeBalanced, ModeDiscrete (+34 more)

### Community 22 - "ProcessPresence"
Cohesion: 0.09
Nodes (18): DateTime, IReadOnlyList, MachineHistory, DllImport, HashSet, IntPtr, StringBuilder, ProcessPresence (+10 more)

### Community 23 - "ResourceDictionary"
Cohesion: 0.07
Nodes (40): ActualWidth, IsDropDownOpen, Size, Arrow, Bar, Bg, Blade, Box (+32 more)

### Community 24 - "Nextcalibur.Core.Hardware"
Cohesion: 0.09
Nodes (8): Nextcalibur.Cli, Nextcalibur.Core.Input, Nextcalibur.Core.Hardware, microsoft_win32_safehandles, system_diagnostics, system_management, system_runtime_interopservices, system_text

### Community 25 - ".Main"
Cohesion: 0.08
Nodes (15): Attacks that were tried, How releases are made, Reporting, Security, Supported versions, The threat model, and what the code does about it, What counts, Application (+7 more)

### Community 26 - "PlanTuning"
Cohesion: 0.14
Nodes (17): Floor, Marker, Original, AcDc, DllImport, Guid, IEnumerable, IntPtr (+9 more)

### Community 27 - "CoolingPolicyTests"
Cohesion: 0.08
Nodes (26): Margin, DateTime, Dictionary, Name, Pid, GameSession, FirstSeenUtc, Looks (+18 more)

### Community 28 - ".Choose"
Cohesion: 0.10
Nodes (22): IEnumerable, IReadOnlyList, SystemMode, IdleLoadPicker, RunningItem, RunningKind, App, Background (+14 more)

### Community 29 - "NetworkCostTests"
Cohesion: 0.11
Nodes (26): Answer, Bytes, Count, HttpMessageHandler, CancellationToken, ConcurrentDictionary, HttpClient, Task (+18 more)

### Community 30 - "UserPresence"
Cohesion: 0.12
Nodes (14): LastInputInfo, MonitorInfo, NotificationState, Rect, SessionSwitchEventArgs, DateTime, DllImport, IntPtr (+6 more)

### Community 31 - "Button"
Cohesion: 0.06
Nodes (33): IsChecked, BannerDismissButton, BannerRestartButton, CloseButton, DialogButtonPrimary, DialogButtonSecondary, FixButton, GameScanButton (+25 more)

### Community 32 - ".RequestRestart"
Cohesion: 0.10
Nodes (9): Fix GPU Switch Restart Prompt & Windows Privilege Adjustment, Luid, DllImport, EventArgs, IntPtr, MarshalAs, TextBlock, TokenPrivileges (+1 more)

### Community 33 - "NoticeHistory"
Cohesion: 0.10
Nodes (23): Notice, DateTime, Notices, History, DateTimeOffset, IReadOnlyList, List, Notice (+15 more)

### Community 34 - "WindowsFaultsTests"
Cohesion: 0.16
Nodes (3): FaultEvaluation, Fact, WindowsFaultsTests

### Community 35 - "SystemInfo"
Cohesion: 0.10
Nodes (16): MemoryStatusEx, DriveUse, DllImport, IReadOnlyList, MarshalAs, DriveUse, Name, MemoryStatusEx (+8 more)

### Community 36 - "CrashGuard"
Cohesion: 0.11
Nodes (19): Session, DateTimeOffset, Exception, List, TimeSpan, CrashGuard, SafeMode, UncleanPrevious (+11 more)

### Community 37 - "Elevation"
Cohesion: 0.10
Nodes (9): dynamic, Encoding, StartupRegistration, IsEnabled, DllImport, Elevation, CardSwitchTasks, Fact (+1 more)

### Community 38 - ".Check"
Cohesion: 0.11
Nodes (13): CommonAce, RawSecurityDescriptor, RegistryKey, SecurityIdentifier, MailboxAccess, MailboxAvailability, AccessNotGranted, Available (+5 more)

### Community 39 - "Integrity"
Cohesion: 0.08
Nodes (19): Lazy, ProcessModule, Dictionary, HashSet, IReadOnlyList, Integrity, NvapiPath, NvmlPath (+11 more)

### Community 40 - "Nextcalibur.Core.Security"
Cohesion: 0.11
Nodes (9): Nextcalibur.Core.Dependencies, Nextcalibur.Core.Security, Nextcalibur.Core.Tests.Attacks, system_collections_concurrent, system_net, system_net_http, system_security_cryptography_x509certificates, system_text_json (+1 more)

### Community 41 - "Api"
Cohesion: 0.11
Nodes (23): Api, GetSettingFn, InitializeFn, ProfileOutFn, SessionFn, SessionOutFn, Set, SetSettingFn (+15 more)

### Community 42 - "EcMailbox"
Cohesion: 0.13
Nodes (15): Exception, FirmwareModeReading, IDisposable, ManagementObject, ManagementScope, Func, EcMailbox, EcMailboxUnavailableException (+7 more)

### Community 43 - ".WireSettingsPage"
Cohesion: 0.09
Nodes (10): Key, Show, Slider, ToggleButton, List, NoticeGate, ShouldWait, WaitingCount (+2 more)

### Community 44 - "LedState"
Cohesion: 0.11
Nodes (19): Dictionary, LedBrightness, LedProfile, BrightnessPercent, Colours, Effect, LedState, ActiveProfile (+11 more)

### Community 45 - "Dependency"
Cohesion: 0.11
Nodes (18): CancellationToken, HttpClient, Task, Uri, Version, Dependency, ExpectedSigner, Id (+10 more)

### Community 46 - "Fact"
Cohesion: 0.16
Nodes (8): IList, HardwareSupport, Fact, GpuModeTests, Discrete, Hybrid, GpuSwitchProtocolTests, HardwareSupportTests

### Community 47 - ".LoadDefinitionsAsync"
Cohesion: 0.13
Nodes (15): Grid, Task, GpuPowerLimits, IEnumerable, PowerDefinition, PowerDefinitions, SetBy, Intel (+7 more)

### Community 48 - "TrayPresence"
Cohesion: 0.11
Nodes (11): ContextMenuStrip, Icon, Item, NotifyIcon, List, Ms, Window, TrayPresence (+3 more)

### Community 49 - ".SignatureIsValid"
Cohesion: 0.15
Nodes (10): X509Certificate2, Fact, InlineData, Theory, X509Certificate2, SignatureForgeryTests, SignedByMicrosoft, Fact (+2 more)

### Community 50 - ".Get"
Cohesion: 0.16
Nodes (11): ArgumentNullException, GpuLoad, FirmwareModeReading, GpuConfiguration, GpuMode, Discrete, Hybrid, Uma (+3 more)

### Community 51 - "Authenticode"
Cohesion: 0.25
Nodes (14): CatalogInfo, DefaultDllImportSearchPaths, DllImport, Guid, IntPtr, MarshalAs, SafeFileHandle, Authenticode (+6 more)

### Community 52 - "Program"
Cohesion: 0.15
Nodes (5): ConsoleColor, B, G, R, Program

### Community 53 - "TestPreflight"
Cohesion: 0.17
Nodes (11): Display, IoCounters, ProcessLook, ConcurrentDictionary, Dictionary, DllImport, IntPtr, TimeSpan (+3 more)

### Community 54 - "ToggleButton"
Cohesion: 0.09
Nodes (23): OverheatWarningToggle, SelectAll, SettingAskGameMode, SettingAutoCooling, SettingAutoFanTurbo, SettingDisableNdu, SettingFixCrossDevice, SettingFixTextInputHost (+15 more)

### Community 55 - "FirmwareInventory"
Cohesion: 0.09
Nodes (22): IReadOnlyList, FirmwareInventory, BatteryChemistry, BatteryDesignMwh, BatteryName, BiosDate, BiosRelease, BiosVendor (+14 more)

### Community 56 - "CeilingTestWindow"
Cohesion: 0.16
Nodes (13): CancellationTokenSource, Button, CancellationToken, CheckBox, Func, List, StackPanel, Task (+5 more)

### Community 57 - "DotNetRuntimeDependency"
Cohesion: 0.16
Nodes (15): CancellationToken, HttpClient, JsonElement, Task, Uri, Version, DotNetRuntimeDependency, ExpectedSigner (+7 more)

### Community 58 - "MachineScanRecord"
Cohesion: 0.09
Nodes (22): DateTime, List, MachineScanRecord, BiosDate, BiosRelease, BiosVendor, BiosVersion, BoardProduct (+14 more)

### Community 59 - "Nextcalibur.Core.csproj"
Cohesion: 0.11
Nodes (14): net10.0-windows10.0.19041.0, Microsoft.NET.Test.Sdk (18.13.0), System.Diagnostics.EventLog (11.0.1), System.Management (11.0.1), Velopack (1.2.161), xunit (2.9.3), xunit.runner.visualstudio (4.0.2), Microsoft.NET.Sdk (+6 more)

### Community 60 - ".CheckProgram"
Cohesion: 0.20
Nodes (5): Fact, IntegrityTests, Current, Exe, Manifest

### Community 61 - "BatteryModePolicy"
Cohesion: 0.22
Nodes (7): BatteryModePolicy, QuietMode, Remembered, Fact, BatteryModePolicyTests, Fact, SystemModesTests

### Community 62 - "RestorePoint"
Cohesion: 0.17
Nodes (10): CreatedAt, RestorePointInfo, Sequence, DateTime, DllImport, RestorePoint, RestorePointInfo, RestorePointOutcome (+2 more)

### Community 63 - ".Ask"
Cohesion: 0.25
Nodes (10): HttpStatusCode, CancellationToken, Fact, HttpRequestMessage, HttpResponseMessage, InlineData, Task, Theory (+2 more)

### Community 64 - "ModeProfileTests"
Cohesion: 0.20
Nodes (8): MemberData, Baseline, Fact, InlineData, Theory, ModeProfileTests, Modes, TheoryData

### Community 65 - "DependencyStatus"
Cohesion: 0.14
Nodes (15): Message, RestartRequired, CancellationToken, HttpClient, IProgress, IReadOnlyList, Ok, Task (+7 more)

### Community 66 - ".ShowResult"
Cohesion: 0.20
Nodes (7): IEnumerable, IReadOnlyList, TimeSpan, CeilingStep, CeilingTest, Fact, CeilingTestTests

### Community 67 - "CpuPowerReader"
Cohesion: 0.24
Nodes (5): DllImport, IntPtr, SafeFileHandle, CpuPowerReader, DriverInstalled

### Community 68 - ".Dictionary"
Cohesion: 0.15
Nodes (9): IReadOnlyDictionary, Stable, Dictionary, Fact, IEnumerable, Regex, XNamespace, WordsInCodeTests (+1 more)

### Community 69 - "DevicePowerSaving"
Cohesion: 0.21
Nodes (10): AcDc, Guid, IEnumerable, DevicePowerSaving, Off, DeviceSaving, Usb, Wifi (+2 more)

### Community 70 - ".For"
Cohesion: 0.18
Nodes (12): AcDc, Dictionary, DllImport, Guid, IntPtr, IReadOnlyDictionary, IReadOnlyList, Baseline (+4 more)

### Community 71 - "CpuLimits"
Cohesion: 0.13
Nodes (13): Bit, Now, PowerInfo, PowerLimits, Ratio, SinceBoot, IReadOnlyList, IReadOnlySet (+5 more)

### Community 72 - "analyse-autopsy.py"
Cohesion: 0.14
Nodes (17): collections, io, json, pathlib, pil, sys, describe_file(), load() (+9 more)

### Community 73 - "BacklightKeyWatcher"
Cohesion: 0.12
Nodes (12): EventArrivedEventArgs, ManagementEventWatcher, BacklightKeyWatcher, FanTurbo, LedBrightness, Full, Half, Off (+4 more)

### Community 74 - "DarkMenuColours"
Cohesion: 0.11
Nodes (19): ProfessionalColorTable, Color, DarkMenuColours, CheckBackground, CheckPressedBackground, CheckSelectedBackground, ImageMarginGradientBegin, ImageMarginGradientEnd (+11 more)

### Community 75 - ".MayStartWithoutPrompt"
Cohesion: 0.20
Nodes (6): Fact, InlineData, Theory, ElevationPolicyTests, Profile, ProgramFiles

### Community 76 - "TemperatureFusion"
Cohesion: 0.25
Nodes (9): DateTime, TimeSpan, TemperatureFusion, Offset, RegisterSetAside, Value, DateTime, Fact (+1 more)

### Community 77 - "MemoryTrimmer"
Cohesion: 0.14
Nodes (13): MEMORYSTATUSEX, DateTime, Dictionary, DllImport, IntPtr, MarshalAs, MEMORYSTATUSEX, MemoryTrimmer (+5 more)

### Community 78 - "RuntimeDependencyTests"
Cohesion: 0.24
Nodes (5): Fact, InlineData, JsonElement, Theory, RuntimeDependencyTests

### Community 79 - "SmiCommand"
Cohesion: 0.21
Nodes (6): ArgumentException, SmiCommand, Fact, InlineData, Theory, SmiCommandTests

### Community 80 - "ColourWheel"
Cohesion: 0.14
Nodes (12): Control, Ellipse, MouseEventArgs, Canvas, DependencyProperty, Image, MouseButtonEventArgs, ColourWheel (+4 more)

### Community 81 - ".GetColour"
Cohesion: 0.24
Nodes (7): B, G, R, Fact, InlineData, Theory, LedStateTests

### Community 82 - "Unelevated"
Cohesion: 0.33
Nodes (7): ProcessInformation, DllImport, IntPtr, ProcessInformation, StartupInfo, Unelevated, StartupInfo

### Community 84 - "LedController"
Cohesion: 0.26
Nodes (4): LedController, EffectiveBrightnessPercent, HardwareLevel, State

### Community 85 - "CpuLimitsTests"
Cohesion: 0.18
Nodes (6): ArgumentOutOfRangeException, Offset, Fact, CpuLimitsTests, ThermFlags, TjMax

### Community 86 - "FanGauge"
Cohesion: 0.15
Nodes (13): ContentControl, Brush, DependencyProperty, DrawingContext, Pen, FanGauge, ArcBrush, BladeBrush (+5 more)

### Community 87 - "DevicePowerState"
Cohesion: 0.28
Nodes (5): DevPropKey, DllImport, Guid, DevicePowerState, DevPropKey

### Community 88 - ".Set"
Cohesion: 0.27
Nodes (7): PowerThrottlingState, DllImport, IntPtr, EfficiencyMode, PowerThrottlingState, Fact, EfficiencyModeTests

### Community 89 - "DonutGauge"
Cohesion: 0.15
Nodes (12): Brush, DependencyProperty, DrawingContext, Pen, Size, DonutGauge, ArcBrush, BracketBrush (+4 more)

### Community 90 - "SettingsTests.cs"
Cohesion: 0.19
Nodes (7): system_reflection, system_security_accesscontrol, system_security_cryptography, system_security_principal, InlineData, Theory, PawnIoModuleTests

### Community 91 - "SegmentedBar"
Cohesion: 0.14
Nodes (12): FrameworkElement, Brush, DependencyProperty, DrawingContext, Size, SegmentedBar, LitBrush, Maximum (+4 more)

### Community 92 - "microsoft_win32"
Cohesion: 0.14
Nodes (6): microsoft_win32, Theme, Dark, Light, system_io, system_security

### Community 93 - "Nextcalibur Control Center"
Cohesion: 0.14
Nodes (14): Building, Documents, Download, Hardware, Is it for your laptop?, Legal, Nextcalibur Control Center, Privacy (+6 more)

### Community 94 - "StackPanel"
Cohesion: 0.14
Nodes (14): BannerActions, CeilingRows, DefinitionRows, DialogActions, DriveTextStack, FnShortcutRows, HeatExceptionRows, IdleLoadRows (+6 more)

### Community 95 - "Log"
Cohesion: 0.26
Nodes (3): Exception, Log, Folder

### Community 96 - ".RunAndRecord"
Cohesion: 0.22
Nodes (6): JsonSerializerOptions, MachineScan, Firmware, RecordPath, Fact, MachineScanTests

### Community 97 - ".Write"
Cohesion: 0.23
Nodes (7): AcDc, Guid, IReadOnlyList, IdleSetting, DisplayOff, Sleep, IdleTimeouts

### Community 98 - "AcDc"
Cohesion: 0.26
Nodes (5): AcDc, InlineData, Theory, Fact, IdleTimeoutsTests

### Community 99 - "Grid"
Cohesion: 0.15
Nodes (12): DriveRowGrid, ModalDialogOverlay, PageDisplay, PageLighting, PagePower, PageSettings, PageSystem, ProgramRuleAddRow (+4 more)

### Community 100 - ".AnotherIsAsking"
Cohesion: 0.23
Nodes (8): Mutex, TimeSpan, Fact, InlineData, ManualResetEventSlim, Theory, OpeningTurnTests, Thread

### Community 101 - "LogInjectionTests"
Cohesion: 0.28
Nodes (5): Fact, InlineData, Regex, Theory, LogInjectionTests

### Community 102 - "StringsDictionaryTests"
Cohesion: 0.27
Nodes (6): Dictionary, Fact, InlineData, Theory, XNamespace, StringsDictionaryTests

### Community 103 - "ValueConverters.cs"
Cohesion: 0.29
Nodes (7): CultureInfo, IValueConverter, Regex, RpmToDoubleConverter, TemperatureToDoubleConverter, system_windows_data, Type

### Community 104 - "GPU mode ("Display Mode")"
Cohesion: 0.17
Nodes (12): 5. Other interfaces (no mailbox involved), Corrected: the software *can* switch, through its kernel driver, Found: the switch is one mailbox write, GPU mode ("Display Mode"), GPU sensors, Measured: the two buttons work by entirely different means, Out of scope: the refresh rate, Power management (+4 more)

### Community 105 - "Nextcalibur 0.5.2"
Cohesion: 0.17
Nodes (11): A log of its own, A proper installer, A restart you can cancel, CPU power, Every drive, It runs as administrator now, Nextcalibur 0.5.2, Power Mode within the System mode (+3 more)

### Community 106 - "Strings"
Cohesion: 0.27
Nodes (6): ResourceDictionary, Strings, Current, UiLanguage, English, Turkish

### Community 107 - "Border"
Cohesion: 0.17
Nodes (12): Banner, Bd, DriveDivider, NoticesBadge, NoticesPanel, PreviewA, PreviewB, PreviewC (+4 more)

### Community 108 - "InstallFolderGuard"
Cohesion: 0.35
Nodes (4): FileSystemAccessRule, FileSystemRights, SecurityIdentifier, InstallFolderGuard

### Community 109 - "PackageTemperatureTests"
Cohesion: 0.41
Nodes (4): Fact, InlineData, Theory, PackageTemperatureTests

### Community 110 - "Hardware Protocol"
Cohesion: 0.18
Nodes (11): 1. Transport — ACPI-WMI mailbox, 2. Command structure, 3. Thermal / fan — `a1 = 0x0200`, 6. Safety rules, 7. Not supported, Call sequence, Command families (`a0`), Hardware Protocol (+3 more)

### Community 111 - "Nextcalibur 0.5.3"
Cohesion: 0.18
Nodes (10): A guided tour, A Settings page, Also, Cheaper, Everything opened for you opens as you, Installed under Program Files, Nextcalibur 0.5.3, Tested on (+2 more)

### Community 112 - "ThemeService"
Cohesion: 0.18
Nodes (8): Theme, ThemePreference, Dark, Light, System, ThemeService, Preference, Resolved

### Community 113 - ".IsPath"
Cohesion: 0.27
Nodes (5): WindowsOwnProgram, Fact, InlineData, Theory, WindowsOwnProgramTests

### Community 114 - "AuditLog"
Cohesion: 0.22
Nodes (6): IReadOnlyList, JsonSerializerOptions, AuditLog, AppVersion, Fact, AuditLogTests

### Community 115 - ".ToHsv"
Cohesion: 0.22
Nodes (6): DependencyPropertyChangedEventArgs, Hue, Saturation, Color, DependencyObject, Value

### Community 116 - "NvidiaDriverState"
Cohesion: 0.29
Nodes (6): DllImport, EssentialDrivers, NvidiaDriverState, Missing, NoCard, Present

### Community 117 - ".Parse"
Cohesion: 0.29
Nodes (4): List, MemoryModule, Fact, FirmwareInventoryTests

### Community 118 - "SupportVerdict"
Cohesion: 0.22
Nodes (9): IReadOnlyList, SupportLevel, ReadOnly, Supported, Unsupported, SupportVerdict, AllowsReads, AllowsWrites (+1 more)

### Community 119 - "IntPtr"
Cohesion: 0.42
Nodes (4): DllImport, IntPtr, Program, SYSTEM_HANDLE_TABLE_ENTRY_INFO_EX

### Community 120 - "Nextcalibur on a machine that has never had the vendor software"
Cohesion: 0.22
Nodes (8): Machine-wide modifications, Nextcalibur on a machine that has never had the vendor software, The mailbox is firmware; reaching it is a matter of rights, The vendor's settings are never touched, Verified, What degrades, and how, What the application depends on, What the vendor's uninstaller does to a running Nextcalibur

### Community 121 - "README.md"
Cohesion: 0.36
Nodes (3): How it works, Questions people ask, Using it

### Community 122 - "Nextcalibur 0.5.0"
Cohesion: 0.22
Nodes (8): A machine that is not this one gets nothing to click, Graphics mode, all three, Install, uninstall, start, Keyboard backlight and Fn+Space, Living beside, and after, the vendor's software, Nextcalibur 0.5.0, System mode is now the whole mode, Under the hood

### Community 123 - "StartingNotice"
Cohesion: 0.31
Nodes (6): Form, ManualResetEventSlim, TimeSpan, QuietForm, ShowWithoutActivation, StartingNotice

### Community 124 - "LedEffect"
Cohesion: 0.22
Nodes (8): LedEffect, Blink, Breathing, ColourCycle, Heartbeat, Off, Static, Wave

### Community 125 - "ThermalSample"
Cohesion: 0.33
Nodes (3): DateTimeOffset, ThermalReader, ThermalSample

### Community 126 - "PawnIoDependency"
Cohesion: 0.22
Nodes (8): Version, PawnIoDependency, ExpectedSigner, Id, Name, Purpose, SilentInstallArguments, UninstallKey

### Community 127 - ".IsSystemFileSignedBy"
Cohesion: 0.39
Nodes (3): Fact, SystemFileTrustTests, Cmd

### Community 128 - "Probe"
Cohesion: 0.22
Nodes (8): Version, Probe, ExpectedSigner, Id, Name, Purpose, SilentInstallArguments, UninstallKey

### Community 129 - "CeilingTests"
Cohesion: 0.31
Nodes (5): Baseline, Fact, InlineData, Theory, CeilingTests

### Community 130 - ".ArrangeOverride"
Cohesion: 0.25
Nodes (3): BitmapSource, Size, Rect

### Community 131 - "Nextcalibur 0.5.1"
Cohesion: 0.25
Nodes (7): Display Mode, Nextcalibur 0.5.1, Overheat warning, per chip, Small things, The readings, on every page, The window's own dialogues, Updates, on your terms

### Community 132 - "Nextcalibur 0.5.5"
Cohesion: 0.25
Nodes (6): Deep memory & resource leak eradication, Discrete GPU sleep protection in Hybrid mode, Nextcalibur 0.5.5, Startup preferences & installer accuracy, Tested on, Zero-bottleneck gaming & heavy workload architecture

### Community 133 - "Toasts"
Cohesion: 0.32
Nodes (5): Action, Toasts, Balloon, windows_data_xml_dom, windows_ui_notifications

### Community 134 - "Test-Ui.ps1"
Cohesion: 0.39
Nodes (5): Enabled(), Find(), Invoke(), Say(), Text()

### Community 135 - "Text"
Cohesion: 0.38
Nodes (7): RpmToDoubleConverter, Text, CpuFanGauge, CpuName, GpuFanGauge, GpuName, FanGauge

### Community 136 - "Strings.cs"
Cohesion: 0.33
Nodes (5): Nextcalibur.Core, Func, Words, Resolver, system_globalization

### Community 137 - "4. LED — `a1 = 0x0100`"
Cohesion: 0.29
Nodes (7): 4. LED — `a1 = 0x0100`, A sweep of the registers nobody uses (read only, 11 September 2026), Brightness (`B`), Devices (`a2`), Effects (`E`), Read (`a0 = 0xFA00`), Write (`a0 = 0xFB00`)

### Community 138 - "Nextcalibur 0.5.9"
Cohesion: 0.29
Nodes (6): Corrections to the 0.5.5 notes, Fixed, .NET 10, Nextcalibur 0.5.9, Nothing outside the application changes it, Tested on

### Community 139 - "Nextcalibur 0.6.0"
Cohesion: 0.29
Nodes (6): Heat, Keyboard, Nextcalibur 0.6.0, Safety and records, Smaller, Tested on

### Community 140 - "Releasing, and signing"
Cohesion: 0.29
Nodes (7): How a release happens, Releasing, and signing, Repository settings that matter, Signing: what it is and what it buys, The history rewrite of 13 September 2026, The routes, Wiring it into the workflow

### Community 141 - ".ForegroundProcess"
Cohesion: 0.38
Nodes (4): DllImport, IntPtr, Name, Pid

### Community 142 - "ComboBox"
Cohesion: 0.29
Nodes (7): HeatExceptionName, IdleScreenSaver, ProgramRuleMode, ProgramRuleName, SettingBatteryMode, SettingNvPower, ComboBox

### Community 143 - "TourPage"
Cohesion: 0.29
Nodes (7): TourPage, Any, Display, Lighting, Power, Settings, System

### Community 144 - ".Current"
Cohesion: 0.48
Nodes (3): DllImport, IntPtr, ScreenSaver

### Community 145 - "CoreLoad"
Cohesion: 0.29
Nodes (3): CoreLoad, Count, ProcessorPerformance

### Community 146 - "MachineWideGate"
Cohesion: 0.29
Nodes (4): Mutex, TimeSpan, MachineWideGate, system_threading

### Community 147 - ".Values_are_the_ones_measured_from_the_vendor"
Cohesion: 0.33
Nodes (4): Fact, InlineData, Theory, ThermalProfileTests

### Community 148 - "Log-Graphics.ps1"
Cohesion: 0.48
Nodes (5): Get-BootStamp(), Get-Nvidia(), Get-RegGpuMode(), Sample(), Write-Header()

### Community 149 - "Privacy"
Cohesion: 0.33
Nodes (6): Changes, Children of the application, Privacy, What it reads, What leaves the machine, What stays on the machine

### Community 150 - "Nextcalibur 0.6.2"
Cohesion: 0.33
Nodes (5): Fixed, New, Nextcalibur 0.6.2, Tested on, Updated

### Community 151 - "Nextcalibur 0.7.0"
Cohesion: 0.33
Nodes (5): Fixed, New, Nextcalibur 0.7.0, Tested on, Updated

### Community 152 - "Nextcalibur 0.7.3"
Cohesion: 0.33
Nodes (5): Fixed, New, Nextcalibur 0.7.3, Tested on, Updated

### Community 153 - "Nextcalibur 0.7.4"
Cohesion: 0.33
Nodes (5): Changed, Fixed, Nextcalibur 0.7.4, Tested on, Updated

### Community 154 - "Nextcalibur 0.7.5"
Cohesion: 0.33
Nodes (5): Changed, Fixed, New, Nextcalibur 0.7.5, Tested on

### Community 155 - "Nextcalibur 0.7.6"
Cohesion: 0.33
Nodes (5): Changed, Fixed, New, Nextcalibur 0.7.6, Tested on

### Community 156 - ".OnBrightnessChanged"
Cohesion: 0.33
Nodes (5): RoutedPropertyChangedEventArgs, BrightnessSlider, CpuWarnSlider, GpuWarnSlider, Slider

### Community 157 - "LedZone"
Cohesion: 0.33
Nodes (6): LedZone, AllKeyboard, Everything, Left, Middle, Right

### Community 158 - "PowerSource"
Cohesion: 0.40
Nodes (4): DllImport, PowerSource, SystemPowerStatus, SystemPowerStatus

### Community 159 - "Notice"
Cohesion: 0.40
Nodes (4): Interoperability, Notice, Third-party components, What this repository does not contain

### Community 160 - "Nextcalibur 0.5.11"
Cohesion: 0.40
Nodes (4): Added, Fixed, Nextcalibur 0.5.11, Tested on

### Community 161 - "Nextcalibur 0.7.1"
Cohesion: 0.40
Nodes (4): Fixed, New, Nextcalibur 0.7.1, Tested on

### Community 162 - "Nextcalibur 0.7.2"
Cohesion: 0.40
Nodes (4): Fixed, New, Nextcalibur 0.7.2, Tested on

### Community 163 - "AppIdentity.cs"
Cohesion: 0.40
Nodes (4): system_io_directory, system_io_ioexception, system_io_path, system_runtime_interopservices_comtypes

### Community 164 - "TourStep"
Cohesion: 0.40
Nodes (5): TourStep, Body, SectionName, Title, TourPage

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

### Community 172 - "Nextcalibur 0.5.10"
Cohesion: 0.50
Nodes (3): Fixed, Nextcalibur 0.5.10, Tested on

### Community 173 - "Nextcalibur 0.5.12"
Cohesion: 0.50
Nodes (3): Changed, Nextcalibur 0.5.12, Tested on

### Community 174 - "Nextcalibur 0.5.6"
Cohesion: 0.50
Nodes (3): Nextcalibur 0.5.6, Tested on, Windows Installed Apps & Control Panel registration

### Community 175 - "Nextcalibur 0.6.1"
Cohesion: 0.50
Nodes (3): Fixed, Nextcalibur 0.6.1, Tested on

### Community 177 - "Tools"
Cohesion: 0.50
Nodes (3): Captures (`trace/`), Still worth running, Tools

### Community 181 - "CpuWarnValue"
Cohesion: 0.67
Nodes (3): CpuWarnValue, GpuWarnValue, TextBox

### Community 182 - "DialogCheck"
Cohesion: 0.67
Nodes (3): DialogCheck, FnSelectAll, CheckBox

### Community 183 - "EffectPanel"
Cohesion: 0.67
Nodes (3): EffectPanel, ProfileRow, UniformGrid

### Community 184 - "PART_ContentHost"
Cohesion: 0.67
Nodes (3): PART_ContentHost, SettingsScroll, ScrollViewer

### Community 185 - "SmiFamily"
Cohesion: 0.67
Nodes (3): SmiFamily, Read, Write

## Knowledge Gaps
- **644 isolated node(s):** `OverlayRepairPending`, `Accepted`, `SelectedColour`, `VisualChildrenCount`, `Diameter` (+639 more)
  These have ≤1 connection - possible missing edges or undocumented components. (Counts symbols only; 1246 node(s) total have ≤1 connection when file, concept and rationale nodes are included.)
- **31 thin communities (<3 nodes) omitted from report** — run `graphify query` to explore isolated nodes.

## Suggested Questions
_Questions this graph is uniquely positioned to answer:_

- **Why does `MainWindow` connect `MainWindow` to `AppSettings`, `FnShortcut`, `.OnLoaded`, `Nextcalibur 0.5.5`, `GpuClockReader`, `Nextcalibur.Core.Configuration`, `.RuleRow`, `SystemModeService`, `RunawayWatchTests`, `ProgramRule`, `.Info`, `.Get`, `SystemMode`, `.ForegroundProcess`, `TourPage`, `CoreLoad`, `UpdateService`, `WindowsFaults`, `Window`, `RadioButton`, `ResourceDictionary`, `PlanTuning`, `CoolingPolicyTests`, `.OnBrightnessChanged`, `LedZone`, `UserPresence`, `Button`, `.RequestRestart`, `.Choose`, `SystemInfo`, `TourStep`, `Integrity`, `EcMailbox`, `.WireSettingsPage`, `.LoadDefinitionsAsync`, `TrayPresence`, `.Get`, `CeilingTestWindow`, `BatteryModePolicy`, `DependencyStatus`, `CpuPowerReader`, `DevicePowerSaving`, `BacklightKeyWatcher`, `TemperatureFusion`, `.PlanFor`, `LedController`, `.Write`, `AcDc`, `Grid`, `Strings`, `ThemeService`, `NvidiaDriverState`, `SupportVerdict`, `LedEffect`, `ThermalSample`?**
  _High betweenness centrality (0.491) - this node is a cross-community bridge._
- **Why does `Window` connect `Window` to `MainWindow`, `Text`, `ComboBox`, `RadioButton`, `.OnBrightnessChanged`, `Button`, `Keycaps`, `DriveGauge`, `CpuWarnValue`, `DialogCheck`, `EffectPanel`, `ToggleButton`, `PART_ContentHost`, `ColGauge`, `DialogProgress`, `DriveDot`, `DriveList`, `NoticesPopup`, `TourCanvas`, `Wheel`, `StackPanel`, `Grid`, `Border`?**
  _High betweenness centrality (0.081) - this node is a cross-community bridge._
- **Why does `DependencyStatus` connect `DependencyStatus` to `MainWindow`, `Nextcalibur.Core.Security`, `.OnLoaded`, `Dependency`?**
  _High betweenness centrality (0.054) - this node is a cross-community bridge._
- **Are the 14 inferred relationships involving `AppSettings` (e.g. with `.A_polling_interval_from_the_file_is_a_sane_one()` and `.A_warning_threshold_from_the_file_is_a_sane_one()`) actually correct?**
  _`AppSettings` has 14 INFERRED edges - model-reasoned connections that need verification._
- **What connects `OverlayRepairPending`, `Accepted`, `SelectedColour` to the rest of the system?**
  _644 weakly-connected nodes found - possible documentation gaps or missing edges._
- **Should `MainWindow` be split into smaller, more focused modules?**
  _Cohesion score 0.01888143176733781 - nodes in this community are weakly interconnected._
- **Should `AppSettings` be split into smaller, more focused modules?**
  _Cohesion score 0.027682452528025623 - nodes in this community are weakly interconnected._