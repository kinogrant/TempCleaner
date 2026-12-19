# Builds dist\TempCleaner.exe from src\TempCleaner.cs (.NET Framework 4.8, no SDK needed).
# Uses the Roslyn compiler from Visual Studio / Build Tools.
$ErrorActionPreference = 'Stop'
$root = $PSScriptRoot
$fw = "$env:SystemRoot\Microsoft.NET\Framework64\v4.0.30319"
$csc = Get-ChildItem 'C:\Program Files*\Microsoft Visual Studio\*\*\MSBuild\Current\Bin\Roslyn\csc.exe' -ErrorAction SilentlyContinue | Select-Object -First 1 -ExpandProperty FullName
if (-not $csc) { throw 'Roslyn csc.exe not found: install "Visual Studio Build Tools" (C# compiler).' }
New-Item -ItemType Directory -Force "$root\dist" | Out-Null
$refs = 'System.dll','System.Core.dll','System.Drawing.dll','System.Windows.Forms.dll' | ForEach-Object { "/reference:$fw\$_" }
& $csc /nologo /target:winexe /optimize+ /langversion:latest /out:"$root\dist\TempCleaner.exe" `
  /win32icon:"$root\assets\app.ico" /resource:"$root\assets\icon.png",icon.png $refs "$root\src\TempCleaner.cs"
if ($LASTEXITCODE -ne 0) { throw "Build failed ($LASTEXITCODE)" }
# checksum for the in-app updater: upload TempCleaner.exe.sha256 next to TempCleaner.exe in every release
$hash = (Get-FileHash "$root\dist\TempCleaner.exe" -Algorithm SHA256).Hash.ToLower()
Set-Content -Path "$root\dist\TempCleaner.exe.sha256" -Value "$hash  TempCleaner.exe" -Encoding ascii -NoNewline
Get-Item "$root\dist\TempCleaner.exe", "$root\dist\TempCleaner.exe.sha256" | Select-Object Name, Length, LastWriteTime

