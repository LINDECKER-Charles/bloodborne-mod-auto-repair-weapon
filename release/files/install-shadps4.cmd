@echo off
rem Builds the mod on the files shadPS4 loads (game, update, other mods in <game>-mods) and installs it into <game>-mods.
rem Double-click: finds Bloodborne among shadPS4's game folders by itself.
rem Not found? Drop the game folder shadPS4 runs (the one holding eboot.bin) on this file, or set "shadps4GameDir" in local.settings.json.
setlocal
if "%~1"=="" goto :configured
"%~dp0bb-repair-tool.exe" install shadps4 --game "%~1"
goto :done
:configured
"%~dp0bb-repair-tool.exe" install shadps4
:done
echo.
pause
