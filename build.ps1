# Builds dist\TempCleaner.exe from src\TempCleaner.cs (.NET Framework 4.8, no SDK needed).
# Uses the Roslyn compiler from Visual Studio / Build Tools.
$ErrorActionPreference = 'Stop'
$root = $PSScriptRoot
$fw = "$env:SystemRoot\Microsoft.NET\Framework64\v4.0.30319"
# Find the compiler with Microsoft's vswhere from its fixed install path, then check its Microsoft signature
$vswhere = Join-Path ${env:ProgramFiles(x86)} 'Microsoft Visual Studio\Installer\vswhere.exe'
if (-not (Test-Path $vswhere)) { throw 'vswhere.exe not found: install "Build Tools for Visual Studio" with the C# compiler.' }
$vs = & $vswhere -latest -products * -requires Microsoft.VisualStudio.Component.Roslyn.Compiler -property installationPath
$csc = Join-Path $vs 'MSBuild\Current\Bin\Roslyn\csc.exe'
if (-not $vs -or -not (Test-Path $csc)) { throw 'Roslyn csc.exe not found: install "Build Tools for Visual Studio" with the C# compiler.' }
$sig = Get-AuthenticodeSignature $csc
if ($sig.Status -ne 'Valid' -or $sig.SignerCertificate.Subject -notmatch 'O=Microsoft Corporation') { throw "csc.exe is not signed by Microsoft: $csc" }
New-Item -ItemType Directory -Force "$root\dist" | Out-Null
$refs = 'System.dll','System.Core.dll','System.Drawing.dll','System.Windows.Forms.dll' | ForEach-Object { "/reference:$fw\$_" }
& $csc /nologo /target:winexe /optimize+ /langversion:latest /out:"$root\dist\TempCleaner.exe" `
  /win32icon:"$root\assets\app.ico" /resource:"$root\assets\icon.png",icon.png $refs "$root\src\TempCleaner.cs"
if ($LASTEXITCODE -ne 0) { throw "Build failed ($LASTEXITCODE)" }
# checksum for the in-app updater: upload TempCleaner.exe.sha256 next to TempCleaner.exe in every release
$hash = (Get-FileHash "$root\dist\TempCleaner.exe" -Algorithm SHA256).Hash.ToLower()
Set-Content -Path "$root\dist\TempCleaner.exe.sha256" -Value "$hash  TempCleaner.exe" -Encoding ascii -NoNewline
Get-Item "$root\dist\TempCleaner.exe", "$root\dist\TempCleaner.exe.sha256" | Select-Object Name, Length, LastWriteTime

