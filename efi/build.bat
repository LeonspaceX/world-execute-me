@echo off
setlocal
cd /d "%~dp0"

set "VCVARS=C:\Program Files (x86)\Microsoft Visual Studio\2019\BuildTools\VC\Auxiliary\Build\vcvars64.bat"
if exist "%VCVARS%" goto found

echo vcvars64.bat not found: %VCVARS%
exit /b 1

:found

call "%VCVARS%" >nul
if errorlevel 1 exit /b 1

if not exist "obj" mkdir "obj"
if not exist "output" mkdir "output"

cl /nologo /c /O1 /GS- /W3 /Fo"obj\payload.obj" payload.c
if errorlevel 1 exit /b 1

link /nologo /entry:efi_main /subsystem:EFI_APPLICATION /nodefaultlib /machine:x64 /out:"output\BOOTX64.EFI" "obj\payload.obj"
if errorlevel 1 exit /b 1

echo Built output\BOOTX64.EFI
exit /b 0
