@echo off
set PORT=%1
if "%PORT%"=="" set PORT=5555
adb kill-server
adb start-server
adb connect 127.0.0.1:%PORT%
adb devices
adb -s 127.0.0.1:%PORT% shell getprop ro.product.model
pause
