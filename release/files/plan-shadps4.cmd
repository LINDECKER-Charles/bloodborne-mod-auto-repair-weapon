@echo off
rem Shows, without changing anything: the cost per use, the icon, the game found and the base of each file the mod would build.
rem Double-click: finds Bloodborne among shadPS4's game folders by itself.
rem Not found? Drop the game folder shadPS4 runs (the one holding eboot.bin) on this file, or set "shadps4GameDir" in local.settings.json.
setlocal
if "%~1"=="" goto :configured
"%~dp0bb-repair-tool.exe" plan shadps4 --game "%~1"
goto :done
:configured
"%~dp0bb-repair-tool.exe" plan shadps4
:done
echo.
pause
