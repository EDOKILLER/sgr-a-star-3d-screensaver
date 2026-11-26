@echo off
rem Sgr A* in 3D - salvaschermo per Windows - disinstallazione. (c) 2026 Edoardo Battistel
setlocal
set "DEST=%LOCALAPPDATA%\SgrA3DSalvaschermo"
taskkill /F /IM SgrA3D.scr >nul 2>&1
reg delete "HKCU\Control Panel\Desktop" /v SCRNSAVE.EXE /f >nul 2>&1
reg add "HKCU\Control Panel\Desktop" /v ScreenSaveActive /t REG_SZ /d 0 /f >nul
if exist "%DEST%" rmdir /s /q "%DEST%"
echo Salvaschermo tolto.
pause
