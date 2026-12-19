<p align="center"><img src="assets/icon.png" width="96" alt="TempCleaner icon"></p>

<h1 align="center">TempCleaner</h1>

<p align="center">
  <b>Free, lightweight temp-files cleaner for Windows 10 and 11 that lives next to your clock.</b><br>
  Watches junk in real time, shows it on the taskbar and cleans it on demand, on a schedule or when you shut down the PC.
</p>

<p align="center">
  <a href="https://github.com/kinogrant/TempCleaner/releases/latest/download/TempCleaner.exe"><b>⬇ Download TempCleaner.exe</b></a> ·
  <a href="README.ru.md">Русский</a> ·
  <a href="README.uk.md">Українська</a>
</p>

<p align="center">
  <img src="docs/taskbar.png" alt="TempCleaner widget on the Windows 11 taskbar"><br><br>
  <img src="docs/panel.png" width="330" alt="TempCleaner panel">
</p>

## Why

Temp folders, browser caches and crash dumps quietly eat gigabytes on the system drive. Big cleaners are heavy, nag you or run once in a while. TempCleaner is a ~280 KB tray app that keeps an eye on that junk all the time and removes it without getting in your way.

## Features

- **Taskbar widget** — junk size and status right on the taskbar, like the weather widget.
- **Status colors** — 🟢 all good (under 300 MB), 🟡 clean up soon (300 MB – 1 GB), 🔴 clean now (over 1 GB).
- **Cleans automatically** — when the PC shuts down or restarts, and/or every N minutes, hours or days.
- **Real-time monitoring** — recounts junk every N minutes (5 by default).
- **Safe by default** — never touches files newer than N minutes/hours (1 hour by default) or files that are in use.
- **What it cleans** (each can be switched off):
  - user and Windows temp folders;
  - browser caches — Chrome, Edge, Yandex, Opera, Brave, Vivaldi, Firefox (cache only: passwords, cookies, history and tabs stay);
  - crash dumps, Windows internet cache, error reports;
  - Recycle Bin (off by default).
- **Gamer-friendly** — GPU shader caches are never deleted, so games do not recompile shaders; the widget hides in full-screen games.
- **One-click updates** — checks GitHub once a day; the version in the panel footer blinks when an update is out. The download is verified with SHA-256 before it runs.
- **3 languages** — English, Russian, Ukrainian; picks the system language automatically.
- **No admin rights, no telemetry, no ads.** Per-user install, uninstall from *Settings → Apps*.

<p align="center">
  <img src="docs/settings.png" width="640" alt="TempCleaner settings">
</p>

## Install

1. Download [TempCleaner.exe](https://github.com/kinogrant/TempCleaner/releases/latest/download/TempCleaner.exe).
2. Run it, choose the settings and click **Install**.
3. The icon appears next to the clock and the widget on the taskbar.

> **Windows SmartScreen:** the exe is not code-signed yet, so Windows may show *"Windows protected your PC"*. Click **More info → Run anyway**. The full source code is in this repository — you can read it or build it yourself (see below).

Run without installing: `TempCleaner.exe --portable`.

## Usage

| Action | How |
|---|---|
| Open the panel | Click the tray icon or the taskbar widget |
| Clean now | **Clean up** in the panel, or right-click the icon → *Clean up now* |
| Settings | ⚙ in the panel, or right-click → *Settings* |
| Cleanup history | Right-click → *Log* |
| Update | Click the blinking version in the panel footer, or *Settings → Updates → Check now* |
| Uninstall | *Settings → Apps → Installed apps → TempCleaner → Uninstall* |

Settings and the log are stored in `%LOCALAPPDATA%\TempCleaner\`.

## Privacy

TempCleaner works offline. The only network request is the daily update check to `api.github.com` (you can turn it off in *Settings → Updates*). Nothing about your PC is sent anywhere.

## Build from source

Requires Windows and the C# compiler from [Build Tools for Visual Studio](https://visualstudio.microsoft.com/downloads/#build-tools-for-visual-studio-2022).

```powershell
git clone https://github.com/kinogrant/TempCleaner.git
cd TempCleaner
powershell -ExecutionPolicy Bypass -File build.ps1
# result: dist\TempCleaner.exe and dist\TempCleaner.exe.sha256
```

Self-check without deleting anything: `TempCleaner.exe --dry-run` writes `dry-run.txt` next to the exe.

## Roadmap

- macOS version (menu bar app)
- Code signing, so SmartScreen does not warn
- More cleanup targets on request — [open an issue](https://github.com/kinogrant/TempCleaner/issues)

See [CHANGELOG.md](CHANGELOG.md) for what changed in each version.

## FAQ

**Will it delete something important?**
Only temporary folders and caches that Windows and browsers recreate on their own. Files in use and files newer than the age limit are skipped.

**Why does the browser start a bit slower after cleaning?**
It downloads its cache again. That is normal and takes a few seconds.

**The tray icon is hidden under "^".**
Windows 11: *Settings → Personalization → Taskbar → Other system tray icons → TempCleaner → On.*

## Author and contact

Made by **kinogrant**. Ideas, bugs, custom features or your own version of the app — write to me:

- Telegram: [@kinogrant](https://t.me/kinogrant)
- Email: [seozpru@gmail.com](mailto:seozpru@gmail.com)
- Issues: [github.com/kinogrant/TempCleaner/issues](https://github.com/kinogrant/TempCleaner/issues)

## License

[MIT](LICENSE) © 2026 kinogrant. You may use, change and share the code; keep the copyright notice with the author's name in every copy.
