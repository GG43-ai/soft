@echo off
set PORT=%1
if "%PORT%"=="" set PORT=5555
set DEV=127.0.0.1:%PORT%
set PKG=com.axlebolt.standoff2
mkdir tmp 2>nul
for /f "tokens=2 delims=:" %%p in ('adb -s %DEV% shell pm path %PKG%') do set APK=%%p
set APK=%APK:~1%
echo APK: %APK%
adb -s %DEV% pull "%APK%" tmp\base.apk
powershell -NoProfile -Command "Add-Type -A System.IO.Compression.FileSystem; $z=[IO.Compression.ZipFile]::OpenRead('tmp\base.apk'); foreach($e in $z.Entries){ if($e.FullName -match 'assets/.*\.(json|txt|bytes)$'){ $o='tmp\'+($e.FullName -replace '/','_'); [IO.Compression.ZipFileExtensions]::ExtractToFile($e,$o,$true) } }; $z.Dispose()"
powershell -NoProfile -Command "$names=@(); Get-ChildItem tmp -File | ForEach-Object { $t=[IO.File]::ReadAllText($_.FullName); [regex]::Matches($t,'\"(skin|name)\"\s*:\s*\"([^\"]{2,40})\"') | ForEach-Object { $names += $_.Groups[2].Value } }; $names | Sort-Object -Unique | ConvertTo-Json | Set-Content -Encoding utf8 items.json"
echo Готово: items.json
pause
