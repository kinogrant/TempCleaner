# Security

**RU.** Нашли проблему безопасности (например, программа может удалить файл вне временных папок или обновление можно подменить)? Пожалуйста, не публикуйте подробности в открытом issue — напишите в Telegram [@kinogrant](https://t.me/kinogrant) или на [seozpru@gmail.com](mailto:seozpru@gmail.com). Отвечу в течение нескольких дней, исправление выйдет отдельной версией.

**EN.** Found a security problem (for example, the app could delete a file outside temporary folders, or an update could be replaced)? Please do not post the details in a public issue — write to Telegram [@kinogrant](https://t.me/kinogrant) or [seozpru@gmail.com](mailto:seozpru@gmail.com). I will reply within a few days; the fix will ship as a separate version.

Only the latest release is supported. Every release has `TempCleaner.exe.sha256` — check it with `(Get-FileHash .\TempCleaner.exe -Algorithm SHA256).Hash`.
