@echo off
rem Sgr A* in 3D - salvaschermo per Windows 1.0 - installazione
rem Compila salvaschermo.cs con il compilatore C# che c'e' gia' in Windows (.NET Framework 4),
rem copia il salvaschermo e le pagine in %LOCALAPPDATA%\SgrA3DSalvaschermo e lo sceglie come
rem salvaschermo dell'utente (5 minuti). Non servono permessi di amministratore.
rem (c) 2026 Edoardo Battistel
setlocal
cd /d "%~dp0"
set "DEST=%LOCALAPPDATA%\SgrA3DSalvaschermo"
set "CSC=%WINDIR%\Microsoft.NET\Framework64\v4.0.30319\csc.exe"
if not exist "%CSC%" set "CSC=%WINDIR%\Microsoft.NET\Framework\v4.0.30319\csc.exe"
if not exist "%CSC%" (
  echo Non trovo il compilatore C# di Windows ^(.NET Framework 4^).
  goto fine
)
echo == 1/4 Chiudo un eventuale salvaschermo acceso
taskkill /F /IM SgrA3D.scr >nul 2>&1
if not exist "%DEST%" mkdir "%DEST%"
echo == 2/4 Compilo il salvaschermo
"%CSC%" /nologo /target:winexe /optimize+ /out:"%DEST%\SgrA3D.scr" /win32icon:icona.ico /reference:System.Windows.Forms.dll salvaschermo.cs
if errorlevel 1 (
  echo ERRORE nella compilazione: mandare questa finestra a Claude.
  goto fine
)
echo == 3/4 Copio le pagine
copy /y sgr_a_salvaschermo.html "%DEST%\" >nul
copy /y sgr_a_sfondo.html "%DEST%\" >nul
copy /y icona.ico "%DEST%\" >nul
copy /y LEGGIMI.txt "%DEST%\" >nul
echo == 4/4 Scelgo Sgr A* come salvaschermo (dopo 5 minuti)
for %%I in ("%DEST%\SgrA3D.scr") do set "CORTO=%%~sI"
reg add "HKCU\Control Panel\Desktop" /v SCRNSAVE.EXE /t REG_SZ /d "%CORTO%" /f >nul
reg add "HKCU\Control Panel\Desktop" /v ScreenSaveActive /t REG_SZ /d 1 /f >nul
reg add "HKCU\Control Panel\Desktop" /v ScreenSaveTimeOut /t REG_SZ /d 300 /f >nul
echo.
echo Fatto. Salvaschermo: %DEST%\SgrA3D.scr
echo Si apre ora la finestra "Impostazioni screen saver" di Windows:
echo  - controllare che sia scelto "SgrA3D", premere "Anteprima" per provarlo
echo    (si chiude muovendo il mouse), scegliere i minuti in "Attendi" e premere OK.
echo Pagina per lo sfondo animato con Lively Wallpaper: %DEST%\sgr_a_sfondo.html
start "" control desk.cpl,,@screensaver
:fine
echo.
pause
