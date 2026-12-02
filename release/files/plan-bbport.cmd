@echo off
rem Shows, without changing anything: the cost per use, the icon, the folders found, the layers of bbport's last start and the base of each file the mod would build.
rem Double-click: finds bbport by itself, near the game its launcher plays.
rem Elsewhere? Drop your bbport folder (the one holding Bloodborne.exe) on this file, or set "bbportDir" in local.settings.json.
setlocal
if "%~1"=="" goto :configured
"%~dp0bb-repair-tool.exe" plan bbport --bbport "%~1"
goto :done
:configured
"%~dp0bb-repair-tool.exe" plan bbport
:done
echo.
pause
