<p align="center"><img src="docs/og.png" width="860" alt="TempCleaner — очистка временных файлов Windows"></p>

<h1 align="center">TempCleaner — очистка временных файлов Windows 10/11</h1>

<p align="center">
  🇬🇧 <b>English description is below</b> — <a href="#english">jump to English</a> · 🇺🇦 <a href="README.uk.md">Українська</a>
</p>

<p align="center">
  Бесплатная утилита с открытым кодом (~300 КБ), которая освобождает место на диске C:, автоматически удаляя временные файлы и кэш.
</p>

- **Безопасно по умолчанию** — не трогает личные файлы, игры, сохранения, открытые и свежие файлы.
- **Чистит сама** — при выключении ПК, по расписанию или в один клик.
- **Всё на виду** — объём мусора на панели задач и в трее.
- **Ничего лишнего** — без рекламы, телеметрии и прав администратора.

<p align="center">
  <a href="https://github.com/kinogrant/TempCleaner/releases/latest/download/TempCleaner.exe"><b>⬇ Скачать TempCleaner</b></a> · <a href="https://sudorgin.net/ru/catalog/tempcleaner/">Страница программы</a> · <a href="https://sudorgin.net/ru/catalog/tempcleaner/#reviews">Оставить отзыв</a> · <a href="#smartscreen-ru">SHA-256 и SmartScreen</a> · Windows 10/11 · MIT · RU / UK / EN
</p>

<p align="center">
  <img src="docs/ru/taskbar.png" alt="Виджет TempCleaner на панели задач Windows 11 — объём временных файлов"><br><br>
  <img src="docs/ru/panel-framed.png" width="340" alt="Панель TempCleaner — очистка временных файлов и кэша браузеров">
</p>

## Кому пригодится

- **Тем, у кого мало места на C:** — ноутбуки и ПК с SSD на 128–256 ГБ, где гигабайты кэша заметны.
- **Тем, кто не хочет вспоминать про очистку** — программа делает это сама при выключении ПК.
- **Тем, кто боится «чистилок»** — она удаляет только временные файлы и никогда не трогает личные файлы, игры и сохранения (подробно ниже).
- **Игрокам** — ничего не делает во время полноэкранной игры и не удаляет кэш шейдеров видеокарты, поэтому играм не нужно заново собирать шейдеры после очистки.

## Как работает

1. Каждые 5 минут (настраивается) **пересчитывает** объём мусора. Проверка только считает, ничего не удаляет.
2. Показывает объём и статус: 🟢 небольшой (до 300 МБ), 🟡 умеренный (300 МБ – 1 ГБ), 🟠 большой (больше 1 ГБ).
3. **Удаляет** только когда вы решили: кнопкой «Очистить», при выключении или перезагрузке ПК (по умолчанию) или по расписанию.
4. Пропускает файлы моложе 1 часа (настраивается) и файлы, открытые программами.
5. После очистки показывает уведомление с объёмом; история — в «Журнале» (ссылка в панели).

<p align="center">
  <img src="docs/ru/settings-framed.png" width="860" alt="Настройки автоматической очистки Windows в TempCleaner">
</p>

## Зачем, если в Windows есть «Контроль памяти»?

«Контроль памяти» (Storage Sense) — встроенная функция Windows, и многим её хватает. Если хватает и вам — ставить TempCleaner не нужно.

TempCleaner добавляет то, чего там нет: очистку кэша популярных браузеров (Chrome, Edge, Firefox, Яндекс и других), очистку при выключении ПК, счётчик мусора по категориям прямо на панели задач и порог «не удалять файлы моложе N часов». И всё это — в программе на ~300 КБ без прав администратора.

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

<a id="smartscreen-ru"></a>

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

## Частые вопросы

**Безопасно ли удалять временные файлы Windows?**
Обычно да: Windows и программы создают их заново. TempCleaner дополнительно пропускает свежие и открытые файлы и не трогает личные папки, игры и сохранения. Корзина по умолчанию не очищается.

**Чем TempCleaner отличается от CCleaner и BleachBit?**
Он меньше и проще: только временные файлы и кэш, автоматически и в фоне. Не чистит реестр, не показывает рекламу, не требует прав администратора. У CCleaner и BleachBit другой, более широкий набор функций.

**Как автоматически очищать временные файлы в Windows 10/11?**
Включите в TempCleaner очистку при выключении ПК (включена по умолчанию) или по расписанию. Регулярная проверка объёма сама ничего не удаляет.

**Можно ли освободить место на диске, не удаляя игры и личные файлы?**
Да. Папки игр, сохранения, Документы, Рабочий стол и Загрузки очистка не трогает никогда. Кэш шейдеров сбрасывается только отдельной кнопкой.

**Почему SmartScreen предупреждает о TempCleaner?**
У файла пока нет цифровой подписи и «репутации» у Microsoft. Скачивайте только из этого репозитория и сверяйте SHA-256 — [как проверить](#smartscreen-ru). Отключать SmartScreen не нужно.

## Сборка

Нужны Windows и компилятор C# из [Build Tools for Visual Studio](https://visualstudio.microsoft.com/ru/downloads/#build-tools-for-visual-studio-2022).

```powershell
git clone https://github.com/kinogrant/TempCleaner.git
cd TempCleaner
powershell -ExecutionPolicy Bypass -File build.ps1
# результат: dist\TempCleaner.exe и dist\TempCleaner.exe.sha256
```

Проверка без удаления: `TempCleaner.exe --dry-run` пишет `dry-run.txt` рядом с exe.

## Отзывы, автор и лицензия

Автор — **Валерий Судоргин**. [Страница программы](https://sudorgin.net/ru/catalog/tempcleaner/), [оставить отзыв](https://sudorgin.net/ru/catalog/tempcleaner/#reviews), [другие программы и плагины](https://sudorgin.net/ru/catalog/). Нашли ошибку или есть идея — [создайте issue](https://github.com/kinogrant/TempCleaner/issues/new/choose) (можно по-русски) или напишите: [Telegram @kinogrant](https://t.me/kinogrant) · [seozpru@gmail.com](mailto:seozpru@gmail.com). Об уязвимостях — см. [SECURITY.md](SECURITY.md). Изменения по версиям — в [CHANGELOG.md](CHANGELOG.md).

[MIT](LICENSE) © 2026 Валерий Судоргин: код можно использовать, менять и распространять, сохраняя уведомление с именем автора.

---

<a id="english"></a>

# 🇬🇧 TempCleaner — Free Windows 10/11 Temporary File Cleaner

<p align="center">
  A free, open-source utility (~300 KB) that frees up space on drive C: by automatically removing temporary files and caches.
</p>

- **Safe by default** — never touches personal files, games, saves, open or recently changed files.
- **Cleans by itself** — at PC shutdown, on a schedule or with one click.
- **Always visible** — the amount of junk on the taskbar and in the tray.
- **Nothing extra** — no ads, no telemetry, no admin rights.

<p align="center">
  <a href="https://github.com/kinogrant/TempCleaner/releases/latest/download/TempCleaner.exe"><b>⬇ Download TempCleaner</b></a> · <a href="https://sudorgin.net/catalog/tempcleaner/">Program page</a> · <a href="https://sudorgin.net/catalog/tempcleaner/#reviews">Leave a review</a> · <a href="#smartscreen-en">SHA-256 and SmartScreen</a> · Windows 10/11 · MIT · EN / RU / UK
</p>

<p align="center">
  <img src="docs/en/taskbar.png" alt="TempCleaner Windows 11 taskbar widget showing reclaimable space"><br><br>
  <img src="docs/en/panel-framed.png" width="340" alt="TempCleaner panel — temporary files and browser cache cleanup">
</p>

## Who it is for

- **Low space on C:** — laptops and PCs with a 128–256 GB SSD, where gigabytes of cache matter.
- **People who forget to clean up** — it does it by itself at shutdown.
- **People wary of "cleaners"** — it removes temporary files only and never touches personal files, games or saves (details below).
- **Gamers** — does nothing while a full-screen game runs and never deletes the GPU shader cache, so games don't have to rebuild shaders after a cleanup.

## How it works

1. Every 5 minutes (configurable) it **recounts** the junk. Scanning only counts, it never deletes.
2. Shows the amount and a status: 🟢 small (under 300 MB), 🟡 moderate (300 MB – 1 GB), 🟠 large (over 1 GB).
3. **Deletes** only when you decide: the "Clean up" button, at shutdown or restart (default) or on a schedule.
4. Skips files newer than 1 hour (configurable) and files that are in use.
5. After a cleanup it shows a notification with the amount; the history is in "Log" (link in the panel).

<p align="center">
  <img src="docs/en/settings-framed.png" width="860" alt="TempCleaner automatic Windows cleanup settings">
</p>

## Why use it if Windows has Storage Sense?

Storage Sense is built into Windows, and it is enough for many people. If it covers your needs, you don't need TempCleaner.

TempCleaner adds what Storage Sense lacks: cache cleanup for popular browsers (Chrome, Edge, Firefox and others), cleanup at PC shutdown, a per-category junk counter right on the taskbar and a "keep files newer than N hours" guard. All in a ~300 KB app with no admin rights.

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

<a id="smartscreen-en"></a>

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

## FAQ

**Is it safe to delete temporary files in Windows?**
Usually yes: Windows and apps recreate them. TempCleaner also skips recent and open files and never touches personal folders, games or saves. The Recycle Bin is not emptied by default.

**How is TempCleaner different from CCleaner and BleachBit?**
It is smaller and simpler: temporary files and caches only, automatically and in the background. No registry cleaning, no ads, no admin rights. CCleaner and BleachBit offer a different, broader set of features.

**How do I clean temporary files automatically in Windows 10/11?**
Turn on cleanup at PC shutdown in TempCleaner (on by default) or a schedule. The regular scan only counts and never deletes.

**Can I free up disk space without deleting games or personal files?**
Yes. Game folders, saves, Documents, Desktop and Downloads are never touched. The shader cache is reset only with a separate button.

**Why does Windows SmartScreen warn about TempCleaner?**
The file is not code-signed yet and has no reputation with Microsoft. Download it only from this repository and compare the SHA-256 — [how to check](#smartscreen-en). There is no need to turn SmartScreen off.

## Build

Requires Windows and the C# compiler from [Build Tools for Visual Studio](https://visualstudio.microsoft.com/downloads/#build-tools-for-visual-studio-2022).

```powershell
git clone https://github.com/kinogrant/TempCleaner.git
cd TempCleaner
powershell -ExecutionPolicy Bypass -File build.ps1
# result: dist\TempCleaner.exe and dist\TempCleaner.exe.sha256
```

Self-check without deleting anything: `TempCleaner.exe --dry-run` writes `dry-run.txt` next to the exe.

## Feedback, author and license

**Roadmap:** macOS version (menu bar app) — in development, not released yet: signing needs a paid Apple Developer license. / Версия для macOS — в разработке, для подписи нужна платная лицензия Apple Developer.

Made by **Valerii Sudorgin**. [Program page](https://sudorgin.net/catalog/tempcleaner/), [leave a review](https://sudorgin.net/catalog/tempcleaner/#reviews), [other tools and plugins](https://sudorgin.net/catalog/). Found a bug or have an idea — [open an issue](https://github.com/kinogrant/TempCleaner/issues/new/choose) or write: [Telegram @kinogrant](https://t.me/kinogrant) · [seozpru@gmail.com](mailto:seozpru@gmail.com). Security issues — see [SECURITY.md](SECURITY.md). What changed in each version: [CHANGELOG.md](CHANGELOG.md).

[MIT](LICENSE) © 2026 Valerii Sudorgin: you may use, change and share the code; keep the copyright notice with the author's name.
