# Changelog

## 1.1.1 — 2026-12-21

- No status dot on the tray icon and the taskbar widget while there is little to clean (under 300 MB); the yellow and orange dots stay as a reminder

## 1.1.0 — 2026-12-21

- Look: one graphite palette, neutral "on" switches (no green or blue text, blue only on the main action), settings rows are 40 px high and flow into at most 3 columns, the big logo is gone from the settings header
- Placeholders instead of "…" and empty lists: the panel opens at once with skeleton bars and fills in when the scan ends; in Settings the update check and the Discord state show a placeholder while they are being found out
- The panel from `--show` no longer waits for the first scan before it appears
- `--settings` opens the settings window for a preview (nothing is saved); `--lang=ru|en|uk` previews another language
- Screenshots of the panel, settings and the "installed" window in `docs/` (ru, en, uk) are from this version; the taskbar widget pictures are unchanged
- The panel keeps its size while loading: category names are shown at once, only the sizes are placeholders; the progress bar is neutral grey (colour stays on the status dot)
- Settings: fields, segments and buttons are 40 px high, "Cancel" and "Save" have the same size

## 1.0.14 — 2026-12-21

- Crash fixed: turning the taskbar widget off, then exiting and clicking the icon showed an error window ("TaskbarWidget" already disposed). The widget's timer now stops with the widget, and turning the widget on again creates a new one
- Any unexpected error is written to the log ("error | ...") instead of showing the .NET error window

## 1.0.13 — 2026-12-19

- Readable everywhere (text contrast at least 4.5:1): the "Clean up" button keeps black text on blue while cleaning (was grey on blue), the pressed blue is lighter, inactive buttons are grey with light grey text, inactive unit switches, the schedule row when it is off and the low-disk warning are easier to read
- "Done — nothing to remove" instead of "Done: −0 MB"

## 1.0.12 — 2026-12-19

- Recycle Bin was never emptied on 64-bit Windows: the size query used the 32-bit structure layout, Windows rejected it and the bin looked empty. Fixed — the bin is counted in the panel and emptied when the option is on

## 1.0.11 — 2026-12-19

- Taskbar widget: at 125/150 % display scaling it could take its colour from the window above the taskbar and turn light; the colour is now read from the taskbar itself

## 1.0.10 — 2026-12-19

- Smooth rounded corners: cards, buttons, number fields and the panel bar are drawn with anti-aliasing instead of being clipped (corners were jagged and some buttons lost a pixel on the right)
- Taskbar widget takes the taskbar's own colour, so there is no visible box around it; a rounded highlight appears on hover, like Windows' own taskbar buttons

## 1.0.9 — 2026-12-19

- Panel: the amount bar has rounded ends like its track (the right end of the fill was square)
- One corner radius everywhere: cards, buttons, fields, switches of units, the panel bar and the taskbar widget
- Settings window: all columns end on one line, the first row of every card starts at the same height, CS2 and Discord controls sit on one line

## 1.0.8 — 2026-12-19

- Author shown by name: Valerii Sudorgin (Валерий Судоргин) — in the app, LICENSE and README
- "Report a bug" opens a bug form with the app version already filled in
- GitHub: issue forms (bug, idea, translation), SECURITY.md
- README: clearer first screen, "Why use it if Windows has Storage Sense?" and FAQ in Russian and English

## 1.0.7 — 2026-12-19

- Setup and Settings window: "About" (version, author, license, contacts) moved from its own card to the footer, left of the buttons — the window is lower and fits small screens with less scrolling
- Clearer wording after an independent UX review: what the app does and what it never touches is said at the top of the window; "Recount space every", "Keep files newer than", "Scanning only counts, never deletes"; plainer names of the cleanup items
- Neutral status: small / moderate / large amount, orange instead of red (red is for real errors); "Nothing to clean" and a disabled button when there is nothing to remove
- After-install window says what was installed and where the icon is; "Open TempCleaner" opens the panel
- Discord card: "Undo" turns hardware acceleration back off (only if TempCleaner turned it on)
- Panel footer: "Log" link to the cleanup history; Updates card links to release notes instead of an outdated "What's new"
- Brighter secondary text
- README: Russian first, English below, what is deleted and never deleted (with folders), how to check the exe when SmartScreen warns

## 1.0.6 — 2026-12-19

- Setup and Settings window fits small screens: cards flow into 3–4 columns across the screen instead of growing down, the window is never taller than the screen (minus the taskbar) at 100/125/150 % scaling, and if it still does not fit only the cards scroll — the header and the buttons stay visible

## 1.0.5 — 2026-12-19

- "Update to 1.0.x" button under "Clean up" in the panel when a new version is out
- Update check every 6 hours and when you open the panel (at most once an hour), not once a day

## 1.0.4 — 2026-12-19

- Stays out of the way of games: no recounts, scheduled cleanups or checks while a full-screen game runs (resumes after it)
- Runs at below-normal priority; scans and cleanups use Windows background mode (lowest CPU and disk I/O priority)
- Measured: ~55 MB RAM, 0% CPU when idle, ~0.4 s of CPU per recount

## 1.0.3 — 2026-12-19

- Counter-Strike 2 card (shown when Steam has CS2): one-click GPU shader cache reset (NVIDIA/AMD) and a reminder after each CS2 update — never runs by itself, asks first
- Apps card (shown when Discord is installed): turn on Discord hardware acceleration in one click, old settings kept in settings.json.bak
- Taskbar widget shows news instead of "All good": "Update 1.0.x — click" with a blinking dot, or "CS2 updated — reset shaders"
- Widget width follows its text

## 1.0.2 — 2026-12-19

- Hard protection list checked on every delete: GPU shader caches (NVIDIA, AMD, Intel, DirectX), Steam shader cache, game folders, saves, Documents, Desktop and Downloads are never deleted — even if a future cleanup target overlaps them

## 1.0.1 — 2026-12-19

- Safer cleanup of shared Windows folders: paths are re-checked right before deleting, only your own files are removed from `C:\Windows\Temp` and error reports
- Update downloads are checked with SHA-256 from the same release
- "Check now" button matches the rest of the Settings window
- Build script finds the C# compiler with vswhere and checks its Microsoft signature

## 1.0.0 — 2026-12-19

First public release.

- Tray icon with status color and a taskbar widget (junk size and status, hides in full-screen games)
- Panel next to the clock: junk by category, drive C: free space, one-click cleanup
- Cleanup at shutdown/restart, on a schedule (minutes, hours or days) and on demand
- Recounts junk every N minutes; never touches files newer than N minutes/hours or files in use
- Cleans user and Windows temp, browser caches (Chrome, Edge, Yandex, Opera, Brave, Vivaldi, Firefox), crash dumps, Windows internet cache, error reports, Recycle Bin (optional)
- GPU shader caches are never deleted
- Setup wizard and settings in English, Russian and Ukrainian (system language by default)
- Per-user install without admin rights, uninstall from Settings → Apps
- Daily update check on GitHub, one-click update verified with SHA-256

## Planned

- macOS version
- Code signing
