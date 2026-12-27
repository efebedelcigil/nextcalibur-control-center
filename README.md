# Nextcalibur Control Center

An independent, open-source replacement for the Casper Excalibur Control
Center on Tongfang-built laptops: temperatures, fans, keyboard lighting,
power modes and the graphics mode, from the machine's own firmware
interface. Windows 11, English and Turkish.

> **Not affiliated with, endorsed by, or connected to Casper Bilgisayar
> Sistemleri A.Ş., Tongfang or Uniwill.** "Casper" and "Excalibur" are
> trademarks of their owners and are used here only to say which hardware
> this is for. The project ships no vendor code, driver, binary, font or
> artwork.

## Is it for your laptop?

Tested on one machine: a **Casper Excalibur G870** (Tongfang JS970 board)
on Windows 11. Other Excalibur models may share the same firmware
interface, but nobody has tried them. The application checks the machine
at setup and at every start; on anything that does not answer like the
G870, everything Casper-specific stays off and Windows keeps its own
settings - it does nothing it is not sure of.

It is worth a look if:

| You see | What Nextcalibur does about it |
|---|---|
| The processor hot or at full clock with little running; fans loud at idle | repairs a Windows power-mode setting the vendor's software leaves (it holds the CPU at full speed at idle); sets the vendor Gaming plan's 99% minimum processor state to 5%; caps both core types in Office (the vendor's Office plan capped only the efficient cores) |
| Switching modes seems to change nothing | each mode sets the Windows power plan, the Windows power mode and the firmware's thermal profile together |
| The vendor's Control Center does not open, shows wrong fan speeds or graphics mode, or stays in one mode | an independent replacement reading the same firmware interface; the graphics mode is read from the firmware |
| The keyboard lighting gone after a restart until the vendor's app is opened | started with Windows, it sets the lighting back as it was left - colours, effect, brightness, the Fn+Space step - and again after sleep (the restart part is new since 0.6.2) |
| A game running on the Intel graphics instead of the NVIDIA card | shows the graphics mode the firmware is in and switches it (Hybrid / Discrete / UMA), with a restart you can cancel |
| You want to know what is heating the machine | overheat warnings name the programs on the chip; programs keeping a core busy for nothing are named |
| A game or a long job in the wrong mode | Scan for games (Steam, Epic, GOG, Ubisoft, EA, Riot, Xbox, Microsoft Store, and the games Windows itself has seen played) switches to Gaming while a game runs; any other program can be added by hand; after a game played in a quiet mode, a question whether it should switch next time |

What it does **not** do: fan curves or fan control (the fan turbo, Fn+1, is
the controller's own and only the built-in keyboard switches it), raising
power limits or overclocking, Linux. It has not been tried with anti-cheat
software such as Riot Vanguard.

### Türkçe

Casper Excalibur Control Center'ın yerine kullanılabilen, bağımsız ve açık
kaynaklı bir program: sistem modları (Office / Gaming / Performance),
klavye ışığı, sıcaklık ve fan hızları, ekran kartı modu (Hybrid / Discrete
/ UMA). Casper ile bir bağı yoktur. Yalnızca **Casper Excalibur G870**'te
(Windows 11) denendi; başka modellerde makineyi tanımazsa Casper'a özgü
hiçbir şeye dokunmaz.

İşe yarayabileceği durumlar: boştayken işlemcinin ısınması ya da tam
frekansta kalması (Casper yazılımının bıraktığı bir Windows güç ayarını ve
Gaming planının %99 taban ayarını düzeltir, Office'te iki çekirdek türünü de
sınırlar); modlar arasında geçince bir şey değişmemesi; Control Center'ın
açılmaması, fan hızını ya da ekran kartı modunu yanlış göstermesi; makineyi
neyin ısıttığını görmek; yeniden başlatınca klavye ışığının gitmesi (Windows
ile açılınca ışığı bırakıldığı gibi geri getirir); oyunun NVIDIA yerine
Intel grafikte çalışması (ekran kartı modunu gösterir ve değiştirir). Fan eğrisi ve fan kontrolü yoktur (Fn+1 fan
turbosunu yalnızca dahili klavye açar), güç limitini yükseltmez, Linux'ta
çalışmaz. İndirmek için aşağıdaki *Download* bölümündeki `-1-Installer.exe`
dosyası.

## Download

**[Latest release](https://github.com/efebedelcigil/nextcalibur-control-center/releases/latest)**

| File | What it is |
|---|---|
| `Nextcalibur-<version>-1-Installer.exe` | The installer: a wizard, English or Turkish, that installs under Program Files and does the rest. **This is the one to download.** |
| `Nextcalibur-<version>-2-Portable.zip` | Runs without installing, from any folder - asks for administrator rights at every start (see *Why it runs as administrator*), and needs the [.NET 10 desktop runtime](https://dotnet.microsoft.com/download/dotnet/10.0) already installed, which the wizard would have put there for you. |
| the rest | Read by the application's own updater; not for you. |

About 12 MB. It needs the .NET 10 desktop runtime, and installs it from
Microsoft if the machine has none - after that Windows patches it like
anything else, and Nextcalibur offers the newer one when there is one, the
same way it offers its own updates. (Until 0.5.4 the runtime was carried
inside the package, which meant a .NET security fix could only reach you as
a new Nextcalibur.) The installer is not code-signed - the free route for
open-source projects was declined for now, the project not being known well
enough yet - so SmartScreen warns: *More info → Run anyway*. Every release is built by a public GitHub
Actions workflow from a tag, with a build-provenance attestation; any file on
the release page can be checked with
`gh attestation verify <file> --repo efebedelcigil/nextcalibur-control-center`.

The wizard shows a notice you have to accept, asks whether to start with
Windows, refuses to install without the NVIDIA driver, and installs one copy
per machine (a second run offers to repair the first). The application then
keeps itself current: it looks for a new release every quarter of an hour
and after every wake - a request GitHub answers "not modified", with no
body, until there is one. A new release is offered once and can be put off
that once; the next time it comes up it is installed, never in the middle
of a game.

## What it costs while it sits there

It lives in the notification area, so this is a promise it has to keep
rather than a footnote. Measured on the machine it was written for, on the
release build, hidden in the tray:

| | |
|---|---|
| Processor, window open | measured on the System page against the Lighting page, which shows no readings: 0.73 % of one core against 0.26 %. Almost all of the difference is the firmware read |
| Processor, hidden in the tray | 0.026–0.035 % of one core (measured over 180 s after a 200 s settle), one firmware read a minute and little else |
| Process priority | **BelowNormal** while in the background, minimized, or deactivated; **Normal** instantly on focus. The Windows OS scheduler unconditionally prioritizes games and heavy workloads |
| Firmware reads | one a minute while hidden, **one every two minutes while the machine is hot, a game has the screen or the processor is under heavy load**, none at all on the Lighting and Settings pages, none with the overheat warning off. Each read is one write to the mailbox, which raises a system-management interrupt - 21 ms on this laptop, measured - so the count matters more than anything else here. Before paying for one, the processor's own thermal register (through PawnIO) and the graphics card's (through NVML, only while the card is awake) are read, and while both are well below their thresholds the firmware is not asked at all. Watching never stops: a game is when the chips get hot. The warning itself waits while Windows says a game has the screen, and is shown when it ends. The vendor's Control Center polls the same mailbox every 6.1 seconds, measured by capture, whatever it is doing |
| Discrete GPU sleep | in Hybrid mode, the discrete card is never probed or woken from runtime D3 sleep by background health checks |
| Memory | around 24–35 MB of working set while hidden in the tray (and ~35–45 MB with the window open); memory trimming stands down during gaming |
| Network, this project's releases | every fifteen minutes and a minute after waking: the newest release once (3.6 kB), then a conditional request GitHub answers "not modified", with no body, until something is published - a game on screen included; what waits for the game is the offer |
| Network, dependencies | about 5 kB, at most four times a day and never while a game has the screen: Microsoft's channel index (813 bytes compressed), PawnIO's release (1.4 kB) |

Nothing is downloaded until you accept it, and each request is conditional,
so a server that answers "not modified" sends no body.

## What it does

| | |
|---|---|
| Four modes: Power Saver, Balanced (Office), Gaming, Performance | each the Windows power plan, the Windows power mode and the firmware's thermal profile together; Balanced runs on the firmware's Office profile with Windows' balanced plan; the System page says what each is for |
| Windows power modes as cards, within the chosen mode | |
| The mode on battery - Power Saver, Balanced or leave it - your mode back on the charger, and after a restart | |
| Repair of the power-mode fault the vendor's software leaves | a Windows power mode that holds the CPU at full speed while idle - found, fixed once, guarded |
| Processor ceilings, chosen and tested | each mode's ceiling within the measured upper bound - Power Saver as a percentage, the others as a clock limit with the boost kept; a ceiling test per mode (full load, from the ceiling in force down, until the mode's temperature holds), suggested when cooling was needed often; before it, what runs is listed and closed only on a ticked consent, and it will not start during an update, a driver or BIOS install or maintenance |
| Power definitions and who set them | the processor's base power, limits, throttle point and top clock, the graphics card's limit, the battery's capacity - each beside its maker's definition and who set the value in force |
| Plans watched | a change from outside to what Nextcalibur wrote is told, with a button to put it back; on another plan the automatic parts stand down |
| Sleep and screen, per mode | display-off and sleep timeouts for every mode in one table, plugged in and on battery, and the screen saver; each row is that mode's power plan, so it is the Control Panel's plan settings and a change in either shows in the other; nothing changed unless chosen |
| Each mode's power plan tuned | from what Windows itself chose for this machine, read at every start: Power Saver from Windows' Power saver with an efficient boost, both core types held to 90% (the boost off - measured 60 °C at full load against 97 °C with it), the efficient cores first on a hybrid processor; Balanced is Windows' Balanced; Gaming between Balanced and High performance; Performance is High performance without its pinned floor; every original kept and offered back at uninstall |
| Temperatures, fan speeds, clocks, CPU package power | CPU power through PawnIO, when installed |
| The graphics mode - Hybrid, Discrete, UMA | switched in the firmware; a restart you can cancel; the card's clock and draw read without waking it |
| Staying out of the way of games and heavy work | borderless and full-screen game detection, lower process priority in the background, fewer firmware reads - never none |
| Keyboard lighting | three zones, colour, six effects, brightness, five profiles; Fn+Space respected; set back as it was left at start and after sleep |
| Overheat warning | a threshold per chip, typeable; names the programs using the chip; a button that switches to Power Saver; the processor read from two sources - its own register at once, the controller as the reference - so a climb shows seconds earlier |
| Cool down before it gets hot | the temperature followed, not just compared: heading for the line, a notification says to press Fn+1 for the fan turbo before it gets there - the turbo is the controller's own and only its keyboard switches it (see [docs/PROTOCOL.md](docs/PROTOCOL.md)); *Emergency Office*, off unless chosen, also holds the processor to 70% |
| USB and Wi-Fi power saving, NVIDIA's power management mode | a switch each, Windows' or NVIDIA's own setting shown and changed - never by Nextcalibur on its own |
| Programs busy at idle | a scan finds them, or one by itself every 15 minutes while you are away - its own switch in Power Saver (on) and Balanced (off), never in Gaming or Performance; they go into Windows' Efficiency mode, set again whenever they start; the automatic scan leaves out programs with a window and anything using half a core or more; nothing closed |
| Crash protection and a standard log | a run that did not end cleanly is reported at the next start; crashes soon after starting make the next start a safe one; ISO 8601 log lines with levels, exception chains and fields; `nextcalibur selftest` checks every place it meets Windows and the hardware |
| Battery wear | Windows' own battery report, one button in Settings |
| Sleep and screen times reset by a Windows update | the times you keep are remembered; found changed at a start, they are said with a button that puts them back |
| Programs heating the machine for nothing | a program keeping a core or the graphics card busy, flat, for fifteen minutes in the background is named, with Task Manager a click away and "not for this program" beside it; Windows' own programs are never named; nothing is ended |
| A mode for a program | while a program on your list runs - a game, an editor, a long export - its mode is on, and yours comes back when it closes; told by Windows when programs start where Windows does, otherwise a look at the process list every 3 seconds; off until switched on, or until Scan for games is pressed |
| Asked once about a game played in a quiet mode | after a program that covered the screen closes, the window asks whether it should switch to Gaming or Performance from then on; the answer is a program rule; browsers and players never asked; nothing during the game, and heat from that time shown as one summary after it |
| The Fn keys from an external keyboard | the keyboard light and the system mode as shortcuts, off until switched on, any keys; refused when Windows, another program or a keyboard layout already uses them, and moved to free keys if that changes later |
| Only on the laptop it was made for | the machine is scanned at setup and every start (the firmware's own SMBIOS tables included) and the verdict kept; on any other laptop everything that is Casper's own stays off and Windows keeps its settings; a restore point is made before Nextcalibur's first changes |
| A record of every risky change, and a restore point first | graphics mode, drivers, repairs, WinUtil, Win11Debloat: asked with "create a restore point first" ticked; the question, the answer, the restore point's number and what was done kept with their times, in a file only administrators can write and in Windows' event log |
| Memory and every fixed drive | |
| A guided tour | `?` in the title bar walks every page and every control, and ends at the tray |
| Notifications in the window | a bell in the title bar with the number unread; what was said through Windows since the start, newest first, with the same button; held back during a game, still listed |
| A Settings page | everything the tray menu has, kept in step with it; the language; start-up preference (tray or window); WinUtil, Win11Debloat (someone else's tool for the ads and suggestions inside Windows 11, opened like WinUtil after a question and a restore point offer), the laptop maker's driver page, the issues page, the privacy policy |
| Tray icon, start with Windows, self-update, dependency update, a log | |
| Dark, light or Windows' theme; the application's own dialogues | |
| Nothing outside it changes it | settings where only administrators can write, recorded and put back if changed from outside; the application checks its own files, its folder's permissions and the .NET runtime under it, and stops writing to the firmware if any of that fails; NVIDIA's and PawnIO's files verified before use - see [docs/SECURITY.md](docs/SECURITY.md) |
| Fan curves | **deliberately not implemented** - see the FAQ |

The guided tour is the manual: seventy-one steps, one control at a time.

## Why it runs as administrator

Reading the firmware, switching the graphics card and reading the
processor's power all need it; the vendor's software runs the same way. You
are asked once, at the first start; after that a scheduled task starts it
with those rights and no prompt.

A task that starts a program elevated without asking is only safe if the
program's files cannot be swapped by something running as your account. So
the installer puts them under Program Files, where only administrators can
write, and accepts nowhere else; a copy that lives in your profile from an
earlier version is made Administrators' by the application at its first
elevated start. The portable copy, which can live anywhere, is prompted at
every start instead. Everything the window opens for you - the browser, the
log folder, Windows Settings - is opened with your own rights, not the
application's.

Nextcalibur installs **no kernel driver of its own**. The one reading that
needs one, the processor's power draw, comes through
[PawnIO](https://pawnio.eu) - a Microsoft-signed, open-source driver that is
yours to install; the application offers it, verifies its signature, and
keeps it current. Without it that number reads `--` and nothing else changes.

## Privacy

Nothing is collected and nothing about you is sent anywhere. The only
network requests are to GitHub, for the application's own updates and
PawnIO's, and there are none at all with automatic checks off.
[docs/PRIVACY.md](docs/PRIVACY.md) lists every request the application ever
makes.

## Uninstalling

From Windows Settings (`Installed apps`) or Control Panel. It asks whether to
delete your settings and logs, then - as the application itself - about what
you may want to keep: the power plans it created, the Windows repairs it made,
and each dependency (PawnIO) separately. Everything else of its own - files,
shortcuts, scheduled tasks, the sensor permission - goes without asking.

## Hardware

Developed and tested on one machine. Every claim in this repository was
measured there:

| | |
|---|---|
| Laptop | Casper Excalibur G870 (Tongfang **JS970** barebone) |
| CPU / GPU | Intel Core i7-12650H / NVIDIA GeForce RTX 4050 Laptop GPU + Intel UHD Graphics |
| Firmware | AMI BIOS `QQ141` |
| Windows | Windows 11 Pro, Insider Dev channel, build 10.0.29667 |
| Runtime | .NET 10 |
| Interface | ACPI-WMI `RW_GMWMI` on `ACPI\PNP0C14`, through the in-box `wmiacpi.sys` |

The model name is read at runtime and never written into the source. A
laptop is treated as supported by what its firmware answers, not by its
name: one that answers like this machine gets everything, one that answers
oddly gets readings only, and one without the interface gets nothing to
click - and nothing is changed on it. Other Tongfang/Uniwill machines that
expose `RW_GMWMI` may work; machines using the older Uniwill `ABBC0F6x` WMI
GUIDs or direct EC port I/O are not supported.

## Documents

- [docs/FAQ.md](docs/FAQ.md) - the questions people ask, and the technical ones behind them
- [docs/PRIVACY.md](docs/PRIVACY.md) - the privacy policy
- [docs/PROTOCOL.md](docs/PROTOCOL.md) - the firmware interface, with the evidence for each claim
- [docs/CLEAN-INSTALL.md](docs/CLEAN-INSTALL.md) - what the application needs on a machine that never had the vendor's software
- [docs/RELEASING.md](docs/RELEASING.md) - how releases are built and verified, and the signing options
- [docs/SECURITY.md](docs/SECURITY.md) - how to report a vulnerability
- `docs/releases/` - the notes of every release

There is also a command line, `nextcalibur`, built alongside: `sensors`,
`watch`, `clocks`, `info`, `overlay`, `gpu`, `access`, and `led`. Run it
from an elevated prompt.

## Building

Requires the .NET 10 SDK.

```
dotnet build Nextcalibur.sln -c Release
dotnet test Nextcalibur.sln -c Release
```

To produce the installers as well you need the Velopack CLI
(`dotnet tool install -g vpk`) and, for the wizard, Inno Setup 6:

```
.\build.ps1
```

`releases\` gets the Velopack package and the portable zip; `installer\output\`
gets the wizard. Releases themselves are built by the `Release` workflow from
a tag, not on a development machine.

## Rules of the project

This software talks to the laptop's embedded controller. Read
[docs/PROTOCOL.md](docs/PROTOCOL.md) before contributing.

- Never send a firmware command whose meaning is not documented.
- Read commands (`0xFA00`) before write commands (`0xFB00`).
- Nothing the vendor's software does not do to the fans.
- A machine that does not answer like the reference machine gets nothing to
  click: the check is on its answers, not its model name.
- Nothing on screen is invented: no reading, no default number where a
  measurement failed. `--` is the honest value.
- Nothing polls where a notification exists; nothing wakes a device the mode
  is keeping asleep.
- Nothing read off a machine - inventories, dumps, serial numbers - goes into
  the repository.

## Legal

Licensed under the [MIT License](LICENSE). Third-party notices are in
[docs/NOTICE.md](docs/NOTICE.md).

The hardware interface described in `docs/PROTOCOL.md` was determined by
observing the behaviour of the machine's own firmware and by inspecting
publicly readable metadata of software shipped on the device, for the sole
purpose of interoperability. Interface facts are not copyrightable
expression. No vendor source code, binaries or assets are reproduced or
redistributed by this project.

`nvml.dll` is loaded from the installed NVIDIA driver at runtime and is not
redistributed. The PawnIO driver is not redistributed either; the
application downloads it from its own releases. The one file of PawnIO's
shipped here is the `IntelMSR` module (`src/Nextcalibur.Core/Resources/PawnIO/`),
LGPL-2.1, travelling with its licence and byte for byte the published
release (a test checks the hash); it is handed to the driver through its
documented interface and nothing of it is linked into this code. Inno
Setup, used for the wizard, is free software under its own licence and is
not part of the repository.
