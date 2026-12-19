<p align="center"><img src="assets/icon.png" width="96" alt="TempCleaner icon"></p>

<h1 align="center">TempCleaner</h1>

<p align="center">
  🇬🇧 <b>English description is below</b> — <a href="#english">jump to English</a> · 🇺🇦 <a href="README.uk.md">Українська</a>
</p>

<p align="center">
  <a href="https://github.com/kinogrant/TempCleaner/releases/latest/download/TempCleaner.exe"><b>⬇ Скачать TempCleaner.exe</b></a> · Windows 10 и 11 · бесплатно · ~300 КБ
</p>

---

## Что это

**TempCleaner** — маленькая бесплатная программа для Windows 10 и 11, которая освобождает место на диске C:. Она удаляет временные файлы и кэш, которые Windows, браузеры и программы копят сами и потом создают заново. Живёт рядом с часами, показывает объём мусора на панели задач и чистит по кнопке, при выключении ПК или по расписанию.

<p align="center">
  <img src="docs/ru/taskbar.png" alt="Виджет TempCleaner на панели задач"><br><br>
  <img src="docs/ru/panel.png" width="340" alt="Панель TempCleaner">
</p>

## Кому пригодится

- **Тем, у кого мало места на C:** — ноутбуки и ПК с SSD на 128–256 ГБ, где гигабайты кэша заметны.
- **Тем, кто не хочет вспоминать про очистку** — программа делает это сама при выключении ПК.
- **Тем, кто боится «чистилок»** — она удаляет только временные файлы и никогда не трогает личные файлы, игры и сохранения (подробно ниже).
- **Игрокам** — ничего не делает во время полноэкранной игры и не удаляет кэш шейдеров видеокарты, поэтому играм не нужно заново собирать шейдеры после очистки.

## Что даёт

- Свободное место на диске без ручной возни с «Очисткой диска».
- Всегда видно, сколько мусора накопилось: виджет на панели задач и значок у часов.
- Спокойствие: что удаляется и что защищено — расписано ниже, код открыт.
- Никакой рекламы, телеметрии, аккаунтов и прав администратора.

## Как работает

1. Каждые 5 минут (настраивается) **пересчитывает** объём мусора. Проверка только считает, ничего не удаляет.
2. Показывает объём и статус: 🟢 небольшой (до 300 МБ), 🟡 умеренный (300 МБ – 1 ГБ), 🟠 большой (больше 1 ГБ).
3. **Удаляет** только когда вы решили: кнопкой «Очистить», при выключении или перезагрузке ПК (по умолчанию) или по расписанию.
4. Пропускает файлы моложе 1 часа (настраивается) и файлы, открытые программами.
5. После очистки показывает уведомление с объёмом; история — в «Журнале» (ссылка в панели).

<p align="center">
  <img src="docs/ru/settings.png" width="860" alt="Окно установки и настроек TempCleaner">
</p>

## Безопасность

**Что удаляется** (каждый пункт можно выключить):

| Пункт | Папка |
|---|---|
| Временные файлы пользователя | `%TEMP%` |
| Временные файлы Windows | `C:\Windows\Temp` — только ваши файлы |
| Кэш браузеров | Chrome, Edge, Яндекс, Opera, Brave, Vivaldi: папки `Cache`, `Code Cache`, `GPUCache`, `Service Worker\CacheStorage`; Firefox: `cache2`. Пароли, cookies, история и вкладки остаются |
| Дампы сбоев программ | `%LOCALAPPDATA%\CrashDumps` |
| Системный интернет-кэш | `%LOCALAPPDATA%\Microsoft\Windows\INetCache` |
| Отчёты об ошибках Windows | `C:\ProgramData\Microsoft\Windows\WER\ReportArchive` — только ваши файлы |
| Корзина | выключено по умолчанию |

**Что не удаляется никогда** — эта проверка стоит перед каждым удалением файла при очистке, что бы ни было в списке выше (Корзину по вашему выбору очищает сама Windows, кэш шейдеров сбрасывается только кнопкой в карточке CS2): Документы, Рабочий стол, Загрузки, OneDrive, сохранения игр (`Saved Games`, `My Games`), папки Steam, Epic Games и GOG, кэш шейдеров видеокарт (NVIDIA, AMD, Intel, DirectX). Ссылки и junction-папки не проходятся. Файлы моложе заданного возраста и открытые файлы пропускаются.

**Ручные действия.** Карточки «Counter-Strike 2» и «Discord» появляются, только если эти программы установлены, и ничего не делают сами:
- CS2: кнопка «Сбросить кэш шейдеров» — после подтверждения; автоочистка этот кэш не трогает.
- Discord: «Включить ускорение» меняет одну настройку (`enableHardwareAcceleration`), кнопка «Вернуть как было» возвращает её.

**Сеть.** Единственный запрос — проверка новой версии на `api.github.com` раз в 6 часов и при открытии панели (не чаще раза в час). Обновление скачивается только по вашей кнопке и перед запуском сверяется по SHA-256. Проверку можно выключить в настройках.

**Ресурсы.** Около 55 МБ памяти и около 0% процессора в простое (замер в Windows 11, версия 1.0.4), фоновый приоритет; во время полноэкранной игры ничего не делает.

## Установка

1. Скачайте [TempCleaner.exe](https://github.com/kinogrant/TempCleaner/releases/latest/download/TempCleaner.exe).
2. Запустите. Windows может показать **«Система Windows защитила ваш компьютер»** — ниже написано, почему и как проверить файл. Затем «Подробнее» → «Выполнить в любом случае».
3. Выберите настройки и нажмите **«Установить»**. Права администратора не нужны.
4. Значок появится рядом с часами, виджет — на панели задач. Если значок спрятан под «^»: «Параметры → Персонализация → Панель задач → Другие значки в трее → TempCleaner → Вкл.»

Без установки: `TempCleaner.exe --portable`.

### Почему SmartScreen предупреждает и как проверить файл

SmartScreen предупреждает о новых программах **без цифровой подписи и без накопленной «репутации»** у Microsoft — само по себе это не значит, что в файле вирус. Подписи пока нет, поэтому проверьте файл сами:

1. Скачивайте только со страницы [Releases](https://github.com/kinogrant/TempCleaner/releases) этого репозитория.
2. Сверьте контрольную сумму с файлом `TempCleaner.exe.sha256` из того же релиза:
   ```powershell
   (Get-FileHash .\TempCleaner.exe -Algorithm SHA256).Hash
   ```
   Строки должны совпасть (регистр букв не важен).
3. Или соберите программу сами из исходников — см. «Сборка».

Не отключайте SmartScreen и антивирус ради этой программы.

## Как пользоваться

| Действие | Как |
|---|---|
| Открыть панель | Клик по значку у часов или по виджету |
| Очистить сейчас | «Очистить» в панели или правый клик по значку → «Очистить сейчас» |
| Настройки | ⚙ в панели или правый клик → «Настройки» |
| История очисток | «Журнал» в панели или правый клик → «Журнал» |
| Обновить | Кнопка «Обновить до …» в панели или «Настройки → Обновления → Проверить сейчас» |
| Удалить программу | «Параметры → Приложения → Установленные приложения → TempCleaner → Удалить» |

Настройки и журнал лежат в `%LOCALAPPDATA%\TempCleaner\`.

## Сборка

Нужны Windows и компилятор C# из [Build Tools for Visual Studio](https://visualstudio.microsoft.com/ru/downloads/#build-tools-for-visual-studio-2022).

```powershell
git clone https://github.com/kinogrant/TempCleaner.git
cd TempCleaner
powershell -ExecutionPolicy Bypass -File build.ps1
# результат: dist\TempCleaner.exe и dist\TempCleaner.exe.sha256
```

Проверка без удаления: `TempCleaner.exe --dry-run` пишет `dry-run.txt` рядом с exe.

## Автор и лицензия

Автор — **kinogrant**. Идеи, ошибки, доработки: [Telegram @kinogrant](https://t.me/kinogrant) · [seozpru@gmail.com](mailto:seozpru@gmail.com) · [Issues](https://github.com/kinogrant/TempCleaner/issues). Изменения по версиям — в [CHANGELOG.md](CHANGELOG.md).

[MIT](LICENSE) © 2026 kinogrant: код можно использовать, менять и распространять, сохраняя уведомление с именем автора.

---

<a id="english"></a>

# 🇬🇧 English

<p align="center">
  <a href="https://github.com/kinogrant/TempCleaner/releases/latest/download/TempCleaner.exe"><b>⬇ Download TempCleaner.exe</b></a> · Windows 10 and 11 · free · ~300 KB
</p>

## What it is

**TempCleaner** is a small free app for Windows 10 and 11 that frees up space on drive C:. It removes temporary files and caches that Windows, browsers and apps pile up and recreate on their own. It lives next to the clock, shows how much junk there is on the taskbar and cleans it with one click, when you shut down the PC or on a schedule.

<p align="center">
  <img src="docs/en/taskbar.png" alt="TempCleaner widget on the taskbar"><br><br>
  <img src="docs/en/panel.png" width="340" alt="TempCleaner panel">
</p>

## Who it is for

- **Low space on C:** — laptops and PCs with a 128–256 GB SSD, where gigabytes of cache matter.
- **People who forget to clean up** — it does it by itself at shutdown.
- **People wary of "cleaners"** — it removes temporary files only and never touches personal files, games or saves (details below).
- **Gamers** — does nothing while a full-screen game runs and never deletes the GPU shader cache, so games don't have to rebuild shaders after a cleanup.

## What you get

- Free disk space without manual Disk Cleanup runs.
- Always know how much junk has piled up: taskbar widget and tray icon.
- Peace of mind: what is deleted and what is protected is listed below, and the code is open.
- No ads, no telemetry, no accounts, no admin rights.

## How it works

1. Every 5 minutes (configurable) it **recounts** the junk. Scanning only counts, it never deletes.
2. Shows the amount and a status: 🟢 small (under 300 MB), 🟡 moderate (300 MB – 1 GB), 🟠 large (over 1 GB).
3. **Deletes** only when you decide: the "Clean up" button, at shutdown or restart (default) or on a schedule.
4. Skips files newer than 1 hour (configurable) and files that are in use.
5. After a cleanup it shows a notification with the amount; the history is in "Log" (link in the panel).

<p align="center">
  <img src="docs/en/settings.png" width="860" alt="TempCleaner setup and settings window">
</p>

## Safety

**What is deleted** (each item can be turned off):

| Item | Folder |
|---|---|
| User temporary files | `%TEMP%` |
| Windows temporary files | `C:\Windows\Temp` — your own files only |
| Browser cache | Chrome, Edge, Yandex, Opera, Brave, Vivaldi: `Cache`, `Code Cache`, `GPUCache`, `Service Worker\CacheStorage`; Firefox: `cache2`. Passwords, cookies, history and tabs stay |
| Application crash dumps | `%LOCALAPPDATA%\CrashDumps` |
| Windows internet cache | `%LOCALAPPDATA%\Microsoft\Windows\INetCache` |
| Windows error reports | `C:\ProgramData\Microsoft\Windows\WER\ReportArchive` — your own files only |
| Recycle Bin | off by default |

**Never deleted** — checked right before every file is deleted during a cleanup, whatever the list above says (the Recycle Bin, if you turn it on, is emptied by Windows itself; the shader cache is reset only with the CS2 card button): Documents, Desktop, Downloads, OneDrive, game saves (`Saved Games`, `My Games`), Steam, Epic Games and GOG folders, GPU shader caches (NVIDIA, AMD, Intel, DirectX). Links and junctions are not followed. Files newer than the age limit and files in use are skipped.

**Manual actions.** The "Counter-Strike 2" and "Discord" cards appear only if those apps are installed, and never act on their own:
- CS2: "Reset shader cache" asks first; automatic cleanup never touches this cache.
- Discord: "Turn on acceleration" changes one setting (`enableHardwareAcceleration`), "Undo" sets it back.

**Network.** The only request is a new-version check to `api.github.com` every 6 hours and when you open the panel (at most once an hour). An update is downloaded only when you click and is checked with SHA-256 before it runs. You can turn the check off in Settings.

**Resources.** About 55 MB of RAM and about 0% CPU when idle (measured on Windows 11, version 1.0.4), background priority; does nothing while a full-screen game runs.

## Install

1. Download [TempCleaner.exe](https://github.com/kinogrant/TempCleaner/releases/latest/download/TempCleaner.exe).
2. Run it. Windows may show **"Windows protected your PC"** — see below why and how to check the file. Then "More info" → "Run anyway".
3. Choose the settings and click **Install**. No admin rights needed.
4. The icon appears next to the clock and the widget on the taskbar. If the icon is hidden under "^": *Settings → Personalization → Taskbar → Other system tray icons → TempCleaner → On.*

Run without installing: `TempCleaner.exe --portable`.

### Why SmartScreen warns and how to check the file

SmartScreen warns about new apps **without a code-signing certificate and without an established reputation** with Microsoft — by itself this does not mean the file is a virus. The exe is not signed yet, so check it yourself:

1. Download only from this repository's [Releases](https://github.com/kinogrant/TempCleaner/releases) page.
2. Compare the checksum with `TempCleaner.exe.sha256` from the same release:
   ```powershell
   (Get-FileHash .\TempCleaner.exe -Algorithm SHA256).Hash
   ```
   The two strings must match (letter case does not matter).
3. Or build it yourself from source — see "Build".

Do not turn off SmartScreen or your antivirus for this app.

## Usage

| Action | How |
|---|---|
| Open the panel | Click the tray icon or the taskbar widget |
| Clean now | "Clean up" in the panel, or right-click the icon → "Clean up now" |
| Settings | ⚙ in the panel, or right-click → "Settings" |
| Cleanup history | "Log" in the panel, or right-click → "Log" |
| Update | "Update to …" button in the panel, or "Settings → Updates → Check now" |
| Uninstall | *Settings → Apps → Installed apps → TempCleaner → Uninstall* |

Settings and the log are stored in `%LOCALAPPDATA%\TempCleaner\`.

## Build

Requires Windows and the C# compiler from [Build Tools for Visual Studio](https://visualstudio.microsoft.com/downloads/#build-tools-for-visual-studio-2022).

```powershell
git clone https://github.com/kinogrant/TempCleaner.git
cd TempCleaner
powershell -ExecutionPolicy Bypass -File build.ps1
# result: dist\TempCleaner.exe and dist\TempCleaner.exe.sha256
```

Self-check without deleting anything: `TempCleaner.exe --dry-run` writes `dry-run.txt` next to the exe.

## Author and license

Made by **kinogrant**. Ideas, bugs, custom features: [Telegram @kinogrant](https://t.me/kinogrant) · [seozpru@gmail.com](mailto:seozpru@gmail.com) · [Issues](https://github.com/kinogrant/TempCleaner/issues). What changed in each version: [CHANGELOG.md](CHANGELOG.md).

[MIT](LICENSE) © 2026 kinogrant: you may use, change and share the code; keep the copyright notice with the author's name.
