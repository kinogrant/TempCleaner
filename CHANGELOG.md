# Changelog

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
