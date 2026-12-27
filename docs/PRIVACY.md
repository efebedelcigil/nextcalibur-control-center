# Privacy

Nextcalibur collects nothing about you and sends nothing about you
anywhere. This page says exactly what it does with data, so the claim can
be checked against the source rather than taken on trust.

## What leaves the machine

Only these, and only for the purposes named:

| When | Where to | What is sent | Why |
|---|---|---|---|
| A minute after start, every fifteen minutes, a minute after waking from sleep, or when you ask | `api.github.com` and `github.com` | An ordinary HTTPS request for this project's newest release (answered "not modified" while nothing is new); a download of the release package once you accept it, or when it is installed on its second offer | To find and install new versions |
| A minute after start (when nothing is on screen that should not be interrupted), then at most every six hours, or when you ask | `api.github.com` and `github.com` | A request for PawnIO's release list; a download of its installer if you accept | To offer the driver the CPU power reading needs, and keep it current |
| At the same times | `raw.githubusercontent.com`, and `builds.dotnet.microsoft.com` for a download | A request for Microsoft's list of .NET releases; a download of the runtime installer if you accept | To offer the .NET runtime's security patches, which Windows also delivers |
| When you press *Open WinUtil* and confirm | `christitus.com` | A PowerShell download of that script | Because you asked for it; it is not part of Nextcalibur |
| When you press *Win11Debloat* and confirm | `debloat.raphi.re` | A PowerShell download of that script | Because you asked for it; it is not part of Nextcalibur |
| When you press *Driver downloads* or *Open issues* | the laptop maker's site, `github.com` | Your browser opens the page | Because you asked for it |

**What the checks cost.** Measured on 13 September 2026, on the wire:
Microsoft's channel index 813 bytes compressed, PawnIO's release 1.4 kB,
this project's newest release 3.6 kB - about 9 kB with headers for one
check, four checks a day, under 40 kB a day. Each is asked conditionally,
so a server that answers "not modified" sends no body at all. Nothing is
asked while a game has the screen. Nothing is downloaded until you accept
something.

Every request carries what any HTTPS request carries - your IP address and
a user-agent string (`Nextcalibur`, or Velopack's for the updater). No
identifier of yours, no hardware serial, no settings, no readings, no log
is ever included. There is no account, no sign-in, no telemetry, no crash
reporting, no analytics, no advertising, and no third-party library that
phones home.

The check for this project's releases cannot be switched off since 0.5.12:
an old version of software that writes to the firmware is not left
running. Between releases it is a conditional request answered "not
modified" with no body. Nothing else on the list above runs without the
event named in its row.

## What stays on the machine

- **Settings** - `%ProgramData%\Nextcalibur\<your account's SID>\settings.json`
  and `led.json`: your preferences (mode, thresholds, lighting, the switches
  on the Settings page, the program rules, and the names of programs you
  answered "stay as it is" about after a game, and the programs you put into
  Efficiency mode). Only administrators can change them - you can read
  them - and each has a record of its hash and a last-good copy beside it,
  so a change made from outside the application is noticed and undone.
  Versions up to 0.5.8 kept them in `%AppData%\Nextcalibur`; they are moved
  from there once and the old folder removed.
- **Log** - `%ProgramData%\Nextcalibur\<your account's SID>\logs\`: one file a day, seven kept,
  events only - starts, mode changes, graphics switches, updates, faults.
  Never sensor readings, never anything typed. It is yours: *Open log* in
  the corner shows it, and it is only ever sent anywhere if you attach it to
  a report yourself.
- **Audit log** - `%ProgramData%\Nextcalibur\<your account's SID>\audit.jsonl`,
  and the same lines in Windows' Application event log under the source
  "Nextcalibur": every change that could need undoing - what you were
  asked, what you answered, whether a restore point was ticked and made
  (its number), what was done - with the time and the Windows account's
  name. It exists so that what happened to the machine, and who chose it,
  can be read afterwards. The file goes with your settings at uninstall;
  the event log entries are Windows' and stay.
- **Machine scan** - `%ProgramData%\Nextcalibur\machine-scan.json`: whether
  this laptop answers like a Casper Excalibur, the BIOS's maker, version,
  date and release, the embedded controller's release, the system and board
  names, the processor's name and top clock and the memory modules as the
  firmware lists them (SMBIOS), and when the verdict last changed - read at
  setup and every start, kept to compare one scan with the next.
- **Power plan originals** - `HKLM\SOFTWARE\Nextcalibur\PlanMarkers`: the
  value each power plan setting had before Nextcalibur changed it (the
  floor repair, the mode profile and, up to 0.7.3, a display timeout of never), so uninstall
  can put it back. Numbers and plan identifiers only.
- **Scheduled tasks** and, on a laptop the firmware interface exists on,
  the changes to Windows' power settings described in the README.

All of it is removed by the uninstall; it asks first only about the power
plans, the power repair and the dependencies, which you may want to keep.

- **Ceiling tests** - in the log and the audit log: what was running before,
  at each step and after (program names, process numbers, paths, processor
  and disk use), what was closed and how, the consent you ticked, the
  readings of each step. On this machine only, like everything above.

## What it reads

Temperatures, fan speeds, clocks, power draw, memory and disk use, the
keyboard lighting state and the graphics mode - from the laptop's firmware
interface, Windows and the drivers, for display in the window. None of it
is stored beyond the moment, except the lighting state and the chosen mode,
which are settings.

## Children of the application

Programs Nextcalibur opens for you - the browser, Explorer, Windows
Settings - are started with your ordinary rights, not the administrator
rights the application runs with. WinUtil and Win11Debloat alone are started
elevated, on purpose, after asking.

## Changes

This page is kept with the source, and changes to it appear in the release
notes. Questions: open an issue on the repository.
