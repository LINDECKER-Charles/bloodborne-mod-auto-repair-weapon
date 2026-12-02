@echo off
rem Removes the mod from <game>-mods: only its own files; another mod's files it was built on are put back.
rem Double-click: finds Bloodborne among shadPS4's game folders by itself.
rem Not found? Drop the game folder shadPS4 runs (the one holding eboot.bin) on this file, or set "shadps4GameDir" in local.settings.json.
setlocal
if "%~1"=="" goto :configured
"%~dp0bb-repair-tool.exe" uninstall shadps4 --game "%~1"
goto :done
:configured
"%~dp0bb-repair-tool.exe" uninstall shadps4
:done
echo.
pause
