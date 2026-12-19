@echo off
setlocal
set "SEVEN_ZIP="
for /f "delims=" %%I in ('where 7z.exe 2^>nul') do if not defined SEVEN_ZIP set "SEVEN_ZIP=%%I"
if not defined SEVEN_ZIP if exist "C:\Program Files\7-Zip\7z.exe" set "SEVEN_ZIP=C:\Program Files\7-Zip\7z.exe"
if not defined SEVEN_ZIP (
    echo 7-Zip was not found in PATH or C:\Program Files\7-Zip.
    exit /b 1
)

cd src\bin\Release
if not exist "Input Devices" mkdir "Input Devices"
copy "Kusaanko.NumerousControllerInterface.dll" "Input Devices" /Y
"%SEVEN_ZIP%" a NumerousControllerInterface.zip "Input Devices" LibUsbDotNet.dll
cd ..\..\..\
if not exist "bin" mkdir "bin"
copy "src\bin\Release\NumerousControllerInterface.zip" "bin" /Y
del "src\bin\Release\NumerousControllerInterface.zip"
cd Installer\bin\Release
"%SEVEN_ZIP%" a NumerousControllerInterfaceInstaller.zip NumerousControllerInterfaceInstaller.exe NumerousControllerInterfaceInstaller.exe.config
cd ..\..\..\
copy "Installer\bin\Release\NumerousControllerInterfaceInstaller.zip" "bin" /Y
del "Installer\bin\Release\NumerousControllerInterfaceInstaller.zip"
"%SEVEN_ZIP%" a bin/NumerousControllerInterfaceInstaller.zip library_license.txt
"%SEVEN_ZIP%" a bin/NumerousControllerInterface.zip library_license.txt
"%SEVEN_ZIP%" a bin/NumerousControllerInterfaceInstaller.zip LICENSE
"%SEVEN_ZIP%" a bin/NumerousControllerInterface.zip LICENSE
pause
