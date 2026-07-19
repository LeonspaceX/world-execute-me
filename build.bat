@echo off
setlocal
cd /d "%~dp0"

set "MSBUILD=C:\Program Files (x86)\Microsoft Visual Studio\2019\BuildTools\MSBuild\Current\Bin\MSBuild.exe"
if exist "%MSBUILD%" goto build

echo MSBuild was not found: %MSBUILD%
exit /b 1

:build
"%MSBUILD%" world-execute-me.sln /t:Build /p:Configuration=Debug /v:minimal
exit /b %errorlevel%
