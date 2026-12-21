// TempCleaner — free tray utility for Windows 10/11.
// Watches temporary junk (temp folders, crash dumps, browser caches), shows it next to the clock
// and cleans it on demand, on a schedule or when the PC shuts down.
// Single exe, .NET Framework 4.8 (built into Windows), per-user install, no admin rights.
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using Microsoft.Win32;

[assembly: AssemblyTitle("TempCleaner")]
[assembly: AssemblyProduct("TempCleaner")]
[assembly: AssemblyDescription("Free temp files cleaner for Windows")]
[assembly: AssemblyCompany("Valerii Sudorgin")]
[assembly: AssemblyVersion("1.1.0.0")]
// Targeting 4.8 makes HTTPS use the OS defaults (TLS 1.3 / 1.2 negotiated by Windows) instead of old protocols
[assembly: System.Runtime.Versioning.TargetFramework(".NETFramework,Version=v4.8", FrameworkDisplayName = ".NET Framework 4.8")]
[assembly: AssemblyFileVersion("1.1.0.0")]

namespace TempCleaner
{
    // ---------------- localization: en / ru / uk ----------------
    static class L
    {
        public static string Lang = "en";
        static readonly Dictionary<string, string[]> T = new Dictionary<string, string[]>
        {
            ["mb"] = new[] { "MB", "МБ", "МБ" },
            ["gb"] = new[] { "GB", "ГБ", "ГБ" },
            ["junk"] = new[] { "space to reclaim", "можно освободить", "можна звільнити" },
            ["age_note"] = new[] { "Files newer than {0} are skipped", "Файлы моложе {0} пропускаются", "Файли, молодші за {0}, пропускаються" },
            ["lvl_ok"] = new[] { "Small amount", "Небольшой объём", "Невеликий обсяг" },
            ["lvl_soon"] = new[] { "Moderate amount", "Умеренный объём", "Помірний обсяг" },
            ["lvl_now"] = new[] { "Large amount — worth cleaning", "Большой объём — стоит очистить", "Великий обсяг — варто очистити" },
            ["lvl_none"] = new[] { "Nothing to clean", "Нет файлов для очистки", "Немає файлів для очищення" },
            ["t_temp"] = new[] { "User temporary files", "Временные файлы пользователя", "Тимчасові файли користувача" },
            ["t_wintemp"] = new[] { "Windows temporary files", "Временные файлы Windows", "Тимчасові файли Windows" },
            ["t_browser"] = new[] { "Browser cache", "Кэш браузеров", "Кеш браузерів" },
            ["t_dumps"] = new[] { "Application crash dumps", "Дампы сбоев программ", "Дампи збоїв програм" },
            ["t_inet"] = new[] { "Windows internet cache", "Системный интернет-кэш", "Системний інтернет-кеш" },
            ["t_wer"] = new[] { "Windows error reports", "Отчёты об ошибках Windows", "Звіти про помилки Windows" },
            ["t_bin"] = new[] { "Recycle Bin", "Корзина", "Кошик" },
            ["disk"] = new[] { "Drive C: {0} GB free of {1} GB", "Диск C: свободно {0} ГБ из {1} ГБ", "Диск C: вільно {0} ГБ з {1} ГБ" },
            ["clean"] = new[] { "Clean up", "Очистить", "Очистити" },
            ["cleaning"] = new[] { "Cleaning…", "Чищу…", "Чищу…" },
            ["done"] = new[] { "Done: −{0}", "Готово: −{0}", "Готово: −{0}" },
            ["done_none"] = new[] { "Done — nothing to remove", "Готово — удалять нечего", "Готово — видаляти нічого" },
            ["last"] = new[] { "Cleaned {0}: −{1}", "Очищено {0}: −{1}", "Очищено {0}: −{1}" },
            ["never"] = new[] { "No cleanups yet", "Очистки ещё не было", "Очищень ще не було" },
            ["tip"] = new[] { "TempCleaner: {0} of junk — {1}", "TempCleaner: мусора {0} — {1}", "TempCleaner: сміття {0} — {1}" },
            ["m_open"] = new[] { "Open", "Открыть", "Відкрити" },
            ["m_clean"] = new[] { "Clean up now", "Очистить сейчас", "Очистити зараз" },
            ["m_settings"] = new[] { "Settings", "Настройки", "Налаштування" },
            ["m_log"] = new[] { "Log", "Журнал", "Журнал" },
            ["m_exit"] = new[] { "Exit", "Выход", "Вихід" },
            ["set_title"] = new[] { "TempCleaner — settings", "TempCleaner — настройки", "TempCleaner — налаштування" },
            ["setup_title"] = new[] { "TempCleaner — setup", "TempCleaner — установка", "TempCleaner — встановлення" },
            ["setup_hint"] = new[] { "Frees up disk space by removing temporary files and caches.", "Освобождает место на диске: удаляет временные файлы и кэш.", "Звільняє місце на диску: видаляє тимчасові файли та кеш." },
            ["safe_line"] = new[] { "✓ Never touches personal files, games or saves · no ads, no telemetry · no admin rights", "✓ Личные файлы, игры и сохранения не трогает · без рекламы и телеметрии · без прав администратора", "✓ Особисті файли, ігри та збереження не чіпає · без реклами й телеметрії · без прав адміністратора" },
            ["s_lang"] = new[] { "Language", "Язык", "Мова" },
            ["s_auto"] = new[] { "Auto", "Авто", "Авто" },
            ["set_head"] = new[] { "Settings", "Настройки", "Налаштування" },
            ["setup_head"] = new[] { "Setup", "Установка", "Встановлення" },
            ["s_about"] = new[] { "About", "О программе", "Про програму" },
            ["about_line"] = new[] { "TempCleaner {0} · by Valerii Sudorgin", "TempCleaner {0} · автор Валерий Судоргин", "TempCleaner {0} · автор Валерій Судоргін" },
            ["thanks"] = new[] { "TempCleaner is installed", "TempCleaner установлен", "TempCleaner встановлено" },
            ["thanks_bg"] = new[] { "It runs in the background and tracks temporary files.", "Работает в фоне и следит за объёмом временных файлов.", "Працює у фоні й стежить за обсягом тимчасових файлів." },
            ["thanks_where"] = new[] { "The icon is next to the clock, the widget is on the taskbar. Click the icon to open the panel.", "Значок — рядом с часами, виджет — на панели задач. Нажмите на значок, чтобы открыть панель.", "Значок — поруч із годинником, віджет — на панелі завдань. Натисніть на значок, щоб відкрити панель." },
            ["thanks_where_nobar"] = new[] { "The icon is next to the clock. Click it to open the panel.", "Значок — рядом с часами. Нажмите на него, чтобы открыть панель.", "Значок — поруч із годинником. Натисніть на нього, щоб відкрити панель." },
            ["thanks_ok"] = new[] { "Open TempCleaner", "Открыть TempCleaner", "Відкрити TempCleaner" },
            ["l_bug"] = new[] { "Report a bug", "Сообщить об ошибке", "Повідомити про помилку" },
            ["m_about"] = new[] { "About", "О программе", "Про програму" },
            ["copyright"] = new[] { "© 2026 Valerii Sudorgin. MIT license: you may use and change the code, keep the author's name.", "© 2026 Валерий Судоргин. Лицензия MIT: код можно использовать и менять, сохраняя имя автора.", "© 2026 Валерій Судоргін. Ліцензія MIT: код можна використовувати і змінювати, зберігаючи ім'я автора." },
            ["contact"] = new[] { "Ideas, bugs, custom features — write to me:", "Идеи, ошибки, доработки — пишите:", "Ідеї, помилки, доопрацювання — пишіть:" },
            ["s_updates"] = new[] { "Updates", "Обновления", "Оновлення" },
            ["s_upd_auto"] = new[] { "Check for updates automatically", "Проверять обновления автоматически", "Перевіряти оновлення автоматично" },
            ["upd_check"] = new[] { "Check now", "Проверить сейчас", "Перевірити зараз" },
            ["upd_checking"] = new[] { "Checking…", "Проверяю…", "Перевіряю…" },
            ["upd_latest"] = new[] { "You have the latest version {0}", "У вас последняя версия {0}", "У вас остання версія {0}" },
            ["upd_fail"] = new[] { "Could not reach GitHub", "Не удалось связаться с GitHub", "Не вдалося зв'язатися з GitHub" },
            ["upd_avail"] = new[] { "Update {0} available", "Доступно обновление {0}", "Доступне оновлення {0}" },
            ["upd_install"] = new[] { "Update to {0}", "Обновить до {0}", "Оновити до {0}" },
            ["upd_loading"] = new[] { "Downloading {0}…", "Скачиваю {0}…", "Завантажую {0}…" },
            ["changes"] = new[] { "Release notes", "История версий", "Історія версій" },
            ["s_cs2"] = new[] { "Counter-Strike 2", "Counter-Strike 2", "Counter-Strike 2" },
            ["cs2_hint"] = new[] { "Stutters after a CS2 update? Reset the shader cache by hand — auto-cleanup never touches it. Games rebuild shaders once.", "Фризы после обновления CS2? Сбросьте кэш шейдеров вручную — автоочистка его не трогает. Игры один раз соберут шейдеры заново.", "Фризи після оновлення CS2? Скиньте кеш шейдерів вручну — автоочищення його не чіпає. Ігри один раз зберуть шейдери заново." },
            ["cs2_remind"] = new[] { "Remind me after each CS2 update", "Напоминать после обновления CS2", "Нагадувати після оновлення CS2" },
            ["upd_short"] = new[] { "Update {0} — click", "Обновление {0} — нажмите", "Оновлення {0} — натисніть" },
            ["cs2_short"] = new[] { "CS2 updated — reset shaders", "CS2 обновилась — сбросьте шейдеры", "CS2 оновилася — скиньте шейдери" },
            ["cs2_remind_short"] = new[] { "Update reminders", "Напоминать", "Нагадувати" },
            ["cs2_reset"] = new[] { "Reset shader cache", "Сбросить кэш шейдеров", "Скинути кеш шейдерів" },
            ["cs2_updated"] = new[] { "CS2 updated — reset shader cache", "CS2 обновилась — сбросить кэш шейдеров", "CS2 оновилася — скинути кеш шейдерів" },
            ["cs2_running"] = new[] { "Close Counter-Strike 2 first, then reset the cache.", "Сначала закройте Counter-Strike 2, потом сбросьте кэш.", "Спочатку закрийте Counter-Strike 2, потім скиньте кеш." },
            ["cs2_confirm"] = new[] { "Reset the GPU shader cache (NVIDIA/AMD)?\n\nThe cache is shared by all games: on the next start each game will spend some time rebuilding shaders (heavy games — up to 10–20 minutes).", "Сбросить кэш шейдеров видеокарты (NVIDIA/AMD)?\n\nКэш общий для всех игр: при следующем запуске каждая игра потратит время на сборку шейдеров (тяжёлые игры — до 10–20 минут).", "Скинути кеш шейдерів відеокарти (NVIDIA/AMD)?\n\nКеш спільний для всіх ігор: під час наступного запуску кожна гра витратить час на збирання шейдерів (важкі ігри — до 10–20 хвилин)." },
            ["cs2_done"] = new[] { "Shader cache reset: {0} files, {1}. Start CS2 — the first match may load a bit longer.", "Кэш шейдеров сброшен: файлов {0}, {1}. Запустите CS2 — первый матч может загружаться чуть дольше.", "Кеш шейдерів скинуто: файлів {0}, {1}. Запустіть CS2 — перший матч може завантажуватися трохи довше." },
            ["s_apps"] = new[] { "Discord", "Discord", "Discord" },
            ["app_discord"] = new[] { "Hardware acceleration: Discord uses the GPU and loads the CPU less. Changes one setting — you can undo it.", "Аппаратное ускорение: Discord использует видеокарту и меньше грузит процессор. Меняется одна настройка — её можно вернуть.", "Апаратне прискорення: Discord використовує відеокарту й менше вантажить процесор. Змінюється одне налаштування — його можна повернути." },
            ["app_fix"] = new[] { "Turn on acceleration", "Включить ускорение", "Увімкнути прискорення" },
            ["app_done"] = new[] { "Already enabled", "Уже включено", "Уже ввімкнено" },
            ["app_undo"] = new[] { "Undo", "Вернуть как было", "Повернути як було" },
            ["app_close_discord"] = new[] { "Close Discord first (also in the tray), then click again.", "Сначала закройте Discord (и в трее), потом нажмите снова.", "Спочатку закрийте Discord (і в треї), потім натисніть знову." },
            ["app_fail"] = new[] { "Could not change Discord settings.", "Не удалось изменить настройки Discord.", "Не вдалося змінити налаштування Discord." },
            ["s_check"] = new[] { "Scan", "Проверка", "Перевірка" },
            ["s_check_every"] = new[] { "Scan every", "Пересчитывать объём каждые", "Перераховувати обсяг кожні" },
            ["s_check_note"] = new[] { "Scanning does not delete files", "Проверка только считает, ничего не удаляет", "Перевірка лише рахує, нічого не видаляє" },
            ["s_age"] = new[] { "Keep files newer than", "Не удалять файлы моложе", "Не видаляти файли, молодші за" },
            ["s_when"] = new[] { "Automatic cleanup", "Автоматическая очистка", "Автоматичне очищення" },
            ["s_shutdown"] = new[] { "When the PC shuts down or restarts", "При выключении и перезагрузке ПК", "При вимкненні та перезавантаженні ПК" },
            ["s_schedule"] = new[] { "Run cleanup every", "Очищать каждые", "Очищати кожні" },
            ["s_schedule_on"] = new[] { "Scheduled cleanup", "Очистка по расписанию", "Очищення за розкладом" },
            ["u_min"] = new[] { "minutes", "минут", "хвилин" },
            ["u_hour"] = new[] { "hours", "часов", "годин" },
            ["u_day"] = new[] { "days", "дней", "днів" },
            ["u_min_s"] = new[] { "min", "мин", "хв" },
            ["u_hour_s"] = new[] { "h", "ч", "год" },
            ["u_day_s"] = new[] { "d", "дн.", "дн." },
            ["s_what"] = new[] { "What to clean", "Что чистить", "Що чистити" },
            ["s_view"] = new[] { "Interface and startup", "Интерфейс и запуск", "Інтерфейс і запуск" },
            ["s_bar"] = new[] { "Show widget on the taskbar", "Показывать виджет на панели задач", "Показувати віджет на панелі завдань" },
            ["s_popup"] = new[] { "Open the panel by clicking the icon", "Открывать панель по клику на значок", "Відкривати панель кліком по значку" },
            ["s_notify"] = new[] { "Notify after cleanup", "Уведомлять после очистки", "Сповіщати після очистки" },
            ["s_autostart"] = new[] { "Start with Windows", "Запускать вместе с Windows", "Запускати разом з Windows" },
            ["save"] = new[] { "Save", "Сохранить", "Зберегти" },
            ["install"] = new[] { "Install", "Установить", "Встановити" },
            ["cancel"] = new[] { "Cancel", "Отмена", "Скасувати" },
            ["installed"] = new[] { "TempCleaner is installed. Its icon is next to the clock.", "TempCleaner установлен. Значок — рядом с часами.", "TempCleaner встановлено. Значок — поруч із годинником." },
            ["uninstall_q"] = new[] { "Remove TempCleaner from this PC?", "Удалить TempCleaner с этого ПК?", "Видалити TempCleaner з цього ПК?" },
            ["uninstalled"] = new[] { "TempCleaner has been removed.", "TempCleaner удалён.", "TempCleaner видалено." },
            ["cleaned"] = new[] { "Removed {0} files, {1}", "Удалено файлов: {0}, {1}", "Видалено файлів: {0}, {1}" },
        };

        public static string S(string key, params object[] a)
        {
            string[] v;
            if (!T.TryGetValue(key, out v)) return key;
            string s = v[Lang == "ru" ? 1 : Lang == "uk" ? 2 : 0];
            return a.Length > 0 ? string.Format(s, a) : s;
        }

        public static string Detect()
        {
            string c = CultureInfo.CurrentUICulture.TwoLetterISOLanguageName;
            return c == "ru" || c == "uk" ? c : "en";
        }

        public static void Apply(Settings s) { Lang = s.Lang == "auto" ? Detect() : s.Lang; }

        public static string Size(long bytes)
        {
            double mb = bytes / 1048576.0;
            return mb >= 1024 ? (mb / 1024).ToString("0.0") + " " + S("gb") : Math.Round(mb) + " " + S("mb");
        }

        // 90 -> "1.5 h"-like text using the largest whole unit
        public static string Span(int minutes)
        {
            if (minutes >= 1440 && minutes % 1440 == 0) return minutes / 1440 + " " + S("u_day_s");
            if (minutes >= 60 && minutes % 60 == 0) return minutes / 60 + " " + S("u_hour_s");
            return minutes + " " + S("u_min_s");
        }
    }

    // ---------------- settings (%LOCALAPPDATA%\TempCleaner\settings.ini) ----------------
    class Settings
    {
        public string Lang = "auto";
        public int CheckMinutes = 5;          // how often to recount junk
        public int MinAgeMinutes = 60;        // files newer than this are never counted or deleted
        public bool OnShutdown = true;
        public bool ScheduleOn = false;
        public int ScheduleMinutes = 1440;    // automatic cleanup period
        public bool TTemp = true, TWinTemp = true, TBrowser = true, TDumps = true, TInet = true, TWer = true, TBin = false;
        public bool TaskbarWidget = true, Popup = true, Notify = true, Autostart = true;
        public bool CheckUpdates = true;          // once a day: asks github.com for the latest release, sends nothing else
        public bool Cs2Remind = true;             // suggest a shader cache reset after each CS2 update
        public string Cs2Build = "";              // last CS2 build id we have seen
        public bool Cs2Pending = false;           // CS2 was updated and the cache was not reset yet
        public DateTime LastClean = DateTime.MinValue;

        public static readonly string Dir = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "TempCleaner");
        static string FilePath { get { return Path.Combine(Dir, "settings.ini"); } }

        public static Settings Load()
        {
            var s = new Settings();
            if (!File.Exists(FilePath)) return s;
            foreach (string line in File.ReadAllLines(FilePath))
            {
                int i = line.IndexOf('=');
                if (i <= 0) continue;
                FieldInfo f = typeof(Settings).GetField(line.Substring(0, i).Trim());
                if (f == null) continue;
                string v = line.Substring(i + 1).Trim();
                try
                {
                    if (f.FieldType == typeof(bool)) f.SetValue(s, v == "1" || v.ToLower() == "true");
                    else if (f.FieldType == typeof(int)) f.SetValue(s, int.Parse(v, CultureInfo.InvariantCulture));
                    else if (f.FieldType == typeof(DateTime)) f.SetValue(s, DateTime.Parse(v, CultureInfo.InvariantCulture));
                    else f.SetValue(s, v);
                }
                catch { /* bad value -> default stays */ }
            }
            s.CheckMinutes = Math.Max(1, s.CheckMinutes);
            s.MinAgeMinutes = Math.Max(0, s.MinAgeMinutes);
            s.ScheduleMinutes = Math.Max(10, s.ScheduleMinutes);
            return s;
        }

        public void Save()
        {
            Directory.CreateDirectory(Dir);
            var lines = typeof(Settings).GetFields(BindingFlags.Public | BindingFlags.Instance).Select(f =>
            {
                object v = f.GetValue(this);
                string t = v is bool ? ((bool)v ? "1" : "0") : v is DateTime ? ((DateTime)v).ToString("s", CultureInfo.InvariantCulture) : Convert.ToString(v, CultureInfo.InvariantCulture);
                return f.Name + "=" + t;
            });
            File.WriteAllLines(FilePath, lines);
        }
    }

    // ---------------- cleaning ----------------
    class Target
    {
        public string Key;
        public List<string> Paths = new List<string>();
        public string[] Keep = new string[0];
        public bool Shared;   // folder used by all users: delete only files owned by the current user
        public Func<Settings, bool> On;
    }

    class CleanResult { public int Files; public long Bytes; }

    static class Cleaner
    {
        static readonly object Gate = new object();
        public static string LogFile { get { return Path.Combine(Settings.Dir, "log.txt"); } }
        public static void OpenLog() { if (File.Exists(LogFile)) Process.Start("notepad.exe", "\"" + LogFile + "\""); }

        static IEnumerable<string> Dirs(string path) { try { return Directory.Exists(path) ? Directory.GetDirectories(path) : new string[0]; } catch { return new string[0]; } }

        // Cache folders only: cookies, passwords, history and tabs stay untouched
        static List<string> BrowserCaches(string la, string ra)
        {
            var r = new List<string>();
            string[] chromium =
            {
                @"Google\Chrome\User Data", @"Microsoft\Edge\User Data", @"Yandex\YandexBrowser\User Data",
                @"BraveSoftware\Brave-Browser\User Data", @"Vivaldi\User Data",
            };
            string[] cacheDirs = { "Cache", "Code Cache", "GPUCache", "Service Worker\\CacheStorage" };
            foreach (string c in chromium)
                foreach (string profile in Dirs(Path.Combine(la, c)))
                    foreach (string cd in cacheDirs) r.Add(Path.Combine(profile, cd));
            foreach (string opera in new[] { @"Opera Software\Opera Stable", @"Opera Software\Opera GX Stable" })
                foreach (string cd in cacheDirs) { r.Add(Path.Combine(la, opera, cd)); r.Add(Path.Combine(ra, opera, cd)); }
            foreach (string profile in Dirs(Path.Combine(la, @"Mozilla\Firefox\Profiles"))) r.Add(Path.Combine(profile, "cache2"));
            return r;
        }

        public static List<Target> Targets()
        {
            string la = Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData);
            string ra = Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData);
            string win = Environment.GetFolderPath(Environment.SpecialFolder.Windows);
            string pd = Environment.GetFolderPath(Environment.SpecialFolder.CommonApplicationData);
            var browser = new Target { Key = "t_browser", On = s => s.TBrowser };
            browser.Paths.AddRange(BrowserCaches(la, ra));
            return new List<Target>
            {
                // "claude" = temp folder of Claude Code sessions; kept to avoid breaking running tools
                new Target { Key = "t_temp", Paths = { Path.GetTempPath() }, Keep = new[] { "claude" }, On = s => s.TTemp },
                new Target { Key = "t_wintemp", Paths = { Path.Combine(win, "Temp") }, Shared = true, On = s => s.TWinTemp },
                browser,
                new Target { Key = "t_dumps", Paths = { Path.Combine(la, "CrashDumps") }, On = s => s.TDumps },
                new Target { Key = "t_inet", Paths = { Path.Combine(la, @"Microsoft\Windows\INetCache") }, On = s => s.TInet },
                new Target { Key = "t_wer", Paths = { Path.Combine(pd, @"Microsoft\Windows\WER\ReportArchive") }, Shared = true, On = s => s.TWer },
            };
            // GPU shader caches (NVIDIA DXCache, D3DSCache) are deliberately NOT cleaned: games would recompile shaders.
        }

        // Files under a folder older than cut, skipping folders we cannot read and junctions
        static IEnumerable<FileInfo> Files(string root, string[] keep, DateTime cut)
        {
            if (!Directory.Exists(root)) yield break;
            var stack = new Stack<DirectoryInfo>();
            stack.Push(new DirectoryInfo(root));
            bool top = true;
            while (stack.Count > 0)
            {
                DirectoryInfo d = stack.Pop();
                FileSystemInfo[] items;
                try { items = d.GetFileSystemInfos(); } catch { continue; }
                foreach (var e in items)
                {
                    if (top && keep.Contains(e.Name, StringComparer.OrdinalIgnoreCase)) continue;
                    var sub = e as DirectoryInfo;
                    if (sub != null) { if ((sub.Attributes & FileAttributes.ReparsePoint) == 0) stack.Push(sub); }
                    else if (e.LastWriteTime < cut) yield return (FileInfo)e;
                }
                top = false;
            }
        }

        // shellapi.h packs this struct to 1 byte only in 32-bit builds; a 64-bit process needs natural alignment (cbSize 24),
        // otherwise Windows answers E_INVALIDARG and the Recycle Bin looks empty
        [StructLayout(LayoutKind.Sequential, Pack = 1)]
        struct SHQUERYRBINFO32 { public int cbSize; public long i64Size; public long i64NumItems; }
        [StructLayout(LayoutKind.Sequential)]
        struct SHQUERYRBINFO64 { public int cbSize; public long i64Size; public long i64NumItems; }
        [DllImport("shell32.dll", CharSet = CharSet.Unicode, EntryPoint = "SHQueryRecycleBinW")] static extern int SHQueryRecycleBin32(string root, ref SHQUERYRBINFO32 info);
        [DllImport("shell32.dll", CharSet = CharSet.Unicode, EntryPoint = "SHQueryRecycleBinW")] static extern int SHQueryRecycleBin64(string root, ref SHQUERYRBINFO64 info);
        [DllImport("shell32.dll", CharSet = CharSet.Unicode)] static extern int SHEmptyRecycleBin(IntPtr hwnd, string root, uint flags);

        static long RecycleBinBytes()
        {
            if (IntPtr.Size == 8)
            {
                var i = new SHQUERYRBINFO64 { cbSize = Marshal.SizeOf(typeof(SHQUERYRBINFO64)) };
                return SHQueryRecycleBin64(null, ref i) == 0 ? i.i64Size : 0;
            }
            var j = new SHQUERYRBINFO32 { cbSize = Marshal.SizeOf(typeof(SHQUERYRBINFO32)) };
            return SHQueryRecycleBin32(null, ref j) == 0 ? j.i64Size : 0;
        }

        // Bytes per enabled category (+ recycle bin last)
        // Category names are known before the scan: the panel shows them at once and only the sizes are placeholders
        public static List<string> Keys(Settings s)
        {
            var k = Targets().Where(t => t.On(s)).Select(t => t.Key).ToList();
            if (s.TBin) k.Add("t_bin");
            return k;
        }

        public static List<KeyValuePair<string, long>> Report(Settings s)
        {
            DateTime cut = DateTime.Now.AddMinutes(-s.MinAgeMinutes);
            var r = new List<KeyValuePair<string, long>>();
            foreach (var t in Targets())
            {
                if (!t.On(s)) continue;
                long sum = 0;
                foreach (string p in t.Paths)
                    foreach (var f in Files(p, t.Keep, cut)) { try { if (!IsProtected(f.FullName) && (!t.Shared || OwnedByMe(f.FullName))) sum += f.Length; } catch { } } // count only what Clean() may delete
                r.Add(new KeyValuePair<string, long>(t.Key, sum));
            }
            if (s.TBin) r.Add(new KeyValuePair<string, long>("t_bin", RecycleBinBytes()));
            return r;
        }

        public static CleanResult Clean(Settings s, string why)
        {
            lock (Gate)
            {
                var res = new CleanResult();
                DateTime cut = DateTime.Now.AddMinutes(-s.MinAgeMinutes);
                foreach (var t in Targets())
                {
                    if (!t.On(s)) continue;
                    foreach (string p in t.Paths)
                    {
                        foreach (var f in Files(p, t.Keep, cut).ToList())
                        {
                            try
                            {
                                if (!SafeToDelete(f, p, t.Shared)) continue;
                                long len = f.Length;
                                if ((f.Attributes & FileAttributes.ReadOnly) != 0) f.Attributes = FileAttributes.Normal;
                                f.Delete();
                                res.Files++; res.Bytes += len;
                            }
                            catch { /* file in use or no access: skip */ }
                        }
                        RemoveEmptyDirs(p, t.Keep);
                    }
                }
                if (s.TBin)
                {
                    long b = RecycleBinBytes();
                    if (b > 0 && SHEmptyRecycleBin(IntPtr.Zero, null, 0x1 | 0x2 | 0x4) == 0) res.Bytes += b; // no confirm, no progress, no sound
                }
                s.LastClean = DateTime.Now;
                try { s.Save(); } catch { }
                Log(why + " | " + res.Files + " files | " + Math.Round(res.Bytes / 1048576.0) + " MB");
                return res;
            }
        }

        static readonly System.Security.Principal.SecurityIdentifier Me = System.Security.Principal.WindowsIdentity.GetCurrent().User;

        // Re-checked right before deleting: the file is still under root, no folder on the way was swapped
        // for a junction/symlink, and in shared folders the file belongs to the current user.
        // Hard deny-list, checked on every delete whatever the targets say: shader caches, games, saves.
        // A future bug in Targets() must never be able to wipe these.
        static readonly string[] Never =
        {
            @"\NVIDIA\DXCache\", @"\NVIDIA\GLCache\", @"\NVIDIA Corporation\", @"\D3DSCache\", @"\AMD\DxCache\", @"\AMD\DxcCache\",
            @"\AMD\VkCache\", @"\AMD\GLCache\", @"\Intel\ShaderCache\", @"\steamapps\", @"\Steam\", @"\Epic Games\", @"\GOG Galaxy\",
            @"\Saved Games\", @"\My Games\", @"\SaveGames\", @"\Documents\", @"\Desktop\", @"\Downloads\", @"\OneDrive\",
        };

        public static bool IsProtected(string fullPath)
        {
            string p = fullPath.Replace('/', '\\') + "\\";
            return Never.Any(n => p.IndexOf(n, StringComparison.OrdinalIgnoreCase) >= 0)
                || p.IndexOf(@"\ShaderCache", StringComparison.OrdinalIgnoreCase) >= 0
                || p.IndexOf(@"\shadercache\", StringComparison.OrdinalIgnoreCase) >= 0;
        }

        static bool SafeToDelete(FileInfo f, string root, bool shared)
        {
            string full = Path.GetFullPath(f.FullName), r = Path.GetFullPath(root).TrimEnd('\\') + "\\";
            if (!full.StartsWith(r, StringComparison.OrdinalIgnoreCase)) return false;
            if (IsProtected(full)) return false;
            f.Refresh();
            if (!f.Exists || (f.Attributes & FileAttributes.ReparsePoint) != 0) return false;
            for (var d = f.Directory; d != null && d.FullName.Length >= r.Length - 1; d = d.Parent)
                if ((d.Attributes & FileAttributes.ReparsePoint) != 0) return false;
            return !shared || OwnedByMe(full);
        }

        static bool OwnedByMe(string path)
        {
            var owner = File.GetAccessControl(path).GetOwner(typeof(System.Security.Principal.SecurityIdentifier));
            return owner != null && owner.Equals(Me);
        }

        // Removes empty subfolders; the root folder itself always stays
        static void RemoveEmptyDirs(string root, string[] keep)
        {
            foreach (string d in Dirs(root))
            {
                if (keep.Contains(Path.GetFileName(d), StringComparer.OrdinalIgnoreCase)) continue;
                try
                {
                    if ((File.GetAttributes(d) & FileAttributes.ReparsePoint) != 0) continue;
                    foreach (string sub in Directory.GetDirectories(d, "*", SearchOption.AllDirectories).OrderByDescending(x => x.Length))
                        if (!Directory.EnumerateFileSystemEntries(sub).Any()) Directory.Delete(sub);
                    if (!Directory.EnumerateFileSystemEntries(d).Any()) Directory.Delete(d);
                }
                catch { }
            }
        }

        public static void Log(string msg)
        {
            try
            {
                Directory.CreateDirectory(Settings.Dir);
                File.AppendAllText(LogFile, DateTime.Now.ToString("yyyy-MM-dd HH:mm") + " | " + msg.Replace("\r\n", " / ").Replace("\n", " / ") + Environment.NewLine);
            }
            catch { }
        }

        public static string LastLine()
        {
            try
            {
                var l = File.ReadAllLines(LogFile).LastOrDefault(x => x.Contains("| manual |") || x.Contains("| shutdown |") || x.Contains("| schedule |"));
                if (l == null) return L.S("never");
                var p = l.Split(new[] { " | " }, StringSplitOptions.None);
                DateTime when; string date = DateTime.TryParse(p[0], out when) ? when.ToString("dd.MM HH:mm") : p[0];
                long mb; string size = long.TryParse(p[3].Replace("MB", "").Trim(), out mb) ? L.Size(mb * 1048576) : p[3].Replace("MB", L.S("mb"));
                return L.S("last", date, size);
            }
            catch { return L.S("never"); }
        }
    }

    // ---------------- Counter-Strike 2: shader cache reset after game updates ----------------
    static class Cs2
    {
        // Steam library that has CS2 (appid 730) and its current build id, or null when CS2 is not installed
        public static string BuildId()
        {
            try
            {
                string steam;
                using (var k = Registry.CurrentUser.OpenSubKey(@"Software\Valve\Steam")) steam = k == null ? null : k.GetValue("SteamPath") as string;
                if (steam == null) return null;
                var libs = new List<string> { steam.Replace('/', '\\') };
                string vdf = Path.Combine(libs[0], @"steamapps\libraryfolders.vdf");
                if (File.Exists(vdf))
                    foreach (System.Text.RegularExpressions.Match m in System.Text.RegularExpressions.Regex.Matches(File.ReadAllText(vdf), "\"path\"\\s+\"([^\"]+)\""))
                        libs.Add(m.Groups[1].Value.Replace(@"\\", @"\"));
                foreach (string lib in libs)
                {
                    string acf = Path.Combine(lib, @"steamapps\appmanifest_730.acf");
                    if (!File.Exists(acf)) continue;
                    var b = System.Text.RegularExpressions.Regex.Match(File.ReadAllText(acf), "\"buildid\"\\s+\"(\\d+)\"");
                    return b.Success ? b.Groups[1].Value : "0";
                }
            }
            catch { }
            return null;
        }

        public static bool Running { get { return Process.GetProcessesByName("cs2").Length > 0; } }

        // GPU driver shader caches (NVIDIA and AMD). Shared by ALL games: every game rebuilds its shaders once afterwards.
        static IEnumerable<string> CacheDirs()
        {
            string la = Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData);
            string low = Path.Combine(Path.GetDirectoryName(la), "LocalLow");
            return new[]
            {
                Path.Combine(low, @"NVIDIA\PerDriverVersion\DXCache"), Path.Combine(la, @"NVIDIA\DXCache"),
                Path.Combine(la, @"AMD\DxCache"), Path.Combine(la, @"AMD\DxcCache"),
            };
        }

        // Explicit user action only (button + confirmation); never part of automatic cleanup
        public static CleanResult ResetShaderCache()
        {
            var res = new CleanResult();
            foreach (string dir in CacheDirs())
            {
                if (!Directory.Exists(dir) || (File.GetAttributes(dir) & FileAttributes.ReparsePoint) != 0) continue;
                foreach (string f in Directory.EnumerateFiles(dir, "*", SearchOption.TopDirectoryOnly))
                {
                    try
                    {
                        var fi = new FileInfo(f);
                        if ((fi.Attributes & FileAttributes.ReparsePoint) != 0) continue;
                        long len = fi.Length; fi.Delete(); res.Files++; res.Bytes += len;
                    }
                    catch { /* in use: skipped */ }
                }
            }
            Cleaner.Log("cs2-shaders | " + res.Files + " files | " + Math.Round(res.Bytes / 1048576.0) + " MB");
            return res;
        }

        // Shared flow for the panel link and the Settings button
        public static void ResetWithConfirm(IWin32Window owner, Settings s)
        {
            if (Running) { MessageBox.Show(owner, L.S("cs2_running"), "TempCleaner", MessageBoxButtons.OK, MessageBoxIcon.Information); return; }
            if (MessageBox.Show(owner, L.S("cs2_confirm"), "TempCleaner", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;
            var r = ResetShaderCache();
            s.Cs2Build = BuildId() ?? s.Cs2Build; s.Cs2Pending = false;
            try { s.Save(); } catch { }
            MessageBox.Show(owner, L.S("cs2_done", r.Files, L.Size(r.Bytes)), "TempCleaner", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
    }

    // ---------------- staying out of the way of games ----------------
    static class Quiet
    {
        [DllImport("kernel32.dll")] static extern IntPtr GetCurrentThread();
        [DllImport("kernel32.dll")] static extern bool SetThreadPriority(IntPtr t, int p);
        const int BackgroundBegin = 0x00010000, BackgroundEnd = 0x00020000;

        // Runs work in Windows background mode: lowest CPU and disk I/O priority, so games always go first
        public static T Run<T>(Func<T> work)
        {
            bool on = SetThreadPriority(GetCurrentThread(), BackgroundBegin);
            try { return work(); }
            finally { if (on) SetThreadPriority(GetCurrentThread(), BackgroundEnd); }
        }
    }

    // ---------------- app tweaks: Discord ----------------
    static class Apps
    {
        // Discord, Discord PTB, Discord Canary keep their desktop settings in %APPDATA%\<name>\settings.json
        public static List<string> DiscordSettingsFiles()
        {
            string ra = Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData);
            return new[] { "discord", "discordptb", "discordcanary" }.Select(n => Path.Combine(ra, n, "settings.json")).Where(File.Exists).ToList();
        }

        static readonly System.Text.RegularExpressions.Regex HwAccel = new System.Text.RegularExpressions.Regex("\"enableHardwareAcceleration\"\\s*:\\s*(true|false)");

        // true = all found Discord installs already draw with the GPU
        public static bool DiscordOptimized()
        {
            return DiscordSettingsFiles().All(f => { var m = HwAccel.Match(File.ReadAllText(f)); return !m.Success || m.Groups[1].Value == "true"; });
        }

        public static bool DiscordRunning { get { return new[] { "Discord", "DiscordPTB", "DiscordCanary" }.Any(n => Process.GetProcessesByName(n).Length > 0); } }

        // true = we turned acceleration on earlier (our backup is still there), so "Undo" can turn it off again
        public static bool DiscordChangedByUs() { return DiscordSettingsFiles().Any(f => File.Exists(f + ".bak")); }

        // Hardware acceleration on: Discord renders with the video card instead of loading the CPU (matters on gaming PCs).
        // on = false undoes our change: only the files we changed (they have our .bak) get the key back to false.
        public static int SetDiscordAcceleration(bool on)
        {
            int changed = 0;
            foreach (string f in DiscordSettingsFiles())
            {
                string t = File.ReadAllText(f);
                var m = HwAccel.Match(t);
                if (!m.Success) continue;
                if (on && m.Groups[1].Value == "true") continue;
                if (!on && !File.Exists(f + ".bak")) continue;
                if (on) File.Copy(f, f + ".bak", true);               // the user's original settings stay next to it
                File.WriteAllText(f, HwAccel.Replace(t, "\"enableHardwareAcceleration\": " + (on ? "true" : "false"), 1), new System.Text.UTF8Encoding(false));
                if (!on) File.Delete(f + ".bak");
                changed++;
            }
            if (changed > 0) Cleaner.Log("discord-hwaccel " + (on ? "on" : "undo") + " | " + changed + " files");
            return changed;
        }
    }

    // ---------------- updates from GitHub Releases ----------------
    class UpdateInfo { public string Version, Url, ShaUrl; }

    static class Updater
    {
        public const string Repo = "kinogrant/TempCleaner";

        // Latest release with a TempCleaner.exe asset, or null (offline, rate limit, no release)
        public static UpdateInfo Latest()
        {
            try
            {
                var req = (System.Net.HttpWebRequest)System.Net.WebRequest.Create("https://api.github.com/repos/" + Repo + "/releases/latest");
                req.UserAgent = "TempCleaner/" + Program.Version; req.Accept = "application/vnd.github+json"; req.Timeout = 15000;
                string json;
                using (var resp = req.GetResponse()) using (var r = new StreamReader(resp.GetResponseStream())) json = r.ReadToEnd();
                var tag = System.Text.RegularExpressions.Regex.Match(json, "\"tag_name\"\\s*:\\s*\"v?([0-9.]+)\"").Groups[1].Value;
                // only assets of this repository's releases are accepted
                string prefix = System.Text.RegularExpressions.Regex.Escape("https://github.com/" + Repo + "/releases/download/");
                var url = System.Text.RegularExpressions.Regex.Match(json, "\"browser_download_url\"\\s*:\\s*\"(" + prefix + "[^\"/]+/TempCleaner\\.exe)\"").Groups[1].Value;
                var sha = System.Text.RegularExpressions.Regex.Match(json, "\"browser_download_url\"\\s*:\\s*\"(" + prefix + "[^\"/]+/TempCleaner\\.exe\\.sha256)\"").Groups[1].Value;
                if (tag.Length == 0 || url.Length == 0 || sha.Length == 0) return null;
                return new UpdateInfo { Version = tag, Url = url, ShaUrl = sha };
            }
            catch { return null; }
        }

        public static bool IsNewer(string v)
        {
            Version a, b;
            return Version.TryParse(v, out a) && Version.TryParse(Program.Version, out b) && a > b;
        }

        // Downloads the new exe into the app's own folder, checks its SHA-256 against TempCleaner.exe.sha256
        // from the same release, then runs it with --update: it installs itself over this copy and restarts
        public static void DownloadAndInstall(UpdateInfo u)
        {
            string dir = Path.Combine(Settings.Dir, "update");
            Directory.CreateDirectory(dir);
            string tmp = Path.Combine(dir, "TempCleaner-" + Guid.NewGuid().ToString("N") + ".exe");
            string expected;
            using (var wc = new System.Net.WebClient())
            {
                wc.Headers.Add("User-Agent", "TempCleaner/" + Program.Version);
                expected = wc.DownloadString(u.ShaUrl).Trim().Split(' ', '\t', '\r', '\n')[0].ToLowerInvariant();
                wc.Headers.Add("User-Agent", "TempCleaner/" + Program.Version);
                wc.DownloadFile(u.Url, tmp);
            }
            string actual;
            using (var f = new FileStream(tmp, FileMode.Open, FileAccess.Read, FileShare.Read))
            using (var h = System.Security.Cryptography.SHA256.Create())
                actual = BitConverter.ToString(h.ComputeHash(f)).Replace("-", "").ToLowerInvariant();
            if (expected.Length != 64 || actual != expected) { File.Delete(tmp); throw new IOException("checksum mismatch"); }
            Process.Start(tmp, "--update");
        }
    }

    static class Level
    {
        // green < 300 MB, yellow 300 MB – 1 GB, orange > 1 GB; red is kept for real errors, junk is not a danger
        public static Color Of(long bytes)
        {
            double mb = bytes / 1048576.0;
            return mb >= 1024 ? Color.FromArgb(240, 130, 50) : mb >= 300 ? Color.FromArgb(250, 190, 60) : Color.FromArgb(70, 200, 120);
        }
        // The dot on the tray icon and the widget is a reminder: nothing to remind about below the yellow level
        public static bool Dot(long bytes) { return bytes >= 300L * 1048576; }
        public static string Text(long bytes)
        {
            double mb = bytes / 1048576.0;
            return L.S(bytes <= 0 ? "lvl_none" : mb >= 1024 ? "lvl_now" : mb >= 300 ? "lvl_soon" : "lvl_ok");
        }
    }

    // ---------------- install / uninstall (per user, no admin) ----------------
    static class Setup
    {
        const string UninstKey = @"Software\Microsoft\Windows\CurrentVersion\Uninstall\TempCleaner";
        const string RunKey = @"Software\Microsoft\Windows\CurrentVersion\Run";
        public static readonly string Dir = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), @"Programs\TempCleaner");
        public static readonly string Exe = Path.Combine(Dir, "TempCleaner.exe");
        static string StartMenuLnk { get { return Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.Programs), "TempCleaner.lnk"); } }

        public static bool IsInstalled { get { return string.Equals(Path.GetFullPath(Application.ExecutablePath), Path.GetFullPath(Exe), StringComparison.OrdinalIgnoreCase); } }

        public static void Install(Settings s)
        {
            foreach (var p in Process.GetProcessesByName("TempCleaner"))
                if (p.Id != Process.GetCurrentProcess().Id) { try { p.Kill(); p.WaitForExit(3000); } catch { } }
            Directory.CreateDirectory(Dir);
            if (!IsInstalled) File.Copy(Application.ExecutablePath, Exe, true);
            using (var k = Registry.CurrentUser.CreateSubKey(UninstKey))
            {
                k.SetValue("DisplayName", "TempCleaner");
                k.SetValue("DisplayVersion", Program.Version);
                k.SetValue("Publisher", "Valerii Sudorgin");
                k.SetValue("DisplayIcon", Exe);
                k.SetValue("InstallLocation", Dir);
                k.SetValue("UninstallString", "\"" + Exe + "\" --uninstall");
                k.SetValue("NoModify", 1, RegistryValueKind.DWord);
                k.SetValue("NoRepair", 1, RegistryValueKind.DWord);
                k.SetValue("EstimatedSize", (int)(new FileInfo(Exe).Length / 1024), RegistryValueKind.DWord);
            }
            Shortcut(StartMenuLnk, Exe);
            ApplyAutostart(s);
            s.Save();
        }

        public static void ApplyAutostart(Settings s)
        {
            using (var k = Registry.CurrentUser.CreateSubKey(RunKey))
            {
                if (s.Autostart) k.SetValue("TempCleaner", "\"" + Exe + "\"");
                else k.DeleteValue("TempCleaner", false);
            }
        }

        public static void Uninstall()
        {
            L.Apply(Settings.Load());
            if (MessageBox.Show(L.S("uninstall_q"), "TempCleaner", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;
            foreach (var p in Process.GetProcessesByName("TempCleaner"))
                if (p.Id != Process.GetCurrentProcess().Id) { try { p.Kill(); } catch { } }
            using (var k = Registry.CurrentUser.CreateSubKey(RunKey)) k.DeleteValue("TempCleaner", false);
            Registry.CurrentUser.DeleteSubKeyTree(UninstKey, false);
            try { File.Delete(StartMenuLnk); } catch { }
            try { Directory.Delete(Settings.Dir, true); } catch { }
            MessageBox.Show(L.S("uninstalled"), "TempCleaner");
            // a running exe cannot delete itself: cmd removes the folder after we exit
            Process.Start(new ProcessStartInfo("cmd.exe", "/c timeout /t 2 /nobreak >nul & rmdir /s /q \"" + Dir + "\"") { CreateNoWindow = true, UseShellExecute = false });
        }

        static void Shortcut(string lnk, string target)
        {
            try
            {
                Type t = Type.GetTypeFromProgID("WScript.Shell");
                object sh = Activator.CreateInstance(t);
                object sc = t.InvokeMember("CreateShortcut", BindingFlags.InvokeMethod, null, sh, new object[] { lnk });
                Type st = sc.GetType();
                st.InvokeMember("TargetPath", BindingFlags.SetProperty, null, sc, new object[] { target });
                st.InvokeMember("WorkingDirectory", BindingFlags.SetProperty, null, sc, new object[] { Path.GetDirectoryName(target) });
                st.InvokeMember("IconLocation", BindingFlags.SetProperty, null, sc, new object[] { target + ",0" });
                st.InvokeMember("Save", BindingFlags.InvokeMethod, null, sc, null);
            }
            catch { }
        }
    }

    // ---------------- look & feel ----------------
    static class UI
    {
        public static readonly Color Bg = Color.FromArgb(23, 24, 28), Card = Color.FromArgb(30, 33, 38), Text = Color.FromArgb(228, 231, 235),
            Muted = Color.FromArgb(154, 160, 170), Accent = Color.FromArgb(76, 194, 255), AccentHover = Color.FromArgb(110, 207, 255), AccentDown = Color.FromArgb(52, 170, 235),
            Soft = Color.FromArgb(122, 132, 148), Sel = Color.FromArgb(58, 63, 71), // calm "on" state; bright Accent only on the main action
            Dim = Color.FromArgb(133, 141, 152), Field = Color.FromArgb(48, 52, 58), SkelA = Color.FromArgb(42, 46, 53), SkelB = Color.FromArgb(52, 57, 65); // inactive text: still at least 4.5:1 on cards and fields

        public static Font F(float size, FontStyle st = FontStyle.Regular) { return new Font("Segoe UI", size, st); }

        [DllImport("dwmapi.dll")] static extern int DwmSetWindowAttribute(IntPtr h, int a, ref int v, int s);
        public static void Dark(Form f)
        {
            f.HandleCreated += (o, e) =>
            {
                int on = 1, round = 2;
                DwmSetWindowAttribute(f.Handle, 20, ref on, 4);    // dark title bar / border
                DwmSetWindowAttribute(f.Handle, 33, ref round, 4); // Windows 11 rounded corners
            };
        }

        public const int R = 8; // one corner radius for every card, button, field and bar in the app

        public static void Round(Control c, int r)
        {
            if (c is RoundPanel || c is RoundButton) { c.Invalidate(); return; } // drawn with smooth corners
            var p = new GraphicsPath(); int w = c.Width, h = c.Height; r = Math.Min(r, Math.Min(w, h) / 2); int d = r * 2;
            p.AddArc(0, 0, d, d, 180, 90); p.AddArc(w - d - 1, 0, d, d, 270, 90);
            p.AddArc(w - d - 1, h - d - 1, d, d, 0, 90); p.AddArc(0, h - d - 1, d, d, 90, 90); p.CloseFigure();
            c.Region = new Region(p);
        }

        public static Label Label(Control parent, string text, int x, int y, int w, int h, Font f, Color c, ContentAlignment a = ContentAlignment.MiddleLeft)
        {
            var l = new Label { Text = text, Font = f, ForeColor = c, BackColor = Color.Transparent, TextAlign = a };
            l.SetBounds(x, y, w, h); parent.Controls.Add(l); return l;
        }

        public static Button Button(Control parent, string text, int x, int y, int w, int h, bool primary)
        {
            var b = new RoundButton { Text = text, FlatStyle = FlatStyle.Flat, Cursor = Cursors.Hand, Font = F(10, primary ? FontStyle.Bold : FontStyle.Regular) };
            b.FlatAppearance.BorderSize = 0;
            b.BackColor = primary ? Accent : UI.Field;
            b.ForeColor = primary ? Color.Black : Text;
            b.FlatAppearance.MouseOverBackColor = primary ? AccentHover : UI.Sel;
            b.FlatAppearance.MouseDownBackColor = primary ? AccentDown : Color.FromArgb(40, 43, 49);
            b.SetBounds(x, y, w, h); parent.Controls.Add(b); Round(b, R); return b;
        }

        static Bitmap baseIcon;
        public static Bitmap BaseIcon
        {
            get
            {
                if (baseIcon == null)
                    using (var st = Assembly.GetExecutingAssembly().GetManifestResourceStream("icon.png")) baseIcon = new Bitmap(st);
                return baseIcon;
            }
        }

        [DllImport("user32.dll")] static extern bool DestroyIcon(IntPtr h);
        // App icon; from the yellow level up also a status dot in the bottom-right corner
        public static Icon TrayIcon(long total)
        {
            using (var b = new Bitmap(32, 32))
            {
                using (var g = Graphics.FromImage(b))
                {
                    g.SmoothingMode = SmoothingMode.AntiAlias; g.InterpolationMode = InterpolationMode.HighQualityBicubic;
                    g.DrawImage(BaseIcon, 0, 0, 32, 32);
                    if (Level.Dot(total))
                    {
                        using (var dark = new SolidBrush(UI.Bg)) g.FillEllipse(dark, 17, 17, 15, 15);
                        using (var st = new SolidBrush(Level.Of(total))) g.FillEllipse(st, 19, 19, 11, 11);
                    }
                }
                IntPtr h = b.GetHicon();
                Icon ic = (Icon)Icon.FromHandle(h).Clone();
                DestroyIcon(h);
                return ic;
            }
        }
    }

    // ---------------- popup panel near the clock ----------------
    class Panel : Form
    {
        readonly TrayApp app;
        readonly Label big, sub, dot, state, disk, last, note, ver, cs2;
        readonly IconPill gear;
        readonly Button updBtn;
        UpdateInfo update;

        public void SetUpdate(UpdateInfo u, bool blinkOn)
        {
            bool show = u != null;
            if (updBtn.Visible != show)
            {
                updBtn.Visible = show;
                if (show) updBtn.Text = L.S("upd_install", u.Version);
                Relayout();
            }
            update = u;
            if (u == null) { ver.Text = L.S("m_log"); ver.ForeColor = UI.Muted; ver.Cursor = Cursors.Hand; return; }
            ver.Text = (blinkOn ? "● " : "○ ") + "v" + u.Version; // the full "Update to" button is right above
            ver.ForeColor = blinkOn ? UI.Accent : UI.Text; ver.Cursor = Cursors.Hand;
        }
        readonly System.Windows.Forms.Panel barBg, barFg, card;
        readonly Button btn;
        const int W = 340;

        public Panel(TrayApp app)
        {
            this.app = app;
            FormBorderStyle = FormBorderStyle.None; ShowInTaskbar = false; TopMost = true; StartPosition = FormStartPosition.Manual;
            BackColor = UI.Bg; Width = W; Font = UI.F(9.5f); KeyPreview = true;
            UI.Dark(this);

            UI.Label(this, "TempCleaner", 20, 16, 200, 20, UI.F(9, FontStyle.Bold), UI.Muted);
            gear = new IconPill("\uE713", L.S("m_settings"));
            Controls.Add(gear); gear.PlaceRight(W - 12, 11); // vertically centred with the "TempCleaner" title
            gear.Click += (o, e) => { Hide(); app.OpenSettings(); };
            big = UI.Label(this, "…", 18, 40, 300, 52, UI.F(26, FontStyle.Bold), UI.Text);
            sub = UI.Label(this, "", 21, 90, 300, 20, UI.F(9.5f), UI.Muted);

            barBg = new RoundPanel { BackColor = UI.Field };
            barBg.SetBounds(20, 118, W - 40, 8); Controls.Add(barBg); UI.Round(barBg, UI.R);
            barFg = new RoundPanel(); barFg.SetBounds(0, 0, 0, 8); barBg.Controls.Add(barFg);
            dot = UI.Label(this, "●", 18, 130, 16, 22, UI.F(10), UI.Muted);
            state = UI.Label(this, "", 34, 130, 280, 22, UI.F(9.5f, FontStyle.Bold), UI.Text);

            card = new RoundPanel { BackColor = UI.Card };
            Controls.Add(card);
            note = UI.Label(this, "", 20, 0, W - 40, 18, UI.F(8.5f), UI.Muted);
            disk = UI.Label(this, "", 20, 0, W - 40, 20, UI.F(9), UI.Muted);
            cs2 = UI.Label(this, "", 20, 0, W - 40, 20, UI.F(9), UI.Muted);
            cs2.Cursor = Cursors.Hand; cs2.Visible = false;
            cs2.Click += (o, e) => app.ResetCs2Cache();
            btn = UI.Button(this, L.S("clean"), 16, 0, W - 32, 40, true);
            bool busy = false; // while cleaning the button keeps its colours (black on blue), clicks are ignored
            btn.Click += async (o, e) =>
            {
                if (busy) return;
                busy = true; btn.Text = L.S("cleaning");
                var r = await Task.Run(() => Cleaner.Clean(app.S, "manual"));
                btn.Text = r.Bytes > 0 ? L.S("done", L.Size(r.Bytes)) : L.S("done_none");
                await Task.Delay(1500);
                btn.Text = L.S("clean"); busy = false;
                app.Recount();
            };
            // shown only when a new version is out
            updBtn = UI.Button(this, "", 16, 0, W - 32, 40, false);
            updBtn.Font = UI.F(9.5f, FontStyle.Bold); updBtn.BackColor = UI.Field; updBtn.ForeColor = UI.Accent;
            updBtn.FlatAppearance.MouseOverBackColor = UI.Sel; updBtn.Visible = false;
            updBtn.Click += (o, e) => app.InstallUpdate();
            last = UI.Label(this, "", 16, 0, W - 32 - 80, 18, UI.F(8.5f), UI.Muted);
            // version in the footer, like GitHub; turns into a blinking "update" link when a new release exists
            ver = UI.Label(this, L.S("m_log"), W - 16 - 80, 0, 80, 18, UI.F(8.5f), UI.Muted, ContentAlignment.MiddleRight);
            ver.Cursor = Cursors.Hand;
            ver.Click += (o, e) => { if (update != null) app.InstallUpdate(); else { Hide(); Cleaner.OpenLog(); } };
            Deactivate += (o, e) => Hide();
            KeyDown += (o, e) => { if (e.KeyCode == Keys.Escape) Hide(); };
        }

        readonly List<Control> loading = new List<Control>();
        void ClearLoading() { foreach (var c in loading) c.Dispose(); loading.Clear(); }

        // First open: the scan has not finished yet. Same layout as the real panel (no jump), sizes are placeholders.
        public void RenderLoading()
        {
            Render(Cleaner.Keys(app.S).Select(k => new KeyValuePair<string, long>(k, -1)).ToList());
        }

        public void Render(List<KeyValuePair<string, long>> rep)
        {
            ClearLoading();
            bool ph = rep.Any(x => x.Value < 0); // placeholders instead of sizes while the scan runs
            long total = ph ? 0 : rep.Sum(x => x.Value);
            Color c = Level.Of(total);
            big.Text = ph ? "" : L.Size(total);
            if (ph) { loading.Add(Skel.Add(this, 21, 48, 150, 34)); loading.Add(Skel.Add(this, 36, 134, 130, 14)); }
            sub.Text = L.S("junk");
            // fill gets the same rounded ends as the track; at least one dot wide when there is anything to clean
            barFg.BackColor = Color.FromArgb(146, 154, 165); barFg.Width = total > 0 ? Math.Max(barFg.Height, (int)(Math.Min(1.0, total / (2048.0 * 1048576)) * barBg.Width)) : 0;
            if (barFg.Width > 0) { var oldRegion = barFg.Region; UI.Round(barFg, UI.R); if (oldRegion != null) oldRegion.Dispose(); }
            dot.ForeColor = ph ? UI.Dim : c; state.Text = ph ? "" : Level.Text(total);
            btn.Text = L.S("clean"); btn.Enabled = !ph && total > 0;
            gear.Label = L.S("m_settings");

            foreach (Control ctl in card.Controls.Cast<Control>().ToList()) ctl.Dispose();
            int y = 10;
            foreach (var kv in rep)
            {
                UI.Label(card, L.S(kv.Key), 14, y, W - 32 - 14 - 72, 22, UI.F(9.5f), UI.Text);
                if (kv.Value < 0) loading.Add(Skel.Add(card, W - 32 - 14 - 52, y + 5, 52, 12));
                else UI.Label(card, L.Size(kv.Value), W - 32 - 14 - 72, y, 72, 22, UI.F(9.5f), UI.Muted, ContentAlignment.MiddleRight);
                y += 25;
            }
            card.SetBounds(16, 162, W - 32, y + 8); UI.Round(card, UI.R);
            int top = card.Bottom + 6;
            note.Text = app.S.MinAgeMinutes > 0 ? L.S("age_note", L.Span(app.S.MinAgeMinutes)) : "";
            note.Top = top; top += note.Text.Length > 0 ? 20 : 0;
            try
            {
                var d = new DriveInfo("C");
                long free = d.AvailableFreeSpace / 1073741824, size = d.TotalSize / 1073741824;
                disk.Text = L.S("disk", free, size);
                disk.ForeColor = free < 20 ? Color.FromArgb(240, 100, 110) : UI.Muted;
            }
            catch { disk.Text = ""; }
            disk.Top = top; top += 24;
            cs2.Visible = app.S.Cs2Pending;   // "CS2 updated — reset shader cache"
            if (cs2.Visible) { cs2.Text = "● " + L.S("cs2_updated"); cs2.Top = top; top += 22; }
            btn.Top = top + 4;
            last.Text = Cleaner.LastLine();
            Relayout();
        }

        // Places the optional "Update" button under "Clean up" and the footer under them
        void Relayout()
        {
            updBtn.Top = btn.Bottom + 8;
            last.Top = (updBtn.Visible ? updBtn.Bottom : btn.Bottom) + 6;
            ver.Top = last.Top;
            Height = last.Bottom + 12;
            if (Visible && !anim.Enabled) { Rectangle wa = Screen.PrimaryScreen.WorkingArea; Top = wa.Bottom - Height - 12; }
        }

        readonly System.Windows.Forms.Timer anim = new System.Windows.Forms.Timer { Interval = 10 };
        Stopwatch animClock;
        int animY;

        // Slides up 24 px and fades in over ~200 ms with ease-out, like Windows 11 flyouts
        public void ShowNearClock()
        {
            Rectangle wa = Screen.PrimaryScreen.WorkingArea;
            animY = wa.Bottom - Height - 12;
            Location = new Point(wa.Right - Width - 12, animY + 24);
            Opacity = 0; Show(); Activate();
            ActiveControl = null; // Enter/Space must not trigger "Clean up" by accident
            animClock = Stopwatch.StartNew();
            if (anim.Tag == null)
            {
                anim.Tag = 1;
                anim.Tick += (o, e) =>
                {
                    double t = Math.Min(1.0, animClock.ElapsedMilliseconds / 200.0);
                    double k = 1 - Math.Pow(1 - t, 3);
                    Opacity = k; Top = animY + (int)Math.Round(24 * (1 - k));
                    if (t >= 1.0) anim.Stop();
                };
            }
            anim.Start();
        }
    }

    // ---------------- small widget embedded into the taskbar ----------------
    class TaskbarWidget : Form
    {
        [DllImport("user32.dll", CharSet = CharSet.Unicode)] static extern IntPtr FindWindow(string cls, string name);
        [DllImport("user32.dll", CharSet = CharSet.Unicode)] static extern IntPtr FindWindowEx(IntPtr parent, IntPtr after, string cls, string name);
        [DllImport("user32.dll")] static extern IntPtr SetParent(IntPtr child, IntPtr parent);
        [DllImport("user32.dll")] static extern bool GetWindowRect(IntPtr h, out RECT r);
        [DllImport("user32.dll")] static extern bool MoveWindow(IntPtr h, int x, int y, int w, int hh, bool repaint);
        [DllImport("user32.dll")] static extern bool SetWindowPos(IntPtr h, IntPtr after, int x, int y, int w, int hh, uint flags);
        [DllImport("user32.dll")] static extern IntPtr GetForegroundWindow();
        [DllImport("user32.dll", CharSet = CharSet.Unicode)] static extern int GetClassName(IntPtr h, System.Text.StringBuilder s, int n);
        [StructLayout(LayoutKind.Sequential)] struct RECT { public int Left, Top, Right, Bottom; }

        string line1 = "…", line2 = "";
        Color status = Color.Gray;
        bool dot;
        IntPtr tray;
        readonly System.Windows.Forms.Timer pos = new System.Windows.Forms.Timer { Interval = 2000 };

        public TaskbarWidget(TrayApp app)
        {
            FormBorderStyle = FormBorderStyle.None; ShowInTaskbar = false; StartPosition = FormStartPosition.Manual; TopMost = true;
            BackColor = Color.FromArgb(28, 28, 28); // close to the dark taskbar
            DoubleBuffered = true; Size = new Size(150, 40); Cursor = Cursors.Hand;
            Click += (o, e) => app.TogglePanel();
            pos.Tick += (o, e) => Place();
        }

        protected override CreateParams CreateParams
        {
            get { var cp = base.CreateParams; cp.ExStyle |= 0x80 | 0x08000000; return cp; } // toolwindow, never takes focus
        }

        public void Attach()
        {
            tray = FindWindow("Shell_TrayWnd", null);
            if (tray == IntPtr.Zero) return;
            // Windows 11 draws the taskbar with XAML composition that covers child windows,
            // so the widget is a small topmost window placed over the taskbar, left of the tray area.
            if (IsDisposed) return;
            Show();
            Place();
            pos.Start();
        }

        // The timer belongs to the widget: it must stop with it, or Place() would Show() a disposed form
        protected override void Dispose(bool disposing)
        {
            if (disposing) { pos.Stop(); pos.Dispose(); }
            base.Dispose(disposing);
        }

        void Place()
        {
            if (IsDisposed || Disposing) { pos.Stop(); return; }
            tray = FindWindow("Shell_TrayWnd", null); // explorer may restart
            if (tray == IntPtr.Zero) return;
            RECT tr, nr;
            GetWindowRect(tray, out tr);
            IntPtr notify = FindWindowEx(tray, IntPtr.Zero, "TrayNotifyWnd", null);
            int left = notify != IntPtr.Zero && GetWindowRect(notify, out nr) && nr.Right > nr.Left ? nr.Left : tr.Right - 260;
            bool hide = FullscreenAppActive() || tr.Bottom - tr.Top < 20; // games / auto-hidden taskbar
            if (hide) { if (Visible) Hide(); return; }
            if (!Visible) Show();
            int y = tr.Top + (tr.Bottom - tr.Top - Height) / 2;
            SetWindowPos(Handle, (IntPtr)(-1), left - Width - 8, y, Width, Height, 0x0010); // HWND_TOPMOST, no activate
            try
            {
                // the gap between widget and tray; ignore anything that is clearly not a taskbar (light window, tooltip)
                var c = ScreenPixel(left - 4, y + Height / 2);
                bool lightTheme = c.GetBrightness() > 0.5f && TaskbarIsLight();
                if ((c.GetBrightness() <= 0.5f || lightTheme) && c.ToArgb() != BackColor.ToArgb()) { BackColor = c; Invalidate(); }
            }
            catch { }
        }

        // Windows' own answer: a full-screen game (D3D), a presentation or a full-screen app is running
        [DllImport("shell32.dll")] static extern int SHQueryUserNotificationState(out int state);
        public static bool FullscreenAppActive()
        {
            int st;
            if (SHQueryUserNotificationState(out st) != 0) return false;
            return st == 2 || st == 3 || st == 4; // QUNS_BUSY, QUNS_RUNNING_D3D_FULL_SCREEN, QUNS_PRESENTATION_MODE
        }

        bool updDot;
        public void SetData(long total)
        {
            status = Level.Of(total); dot = Level.Dot(total); line1 = L.Size(total); line2 = Level.Text(total);
            FitWidth(); Invalidate();
        }
        public void SetUpdate(bool dotOn) { if (updDot != dotOn) { updDot = dotOn; Invalidate(); } }

        // Replaces the status line ("All good") with news the user must see: an app update or "CS2 updated"
        string notice;
        public void SetNotice(string text) { if (notice != text) { notice = text; FitWidth(); Invalidate(); } }

        // Width follows the text, so long notices are not cut; Place() keeps the right edge next to the tray
        void FitWidth()
        {
            using (var f1 = UI.F(9, FontStyle.Bold)) using (var f2 = UI.F(7.5f))
            {
                int w = Math.Max(TextRenderer.MeasureText(line1, f1).Width, TextRenderer.MeasureText(notice ?? line2, f2).Width);
                Width = Math.Max(110, 36 + w);
            }
        }

        static bool TaskbarIsLight()
        {
            using (var k = Registry.CurrentUser.OpenSubKey(@"Software\Microsoft\Windows\CurrentVersion\Themes\Personalize"))
                return k != null && Convert.ToInt32(k.GetValue("SystemUsesLightTheme", 0)) == 1;
        }

        bool hover;
        protected override void OnMouseEnter(EventArgs e) { hover = true; Invalidate(); base.OnMouseEnter(e); }
        protected override void OnMouseLeave(EventArgs e) { hover = false; Invalidate(); base.OnMouseLeave(e); }

        // The taskbar's colour right next to the widget, so the widget has no visible box (like Windows' own buttons)
        [DllImport("user32.dll")] static extern IntPtr GetDC(IntPtr h);
        [DllImport("user32.dll")] static extern int ReleaseDC(IntPtr h, IntPtr dc);
        [DllImport("gdi32.dll")] static extern int GetDeviceCaps(IntPtr dc, int index);

        // The app is not DPI-aware: window positions come scaled down (125 % -> x0.8), but screen pixels are physical,
        // so the point is scaled back before reading the pixel (otherwise it lands above the taskbar)
        static Color ScreenPixel(int x, int y)
        {
            IntPtr dc = GetDC(IntPtr.Zero);
            double k = 1;
            try { int logical = GetDeviceCaps(dc, 10), physical = GetDeviceCaps(dc, 117); if (logical > 0 && physical > 0) k = (double)physical / logical; } // VERTRES, DESKTOPVERTRES
            finally { ReleaseDC(IntPtr.Zero, dc); }
            using (var b = new Bitmap(1, 1)) using (var g = Graphics.FromImage(b))
            {
                g.CopyFromScreen((int)Math.Round(x * k), (int)Math.Round(y * k), 0, 0, new Size(1, 1)); return b.GetPixel(0, 0);
            }
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            var g = e.Graphics; g.SmoothingMode = SmoothingMode.AntiAlias; g.TextRenderingHint = System.Drawing.Text.TextRenderingHint.AntiAliasGridFit;
            if (hover) // rounded highlight, like taskbar buttons
                using (var p = Segmented.RoundRect(new Rectangle(0, 0, Width - 1, Height - 1), UI.R))
                using (var hb = new SolidBrush(Color.FromArgb(28, 255, 255, 255))) g.FillPath(hb, p);
            g.DrawImage(UI.BaseIcon, 4, 10, 20, 20);
            if (dot)
            {
                using (var ring = new SolidBrush(BackColor)) g.FillEllipse(ring, 16, 22, 11, 11);
                using (var st = new SolidBrush(status)) g.FillEllipse(st, 18, 24, 7, 7);
            }
            if (updDot) using (var ub = new SolidBrush(UI.Accent)) g.FillEllipse(ub, 1, 7, 7, 7); // blinking: update available
            using (var f1 = UI.F(9, FontStyle.Bold)) using (var f2 = UI.F(7.5f)) using (var b2 = new SolidBrush(Color.FromArgb(210, 210, 210)))
            {
                g.DrawString(line1, f1, Brushes.White, 30, 3);
                if (notice != null) using (var nb = new SolidBrush(UI.Accent)) g.DrawString(notice, f2, nb, 30, 21);
                else g.DrawString(line2, f2, b2, 30, 21);
            }
        }
    }

    // ---------------- modern controls for the settings window ----------------

    // Panel with smooth rounded corners (UI.R): BackColor is the fill, the corners show the parent
    // Placeholder bar shown where data is still being collected (space is held, nothing jumps). One shared 450 ms pulse.
    class Skel : Control
    {
        static readonly List<Skel> live = new List<Skel>();
        static readonly System.Windows.Forms.Timer pulse = new System.Windows.Forms.Timer { Interval = 450 };
        static bool phase;
        static Skel() { pulse.Tick += (o, e) => { phase = !phase; foreach (var k in live) k.Invalidate(); }; }
        public Skel() { SetStyle(ControlStyles.UserPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.AllPaintingInWmPaint, true); TabStop = false; }
        protected override void OnHandleCreated(EventArgs e) { base.OnHandleCreated(e); live.Add(this); pulse.Start(); }
        protected override void OnHandleDestroyed(EventArgs e) { live.Remove(this); if (live.Count == 0) pulse.Stop(); base.OnHandleDestroyed(e); }
        protected override void OnPaint(PaintEventArgs e)
        {
            e.Graphics.Clear(Parent != null ? Parent.BackColor : UI.Bg);
            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
            int r = Math.Min(4, Height / 2), d = r * 2, w = Width - 1, h = Height - 1;
            using (var p = new GraphicsPath())
            using (var b = new SolidBrush(phase ? UI.SkelB : UI.SkelA))
            {
                p.AddArc(0, 0, d, d, 180, 90); p.AddArc(w - d, 0, d, d, 270, 90); p.AddArc(w - d, h - d, d, d, 0, 90); p.AddArc(0, h - d, d, d, 90, 90); p.CloseFigure();
                e.Graphics.FillPath(b, p);
            }
        }
        public static Skel Add(Control parent, int x, int y, int w, int h) { var k = new Skel(); k.SetBounds(x, y, w, h); parent.Controls.Add(k); k.BringToFront(); return k; }
    }

    class RoundPanel : System.Windows.Forms.Panel
    {
        public RoundPanel() { SetStyle(ControlStyles.ResizeRedraw | ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer, true); }
        protected override void OnPaintBackground(PaintEventArgs e)
        {
            var g = e.Graphics; g.Clear(Parent != null ? Parent.BackColor : UI.Bg); g.SmoothingMode = SmoothingMode.AntiAlias;
            using (var p = Segmented.RoundRect(new Rectangle(0, 0, Width - 1, Height - 1), UI.R)) using (var b = new SolidBrush(BackColor)) g.FillPath(b, p);
        }
    }

    // Flat button with smooth rounded corners (UI.R); uses BackColor and FlatAppearance hover/press colours
    class RoundButton : Button
    {
        bool hover, down;
        public RoundButton() { SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw, true); }
        protected override void OnMouseEnter(EventArgs e) { hover = true; Invalidate(); base.OnMouseEnter(e); }
        protected override void OnMouseLeave(EventArgs e) { hover = down = false; Invalidate(); base.OnMouseLeave(e); }
        protected override void OnMouseDown(MouseEventArgs e) { down = true; Invalidate(); base.OnMouseDown(e); }
        protected override void OnMouseUp(MouseEventArgs e) { down = false; Invalidate(); base.OnMouseUp(e); }
        protected override void OnPaint(PaintEventArgs e)
        {
            var g = e.Graphics; g.Clear(Parent != null ? Parent.BackColor : UI.Bg); g.SmoothingMode = SmoothingMode.AntiAlias;
            Color fill = !Enabled ? UI.Field // inactive: grey with UI.Muted text (5:1), whatever the normal colour
                : down && !FlatAppearance.MouseDownBackColor.IsEmpty ? FlatAppearance.MouseDownBackColor
                : hover && !FlatAppearance.MouseOverBackColor.IsEmpty ? FlatAppearance.MouseOverBackColor : BackColor;
            using (var p = Segmented.RoundRect(new Rectangle(0, 0, Width - 1, Height - 1), UI.R)) using (var b = new SolidBrush(fill)) g.FillPath(b, p);
            TextRenderer.DrawText(g, Text, Font, ClientRectangle, Enabled ? ForeColor : UI.Muted,
                TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.WordBreak);
        }
    }
    class Toggle : Control
    {
        bool on;
        public event Action Changed;
        public bool Checked { get { return on; } set { if (on == value) return; on = value; Invalidate(); if (Changed != null) Changed(); } }

        public Toggle()
        {
            SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.SupportsTransparentBackColor, true);
            Size = new Size(44, 22); Cursor = Cursors.Hand; BackColor = Color.Transparent;
        }

        protected override void OnClick(EventArgs e) { Checked = !Checked; base.OnClick(e); }

        protected override void OnPaint(PaintEventArgs e)
        {
            var g = e.Graphics; g.SmoothingMode = SmoothingMode.AntiAlias;
            var r = new Rectangle(1, 1, Width - 3, Height - 3);
            using (var path = Pill(r))
            {
                if (on) using (var b = new SolidBrush(Enabled ? UI.Soft : Color.FromArgb(60, 74, 84))) g.FillPath(b, path);
                else using (var p = new Pen(Enabled ? Color.FromArgb(150, 150, 150) : Color.FromArgb(120, 120, 120), 1.3f)) g.DrawPath(p, path);
            }
            int d = Height - 10, x = on ? Width - d - 6 : 5;
            using (var k = new SolidBrush(on ? UI.Text : (Enabled ? Color.FromArgb(200, 200, 200) : UI.Dim)))
                g.FillEllipse(k, x, 4, d, d);
        }

        protected override void OnEnabledChanged(EventArgs e) { Invalidate(); base.OnEnabledChanged(e); }

        public static GraphicsPath Pill(Rectangle r)
        {
            var p = new GraphicsPath(); int d = r.Height;
            p.AddArc(r.X, r.Y, d, d, 90, 180); p.AddArc(r.Right - d, r.Y, d, d, 270, 180); p.CloseFigure(); return p;
        }
    }

    // Gear icon button; on hover a pill grows to the left and the label slides out, on leave it hides again
    class IconPill : Control
    {
        readonly string glyph;
        string label;
        public string Label { set { label = value; Relayout(); } } // language may change in Settings
        readonly Font iconFont, textFont;
        readonly System.Windows.Forms.Timer anim = new System.Windows.Forms.Timer { Interval = 10 };
        double k, target; // 0 = icon only, 1 = icon + label
        int rightEdge;
        const int H = 30;

        public IconPill(string glyph, string label)
        {
            this.glyph = glyph; this.label = label;
            SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.SupportsTransparentBackColor, true);
            BackColor = Color.Transparent; Cursor = Cursors.Hand;
            // Windows 11 icon font, Windows 10 fallback; both have U+E713 "Settings"
            iconFont = new Font(FontFamily.Families.Any(f => f.Name == "Segoe Fluent Icons") ? "Segoe Fluent Icons" : "Segoe MDL2 Assets", 11.5f);
            textFont = UI.F(9);
            anim.Tick += (o, e) =>
            {
                k += (target - k) * 0.35;
                if (Math.Abs(target - k) < 0.02) { k = target; anim.Stop(); }
                Relayout();
            };
            MouseEnter += (o, e) => { target = 1; anim.Start(); };
            MouseLeave += (o, e) => { target = 0; anim.Start(); };
        }

        int Full { get { return H + 4 + TextRenderer.MeasureText(label, textFont).Width; } }

        public void PlaceRight(int right, int top) { rightEdge = right; Top = top; Relayout(); }

        void Relayout()
        {
            int w = H + (int)Math.Round((Full - H) * k);
            SetBounds(rightEdge - w, Top, w, H);
            Invalidate();
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            var g = e.Graphics; g.SmoothingMode = SmoothingMode.AntiAlias;
            if (k > 0.01)
                using (var p = Segmented.RoundRect(new Rectangle(0, 0, Width - 1, H - 1), UI.R))
                using (var b = new SolidBrush(Color.FromArgb((int)(255 * k), 55, 55, 55))) g.FillPath(b, p);
            Color c = k > 0.5 ? UI.Text : UI.Muted;
            TextRenderer.DrawText(g, glyph, iconFont, new Rectangle(Width - H, 0, H, H), c, TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPadding);
            if (k > 0.15)
            {
                int alpha = (int)(255 * Math.Min(1, (k - 0.15) / 0.85));
                var tc = Color.FromArgb(alpha, UI.Text);
                using (var tb = new SolidBrush(tc))
                using (var sf = new StringFormat { Alignment = StringAlignment.Far, LineAlignment = StringAlignment.Center, Trimming = StringTrimming.None, FormatFlags = StringFormatFlags.NoWrap })
                    g.DrawString(label, textFont, tb, new RectangleF(0, 0, Width - H + 2, H), sf);
            }
        }
    }

    // A row of buttons where exactly one is selected (Windows 11 style)
    class Segmented : Control
    {
        readonly string[] items;
        int sel;
        public event Action Changed;
        public int Selected { get { return sel; } set { sel = Math.Max(0, Math.Min(items.Length - 1, value)); Invalidate(); } }

        public Segmented(string[] items, int selected)
        {
            this.items = items; sel = Math.Max(0, selected);
            SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.SupportsTransparentBackColor, true);
            BackColor = Color.Transparent; Cursor = Cursors.Hand; Height = 30; Font = UI.F(9);
        }

        protected override void OnMouseClick(MouseEventArgs e)
        {
            int i = Math.Min(items.Length - 1, e.X * items.Length / Width);
            if (i != sel) { sel = i; Invalidate(); if (Changed != null) Changed(); }
        }

        protected override void OnEnabledChanged(EventArgs e) { Invalidate(); base.OnEnabledChanged(e); }

        protected override void OnPaint(PaintEventArgs e)
        {
            var g = e.Graphics; g.SmoothingMode = SmoothingMode.AntiAlias;
            using (var bg = RoundRect(new Rectangle(0, 0, Width - 1, Height - 1), UI.R))
            using (var b = new SolidBrush(UI.Field)) g.FillPath(b, bg);
            float w = (float)Width / items.Length;
            for (int i = 0; i < items.Length; i++)
            {
                var cell = new Rectangle((int)(i * w) + 3, 3, (int)w - 6, Height - 7);
                if (i == sel)
                    using (var p = RoundRect(cell, UI.R)) using (var b = new SolidBrush(Enabled ? UI.Sel : Color.FromArgb(62, 62, 62))) g.FillPath(b, p);
                Color tc = i == sel ? (Enabled ? Color.White : UI.Muted) : (Enabled ? UI.Muted : UI.Dim);
                TextRenderer.DrawText(g, items[i], Font, cell, tc, TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
            }
        }

        public static GraphicsPath RoundRect(Rectangle r, int rad)
        {
            rad = Math.Min(rad, Math.Min(r.Width, r.Height) / 2);
            var p = new GraphicsPath(); int d = rad * 2;
            p.AddArc(r.X, r.Y, d, d, 180, 90); p.AddArc(r.Right - d, r.Y, d, d, 270, 90);
            p.AddArc(r.Right - d, r.Bottom - d, d, d, 0, 90); p.AddArc(r.X, r.Bottom - d, d, d, 90, 90); p.CloseFigure(); return p;
        }
    }

    // ---------------- settings / setup window ----------------
    class SettingsForm : Form
    {
        readonly Settings s;
        readonly bool setup;
        public bool Done;
        static readonly int[] UnitMinutes = { 1, 60, 1440 };
        static readonly Color Field = UI.Field;
        const int ColW = 360, Gap = 12, Pad = 20, In = 14, Row = 40, Head = 40; // one spacing scale for the whole window
        const int BodyTop = 92; // header above the cards; "About" and the buttons below them
        List<Control> cards = new List<Control>();
        System.Windows.Forms.Panel body;
        FlowLayoutPanel about;
        Button okBtn, cancelBtn;

        public SettingsForm(Settings s, bool setup)
        {
            this.s = s; this.setup = setup;
            FormBorderStyle = FormBorderStyle.FixedSingle; MaximizeBox = false; MinimizeBox = false;
            StartPosition = FormStartPosition.CenterScreen; BackColor = UI.Bg; ForeColor = UI.Text; Font = UI.F(9.5f);
            Icon = Icon.FromHandle(new Bitmap(UI.BaseIcon, 32, 32).GetHicon());
            DoubleBuffered = true;
            UI.Dark(this);
            Build();
        }

        // Rounded card with a title; rows are added inside it
        System.Windows.Forms.Panel Card(int h, string titleKey)
        {
            var c = new RoundPanel { BackColor = UI.Card };
            c.SetBounds(0, 0, ColW, h); c.Tag = h; body.Controls.Add(c); cards.Add(c); UI.Round(c, UI.R); // placed by Arrange
            UI.Label(c, L.S(titleKey), In, 10, c.Width - 2 * In, 22, UI.F(10.5f, FontStyle.Bold), UI.Text);
            return c;
        }

        Toggle ToggleRow(Control card, string key, bool val, int y)
        {
            UI.Label(card, L.S(key), In, y, ColW - 80, Row, UI.F(9.5f), UI.Text);
            var t = new Toggle { Checked = val };
            t.Location = new Point(ColW - In - t.Width, y + (Row - t.Height) / 2); card.Controls.Add(t);
            return t;
        }

        LinkLabel Link(Control parent, string text, string url, int x, int y)
        {
            var l = new LinkLabel { Text = text, AutoSize = true, Font = UI.F(9.5f), LinkColor = UI.Muted, ActiveLinkColor = UI.Accent, LinkBehavior = LinkBehavior.HoverUnderline, BackColor = Color.Transparent };
            l.Location = new Point(x, y); parent.Controls.Add(l);
            l.LinkClicked += (o, e) => { try { Process.Start(url); } catch { } };
            return l;
        }

        // "label" then "[ 30 ] [min|h|d]" — returns a getter of the value in minutes
        Func<int> PeriodRow(Control card, string key, int minutes, int minMinutes, int y, List<Control> group = null)
        {
            var lbl = UI.Label(card, L.S(key), In, y, ColW - 2 * In, 20, UI.F(9), UI.Muted);
            int unit = minutes > 0 && minutes % 1440 == 0 ? 2 : minutes > 0 && minutes % 60 == 0 ? 1 : 0;

            var host = new RoundPanel { BackColor = Field, Cursor = Cursors.IBeam };
            host.SetBounds(In, y + 22, 70, 40); card.Controls.Add(host); UI.Round(host, UI.R);
            var box = new TextBox
            {
                BorderStyle = BorderStyle.None, BackColor = Field, ForeColor = UI.Text, Font = UI.F(11, FontStyle.Bold),
                TextAlign = HorizontalAlignment.Center, MaxLength = 4, Text = (minutes / UnitMinutes[unit]).ToString()
            };
            box.SetBounds(6, 9, 58, 22); host.Controls.Add(box);
            box.KeyPress += (o, e) => { if (!char.IsDigit(e.KeyChar) && !char.IsControl(e.KeyChar)) e.Handled = true; };
            host.Click += (o, e) => box.Focus();

            var seg = new Segmented(new[] { L.S("u_min_s"), L.S("u_hour_s"), L.S("u_day_s") }, unit);
            seg.SetBounds(In + 80, y + 22, ColW - 2 * In - 80, 40); card.Controls.Add(seg);
            if (group != null) group.AddRange(new Control[] { lbl, host, box, seg });
            return () =>
            {
                int n; int.TryParse(box.Text, out n);
                return Math.Max(minMinutes, n * UnitMinutes[seg.Selected]);
            };
        }

        void Build()
        {
            SuspendLayout();
            foreach (Control ctl in Controls.Cast<Control>().ToList()) ctl.Dispose();
            Text = L.S(setup ? "setup_title" : "set_title");
            cards.Clear();
            body = new System.Windows.Forms.Panel { BackColor = UI.Bg }; Controls.Add(body);

            // header
            UI.Label(this, L.S(setup ? "setup_head" : "set_head"), Pad, 16, 600, 28, UI.F(15, FontStyle.Bold), UI.Text);
            UI.Label(this, L.S("setup_hint"), Pad, 44, 900, 20, UI.F(9), UI.Muted);
            UI.Label(this, L.S("safe_line"), Pad, 64, 900, 20, UI.F(9), UI.Muted);

            const int Period = 66; // label + field row
            var lang = Card(Head + 40 + In, "s_lang");
            string[] codes = { "auto", "en", "ru", "uk" };
            var langSeg = new Segmented(new[] { L.S("s_auto"), "EN", "RU", "UK" }, Array.IndexOf(codes, s.Lang));
            langSeg.SetBounds(In, Head, ColW - 2 * In, 40); lang.Controls.Add(langSeg);
            langSeg.Changed += () => { s.Lang = codes[langSeg.Selected]; L.Apply(s); BeginInvoke((Action)Build); };

            var chk = Card(Head + 2 * Period + 20 + In, "s_check");
            var check = PeriodRow(chk, "s_check_every", s.CheckMinutes, 1, Head);
            var age = PeriodRow(chk, "s_age", s.MinAgeMinutes, 0, Head + Period);
            UI.Label(chk, L.S("s_check_note"), In, Head + 2 * Period + 2, ColW - 2 * In, 18, UI.F(9), UI.Muted);

            string[] what = { "t_temp", "t_wintemp", "t_browser", "t_dumps", "t_inet", "t_wer", "t_bin" };
            int whenH = Head + 2 * Row + Period + In;
            int whatH = Head + what.Length * Row + 6, viewH = Head + 4 * Row + 6;

            var when = Card(whenH, "s_when");
            var shut = ToggleRow(when, "s_shutdown", s.OnShutdown, Head);
            var schedOn = ToggleRow(when, "s_schedule_on", s.ScheduleOn, Head + Row);
            var schedGroup = new List<Control>();
            var sched = PeriodRow(when, "s_schedule", s.ScheduleMinutes, 10, Head + 2 * Row, schedGroup);
            Action syncSched = () =>
            {
                bool on = schedOn.Checked;
                foreach (var c in schedGroup)
                {
                    if (c is Label) c.ForeColor = on ? UI.Muted : UI.Dim;
                    else if (c is TextBox) { var tb = (TextBox)c; tb.ReadOnly = !on; tb.TabStop = on; tb.ForeColor = on ? UI.Text : UI.Dim; }
                    else if (c is RoundPanel) c.Cursor = on ? Cursors.IBeam : Cursors.Default; // a disabled parent would grey the number out
                    else c.Enabled = on;
                }
            };
            schedOn.Changed += syncSched; syncSched();

            bool[] whatVal = { s.TTemp, s.TWinTemp, s.TBrowser, s.TDumps, s.TInet, s.TWer, s.TBin };
            var whatCard = Card(whatH, "s_what");
            var whatT = new Toggle[what.Length];
            for (int i = 0; i < what.Length; i++) whatT[i] = ToggleRow(whatCard, what[i], whatVal[i], Head + i * Row);

            var view = Card(viewH, "s_view");
            var cBar = ToggleRow(view, "s_bar", s.TaskbarWidget, Head);
            var cPop = ToggleRow(view, "s_popup", s.Popup, Head + Row);
            var cNot = ToggleRow(view, "s_notify", s.Notify, Head + 2 * Row);
            var cAuto = ToggleRow(view, "s_autostart", s.Autostart, Head + 3 * Row);

            int rowH = Head + Row + 2 + 40 + 8 + 20 + In; // toggle row, status + button, link
            // About: in the footer left of the buttons, wraps to the width Arrange gives it
            about = new FlowLayoutPanel { AutoSize = true, BackColor = UI.Bg, Margin = Padding.Empty }; Controls.Add(about);
            Func<string, float, Color, Label> line = (t, size, c) =>
            {
                var l = new Label { Text = t, AutoSize = true, Font = UI.F(size), ForeColor = c, Margin = new Padding(0, 1, 10, 1) };
                about.Controls.Add(l); return l;
            };
            line(L.S("about_line", Program.Version), 9, UI.Text);
            about.SetFlowBreak(line(L.S("copyright"), 8.5f, UI.Muted), true);
            line(L.S("contact"), 8.5f, UI.Muted);
            foreach (var lk in new[] { new[] { "Telegram @kinogrant", "https://t.me/kinogrant" }, new[] { "seozpru@gmail.com", "mailto:seozpru@gmail.com?subject=TempCleaner" },
                new[] { "GitHub", "https://github.com/" + Updater.Repo }, new[] { L.S("l_bug"), "https://github.com/" + Updater.Repo + "/issues/new?template=bug_report.yml&version=" + Program.Version } })
                { var l = Link(about, lk[0], lk[1], 0, 0); l.Font = UI.F(9); l.Margin = new Padding(0, 0, 8, 0); }

            var upd = Card(rowH, "s_updates");
            var cUpd = ToggleRow(upd, "s_upd_auto", s.CheckUpdates, Head);
            var updStatus = UI.Label(upd, "v" + Program.Version, In, Head + Row + 2, ColW - 2 * In - 148, 40, UI.F(9), UI.Muted);
            // same look as the number fields and segments next to it
            var updBtn = UI.Button(upd, L.S("upd_check"), ColW - In - 140, Head + Row + 2, 140, 40, false);
            updBtn.Font = UI.F(9); updBtn.BackColor = Field; updBtn.ForeColor = UI.Text;
            updBtn.FlatAppearance.MouseOverBackColor = UI.Sel; updBtn.FlatAppearance.MouseDownBackColor = Color.FromArgb(40, 43, 49);
            UI.Round(updBtn, UI.R);
            Link(upd, L.S("changes"), "https://github.com/" + Updater.Repo + "/releases", In - 3, Head + Row + 2 + 40 + 8);
            UpdateInfo found = null;
            updBtn.Click += async (o, e) =>
            {
                if (found != null)
                {
                    updBtn.Enabled = false; updStatus.Text = L.S("upd_loading", found.Version);
                    try { await Task.Run(() => Updater.DownloadAndInstall(found)); Application.Exit(); }
                    catch { updStatus.Text = L.S("upd_fail"); updBtn.Enabled = true; }
                    return;
                }
                updBtn.Enabled = false; updStatus.Text = "";
                var sk = Skel.Add(upd, updStatus.Left, updStatus.Top + 8, 120, 14);
                var u = await Task.Run(() => Updater.Latest());
                sk.Dispose(); updBtn.Enabled = true;
                if (u == null) updStatus.Text = L.S("upd_fail");
                else if (!Updater.IsNewer(u.Version)) updStatus.Text = L.S("upd_latest", Program.Version);
                else { found = u; updStatus.Text = L.S("upd_avail", u.Version); updStatus.ForeColor = UI.Text; updBtn.Text = L.S("upd_install", u.Version); }
            };

            // Optional cards: Counter-Strike 2 (when Steam has CS2) and Apps (when Discord is installed)
            int extraH = Head + 54 + 40 + In; // three lines of text, then one row of controls
            Toggle cCs2 = null;
            bool hasCs2 = Cs2.BuildId() != null, hasDiscord = Apps.DiscordSettingsFiles().Count > 0;
            Func<Control, string, int, Button> smallBtn = (parent, text, y) =>
            {
                var b = UI.Button(parent, text, ColW - In - 170, y, 170, 40, false);
                b.Font = UI.F(9); b.BackColor = Field; b.ForeColor = UI.Text;
                b.FlatAppearance.MouseOverBackColor = UI.Sel; b.FlatAppearance.MouseDownBackColor = Color.FromArgb(40, 43, 49);
                UI.Round(b, UI.R); return b;
            };
            if (hasCs2)
            {
                var cs = Card(extraH, "s_cs2");
                UI.Label(cs, L.S("cs2_hint"), In, Head, ColW - 2 * In, 52, UI.F(8.5f), UI.Muted, ContentAlignment.TopLeft);
                cCs2 = new Toggle { Checked = s.Cs2Remind };
                cCs2.Location = new Point(In, Head + 54 + (40 - cCs2.Height) / 2); cs.Controls.Add(cCs2);
                UI.Label(cs, L.S("cs2_remind_short"), In + 50, Head + 54, 120, 40, UI.F(9), UI.Text);
                var rb = smallBtn(cs, L.S("cs2_reset"), Head + 54);
                rb.Click += (o, e) => Cs2.ResetWithConfirm(this, s);
            }
            if (hasDiscord)
            {
                var ap = Card(extraH, "s_apps");
                UI.Label(ap, L.S("app_discord"), In, Head, ColW - 2 * In, 52, UI.F(8.5f), UI.Muted, ContentAlignment.TopLeft);
                var db = smallBtn(ap, "", Head + 54);
                var dState = UI.Label(ap, "✓ " + L.S("app_done"), db.Left, Head + 54, db.Width, 40, UI.F(9), UI.Muted, ContentAlignment.MiddleCenter);
                Action syncDb = () =>
                {
                    bool on = Apps.DiscordOptimized(), ours = Apps.DiscordChangedByUs();
                    db.Text = L.S(!on ? "app_fix" : ours ? "app_undo" : "app_done");
                    db.Visible = !on || ours; dState.Visible = !db.Visible;
                };
                // reading Discord's settings files is disk work: show a placeholder, fill in when known
                db.Visible = false; dState.Visible = false;
                var dsk = Skel.Add(ap, db.Left, db.Top + 8, db.Width - 30, 14);
                EventHandler load = (o, e) => Task.Run(() => new[] { Apps.DiscordOptimized(), Apps.DiscordChangedByUs() }).ContinueWith(t => { if (!IsDisposed) BeginInvoke((Action)(() => { dsk.Dispose(); if (!t.IsFaulted) syncDb(); else dState.Visible = true; })); });
                if (IsHandleCreated) load(null, null); else HandleCreated += load; // BeginInvoke needs the window handle
                db.Click += (o, e) =>
                {
                    if (Apps.DiscordRunning) { MessageBox.Show(this, L.S("app_close_discord"), "TempCleaner", MessageBoxButtons.OK, MessageBoxIcon.Information); return; }
                    try { Apps.SetDiscordAcceleration(!Apps.DiscordOptimized()); syncDb(); }
                    catch { MessageBox.Show(this, L.S("app_fail"), "TempCleaner", MessageBoxButtons.OK, MessageBoxIcon.Warning); }
                };
            }

            // footer, placed by Arrange
            var ok = okBtn = UI.Button(this, L.S(setup ? "install" : "save"), 0, 0, 160, 40, true);
            var cancel = cancelBtn = UI.Button(this, L.S("cancel"), 0, 0, 160, 40, false);
            Arrange((IsHandleCreated ? Screen.FromControl(this) : Screen.FromPoint(Cursor.Position)).WorkingArea);
            AcceptButton = ok; CancelButton = cancel;
            cancel.Click += (o, e) => Close();
            ok.Click += (o, e) =>
            {
                s.CheckMinutes = check(); s.MinAgeMinutes = age();
                s.OnShutdown = shut.Checked; s.ScheduleOn = schedOn.Checked; s.ScheduleMinutes = sched();
                s.TTemp = whatT[0].Checked; s.TWinTemp = whatT[1].Checked; s.TBrowser = whatT[2].Checked; s.TDumps = whatT[3].Checked;
                s.TInet = whatT[4].Checked; s.TWer = whatT[5].Checked; s.TBin = whatT[6].Checked;
                s.TaskbarWidget = cBar.Checked; s.Popup = cPop.Checked; s.Notify = cNot.Checked; s.Autostart = cAuto.Checked;
                s.CheckUpdates = cUpd.Checked;
                if (cCs2 != null) s.Cs2Remind = cCs2.Checked;
                if (setup) Setup.Install(s); else { s.Save(); if (Setup.IsInstalled) Setup.ApplyAutostart(s); }
                Done = true; Close();
            };
            ResumeLayout();
        }

        // Cards flow into as many columns as the screen width fits (up to 4), each card under the shortest column;
        // if the window is still taller than the screen, only the cards scroll and the header, "About" and buttons stay visible.
        // Sizes are in 96-dpi pixels: the app is not DPI-aware, so Windows reports a scaled-down work area at 125/150 %.
        public void Arrange(Rectangle wa)
        {
            Size chrome = SizeFromClientSize(Size.Empty);
            int maxW = wa.Width - chrome.Width, maxH = wa.Height - chrome.Height, sb = SystemInformation.VerticalScrollBarWidth;
            int cols = Math.Max(1, Math.Min(3, (maxW - 2 * Pad + Gap) / (ColW + Gap))), contentH, bodyH, foot;
            while (true)
            {
                // "About" takes the footer width left of the buttons and wraps into as many lines as it needs
                int aboutW = Math.Max(160, cols * (ColW + Gap) - Gap - okBtn.Width - cancelBtn.Width - 2 * Gap);
                foreach (Control c in about.Controls) c.MaximumSize = new Size(aboutW, 0);
                about.MaximumSize = new Size(aboutW, 0);
                foot = Gap + Math.Max(okBtn.Height, about.GetPreferredSize(new Size(aboutW, 0)).Height) + 16;
                var colH = new int[cols];
                var last = new Control[cols];
                foreach (var c in cards)
                {
                    int i = Array.IndexOf(colH, colH.Min());
                    c.Height = (int)c.Tag;
                    c.Location = new Point(i * (ColW + Gap), colH[i]); colH[i] += c.Height + Gap; last[i] = c;
                }
                contentH = colH.Max() - Gap;
                // every column ends on the same line: the last card of a shorter column grows to it
                for (int i = 0; i < cols; i++) if (last[i] != null) last[i].Height += contentH + Gap - colH[i];
                foreach (var c in cards) { var old = c.Region; UI.Round(c, UI.R); if (old != null) old.Dispose(); }
                bodyH = Math.Max(3 * Row, Math.Min(contentH, maxH - BodyTop - foot));
                if (bodyH >= contentH || cols == 1 || cols * (ColW + Gap) - Gap + sb + 2 * Pad <= maxW) break;
                cols--; // make room for the scrollbar
            }
            bool scroll = bodyH < contentH;
            int w = cols * (ColW + Gap) - Gap + (scroll ? sb : 0) + 2 * Pad, y = BodyTop + bodyH + Gap;
            body.AutoScroll = scroll; body.SetBounds(Pad, BodyTop, w - 2 * Pad, bodyH);
            int btnY = y + (foot - Gap - 16 - okBtn.Height) / 2; // buttons centred against a tall "About"
            okBtn.Location = new Point(w - Pad - okBtn.Width, btnY);
            cancelBtn.Location = new Point(okBtn.Left - Gap - cancelBtn.Width, btnY);
            about.Location = new Point(Pad, y);
            ClientSize = new Size(w, BodyTop + bodyH + foot);
            if (IsHandleCreated) // after a language switch: stay on the screen
                Location = new Point(Math.Max(wa.Left, Math.Min(Left, wa.Right - Width)), Math.Max(wa.Top, Math.Min(Top, wa.Bottom - Height)));
        }
    }

    // ---------------- "thank you" window after install ----------------
    class ThanksForm : Form
    {
        public ThanksForm(bool widget)
        {
            FormBorderStyle = FormBorderStyle.FixedSingle; MaximizeBox = false; MinimizeBox = false; ShowInTaskbar = true; TopMost = true;
            StartPosition = FormStartPosition.CenterScreen; BackColor = UI.Bg; ForeColor = UI.Text; Font = UI.F(9.5f);
            Text = "TempCleaner"; Icon = Icon.FromHandle(new Bitmap(UI.BaseIcon, 32, 32).GetHicon());
            UI.Dark(this);
            const int W = 440, P = 24;
            var logo = new PictureBox { Image = UI.BaseIcon, SizeMode = PictureBoxSizeMode.Zoom };
            logo.SetBounds((W - 72) / 2, P, 72, 72); Controls.Add(logo);
            UI.Label(this, L.S("thanks"), P, P + 84, W - 2 * P, 52, UI.F(13, FontStyle.Bold), UI.Text, ContentAlignment.MiddleCenter);
            UI.Label(this, L.S("thanks_bg"), P, P + 140, W - 2 * P, 44, UI.F(10), UI.Text, ContentAlignment.MiddleCenter);
            UI.Label(this, L.S(widget ? "thanks_where" : "thanks_where_nobar"), P, P + 184, W - 2 * P, 44, UI.F(9), UI.Muted, ContentAlignment.MiddleCenter);
            var ok = UI.Button(this, L.S("thanks_ok"), (W - 200) / 2, P + 236, 200, 40, true);
            ok.Click += (o, e) => Close();
            AcceptButton = ok;
            ClientSize = new Size(W, P + 236 + 40 + P);
        }
    }

    // ---------------- tray app ----------------
    class TrayApp : ApplicationContext
    {
        public Settings S;
        readonly NotifyIcon icon = new NotifyIcon();
        readonly Panel panel;
        TaskbarWidget bar;
        readonly System.Windows.Forms.Timer timer = new System.Windows.Forms.Timer();
        List<KeyValuePair<string, long>> rep = new List<KeyValuePair<string, long>>();
        bool busy;
        UpdateInfo upd;
        DateTime lastUpdateCheck = DateTime.MinValue;
        readonly System.Windows.Forms.Timer blink = new System.Windows.Forms.Timer { Interval = 700 };
        bool blinkOn;

        // What the taskbar widget shows instead of "All good": app update first, then "CS2 updated"
        void RefreshNotice()
        {
            if (bar == null) return;
            bar.SetNotice(upd != null ? L.S("upd_short", upd.Version) : S.Cs2Pending ? L.S("cs2_short") : null);
        }

        // CS2 build changed in Steam -> remember it and offer a shader cache reset (never resets by itself)
        void CheckCs2()
        {
            string b = Cs2.BuildId();
            if (b == null || b == S.Cs2Build) return;
            bool first = S.Cs2Build.Length == 0;
            S.Cs2Build = b;
            if (!first && S.Cs2Remind)
            {
                S.Cs2Pending = true;
                if (S.Notify) icon.ShowBalloonTip(5000, "TempCleaner", L.S("cs2_updated"), ToolTipIcon.Info);
            }
            try { S.Save(); } catch { }
            if (panel.Visible) panel.Render(rep);
            RefreshNotice();
        }

        public void ResetCs2Cache()
        {
            panel.Hide();
            Cs2.ResetWithConfirm(null, S);
            Recount();
        }

        // A found release makes the panel footer and the widget dot blink and shows "Update" under "Clean up"
        void CheckUpdate()
        {
            CheckUpdate(TimeSpan.FromHours(6));
        }

        // minGap: every 6 h in the background, or 1 h when the user opens the panel
        void CheckUpdate(TimeSpan minGap)
        {
            if (!S.CheckUpdates || upd != null || DateTime.Now - lastUpdateCheck < minGap) return;
            lastUpdateCheck = DateTime.Now;
            Task.Run(() => Updater.Latest()).ContinueWith(t => panel.BeginInvoke((Action)(() =>
            {
                if (t.Result == null || !Updater.IsNewer(t.Result.Version)) return;
                upd = t.Result; blink.Start(); RefreshNotice();
                if (S.Notify) icon.ShowBalloonTip(5000, "TempCleaner", L.S("upd_avail", upd.Version), ToolTipIcon.Info);
            })));
        }

        public async void InstallUpdate()
        {
            if (upd == null) return;
            blink.Stop(); panel.SetUpdate(null, false);
            icon.ShowBalloonTip(3000, "TempCleaner", L.S("upd_loading", upd.Version), ToolTipIcon.Info);
            try { var u = upd; await Task.Run(() => Updater.DownloadAndInstall(u)); icon.Visible = false; ExitThread(); }
            catch { icon.ShowBalloonTip(3000, "TempCleaner", L.S("upd_fail"), ToolTipIcon.Warning); blink.Start(); }
        }

        public TrayApp(Settings s, bool show)
        {
            S = s;
            panel = new Panel(this);
            var force = panel.Handle; // create the window now: it marshals background results to the UI thread
            icon.Icon = UI.TrayIcon(0); icon.Text = "TempCleaner"; icon.Visible = true;
            BuildMenu();
            icon.MouseClick += (o, e) => { if (e.Button == MouseButtons.Left && S.Popup) TogglePanel(); };
            ApplyWidget();
            SystemEvents.SessionEnding += (o, e) => { if (S.OnShutdown) Cleaner.Clean(S, "shutdown"); icon.Visible = false; };
            timer.Interval = S.CheckMinutes * 60000;
            timer.Tick += (o, e) =>
            {
                if (TaskbarWidget.FullscreenAppActive()) return; // full-screen game: do nothing until it is closed
                CheckSchedule(); Recount(); PromoteTrayIcon(); CheckUpdate(); CheckCs2();
            };
            CheckCs2();
            timer.Start();
            blink.Tick += (o, e) => { blinkOn = !blinkOn; panel.SetUpdate(upd, blinkOn); if (bar != null) bar.SetUpdate(upd != null && blinkOn); };
            var first = new System.Windows.Forms.Timer { Interval = 20000 }; // first update check shortly after start, not during boot
            first.Tick += (o, e) => { first.Stop(); CheckUpdate(); };
            first.Start();
            if (show) { panel.RenderLoading(); panel.ShowNearClock(); } // open at once with skeletons; the numbers arrive when the scan ends
            if (!(show && Program.SkelPreview)) Recount(); // --skel: keep the loading state for a screenshot
            var t = new System.Windows.Forms.Timer { Interval = 4000 };
            t.Tick += (o, e) => { t.Stop(); PromoteTrayIcon(); };
            t.Start();
            CheckSchedule();
        }

        void BuildMenu()
        {
            var m = new ContextMenuStrip();
            m.Items.Add(L.S("m_open"), null, (o, e) => TogglePanel());
            m.Items.Add(L.S("m_clean"), null, async (o, e) => { var r = await Task.Run(() => Cleaner.Clean(S, "manual")); Notify(r); Recount(); });
            m.Items.Add(L.S("m_settings"), null, (o, e) => OpenSettings());
            m.Items.Add(L.S("m_log"), null, (o, e) => Cleaner.OpenLog());
            m.Items.Add(L.S("m_about"), null, (o, e) => OpenSettings());
            m.Items.Add(new ToolStripSeparator());
            m.Items.Add(L.S("m_exit"), null, (o, e) => { icon.Visible = false; CloseWidget(); ExitThread(); });
            icon.ContextMenuStrip = m;
        }

        void CloseWidget()
        {
            var b = bar; bar = null;
            if (b != null && !b.IsDisposed) b.Close(); // Close() disposes the form and its position timer
        }

        void ApplyWidget()
        {
            if (S.TaskbarWidget && (bar == null || bar.IsDisposed))
            {
                var w = new TaskbarWidget(this); bar = w; // always a fresh widget: a closed one cannot be shown again
                w.FormClosed += (o, e) => { if (bar == w) bar = null; };
                w.Attach(); if (rep.Count > 0) w.SetData(rep.Sum(x => x.Value));
            }
            else if (!S.TaskbarWidget) CloseWidget();
        }

        public void TogglePanel()
        {
            if (panel.Visible) { panel.Hide(); return; }
            if (rep.Count == 0) panel.RenderLoading(); else panel.Render(rep);
            panel.ShowNearClock();
            Recount();
            CheckUpdate(TimeSpan.FromHours(1));
        }

        public void OpenSettings()
        {
            using (var f = new SettingsForm(S, false)) f.ShowDialog();
            L.Apply(S); BuildMenu(); ApplyWidget();
            timer.Interval = S.CheckMinutes * 60000;
            Recount();
        }

        void Notify(CleanResult r)
        {
            if (S.Notify) icon.ShowBalloonTip(3000, "TempCleaner", L.S("cleaned", r.Files, L.Size(r.Bytes)), ToolTipIcon.Info);
        }

        void CheckSchedule()
        {
            if (!S.ScheduleOn || DateTime.Now - S.LastClean < TimeSpan.FromMinutes(S.ScheduleMinutes)) return;
            if (TaskbarWidget.FullscreenAppActive()) return; // a game is running: clean on the next check after it
            Task.Run(() => Quiet.Run(() => Cleaner.Clean(S, "schedule"))).ContinueWith(t => panel.BeginInvoke((Action)(() => { Notify(t.Result); Recount(); })));
        }

        public void Recount(bool thenShow = false)
        {
            if (busy) return;
            busy = true;
            Task.Run(() => Quiet.Run(() => Cleaner.Report(S))).ContinueWith(t => panel.BeginInvoke((Action)(() =>
            {
                busy = false;
                if (t.IsFaulted) return;
                rep = t.Result;
                long total = rep.Sum(x => x.Value);
                var old = icon.Icon; icon.Icon = UI.TrayIcon(total); if (old != null) old.Dispose();
                string tip = L.S("tip", L.Size(total), Level.Text(total).ToLower());
                icon.Text = tip.Length > 63 ? tip.Substring(0, 63) : tip;
                if (bar != null) bar.SetData(total);
                RefreshNotice();
                if (panel.Visible) panel.Render(rep);
                if (thenShow) { panel.Render(rep); panel.ShowNearClock(); }
            })));
        }

        // Windows 11 hides new tray icons under "^"; show ours next to the clock once (the user can hide it again in Settings)
        void PromoteTrayIcon()
        {
            try
            {
                using (var root = Registry.CurrentUser.OpenSubKey(@"Control Panel\NotifyIconSettings"))
                {
                    if (root == null) return;
                    foreach (string n in root.GetSubKeyNames())
                        using (var k = root.OpenSubKey(n, true))
                        {
                            string p = k == null ? null : k.GetValue("ExecutablePath") as string;
                            if (p != null && string.Equals(Path.GetFullPath(p), Path.GetFullPath(Application.ExecutablePath), StringComparison.OrdinalIgnoreCase)
                                && k.GetValue("IsPromoted") == null)
                                k.SetValue("IsPromoted", 1, RegistryValueKind.DWord);
                        }
                }
            }
            catch { }
        }
    }

    static class Program
    {
        public const string Version = "1.1.0";
        public static bool SkelPreview;

        [STAThread]
        static void Main(string[] args)
        {
            // a crash goes to the log, not to the .NET error dialog
            Application.SetUnhandledExceptionMode(UnhandledExceptionMode.CatchException);
            Application.ThreadException += (o, e) => Cleaner.Log("error | " + e.Exception);
            AppDomain.CurrentDomain.UnhandledException += (o, e) => Cleaner.Log("error | " + e.ExceptionObject);
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            var a = new HashSet<string>(args.Select(x => x.ToLowerInvariant()));
            SkelPreview = a.Contains("--skel");

            if (a.Contains("--uninstall")) { Setup.Uninstall(); return; }
            if (a.Contains("--update"))    // started by the updater from %TEMP%: install over the old copy, keep settings, restart
            {
                Settings us = Settings.Load();
                Thread.Sleep(1500); // let the old copy exit
                Setup.Install(us);
                Process.Start(Setup.Exe);
                return;
            }
            if (a.Contains("--dry-run"))   // self-check: count junk without deleting, print to a file next to the exe
            {
                var r = Cleaner.Report(Settings.Load());
                File.WriteAllLines(Path.Combine(Path.GetDirectoryName(Application.ExecutablePath), "dry-run.txt"),
                    r.Select(x => x.Key + ": " + x.Value + " bytes"));
                return;
            }

            Settings s = Settings.Load();
            foreach (string arg in args) if (arg.StartsWith("--lang=", StringComparison.OrdinalIgnoreCase)) s.Lang = arg.Substring(7).ToLowerInvariant(); // preview in another language (for screenshots); never saved unless you press Save
            L.Apply(s);
            if (a.Contains("--settings")) { using (var f0 = new SettingsForm(s, false)) f0.ShowDialog(); return; } // preview of the settings window (does not touch the running copy)
            if (a.Contains("--thanks")) { using (var t = new ThanksForm(s.TaskbarWidget)) t.ShowDialog(); return; } // preview of the after-install window

            // first run from a download folder = setup wizard
            if (!Setup.IsInstalled && !a.Contains("--portable"))
            {
                var f = new SettingsForm(s, true);
                Application.Run(f);
                if (f.Done)
                {
                    using (var thanks = new ThanksForm(s.TaskbarWidget)) thanks.ShowDialog();
                    Process.Start(Setup.Exe, "--show");
                }
                return;
            }

            bool fresh;
            using (var mutex = new Mutex(true, @"Local\TempCleanerTray", out fresh))
            {
                if (!fresh && !a.Contains("--preview")) return; // --preview: second copy for testing the look
                try { foreach (var old in Directory.GetFiles(Path.Combine(Settings.Dir, "update"))) File.Delete(old); } catch { } // leftovers of a finished update
                try { Process.GetCurrentProcess().PriorityClass = ProcessPriorityClass.BelowNormal; } catch { } // games always get the CPU first
                Application.Run(new TrayApp(s, a.Contains("--show")));
            }
        }
    }
}
