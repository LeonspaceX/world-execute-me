@echo off
setlocal
cd /d "%~dp0"

set "MSBUILD=C:\Program Files (x86)\Microsoft Visual Studio\2019\BuildTools\MSBuild\Current\Bin\MSBuild.exe"
if exist "%MSBUILD%" goto build

echo MSBuild was not found: %MSBUILD%
exit /b 1

:build
"%MSBUILD%" world-execute-me.sln /t:Build /p:Configuration=Debug /v:minimal
if errorlevel 1 exit /b %errorlevel%

set "OUTPUT=%~dp0bin\Debug"
if not exist "%OUTPUT%" mkdir "%OUTPUT%"

copy /y "%~dp0lyrics.json" "%OUTPUT%\lyrics.json" >nul
if errorlevel 1 exit /b %errorlevel%

copy /y "%~dp0wallpaper.png" "%OUTPUT%\wallpaper.png" >nul
if errorlevel 1 exit /b %errorlevel%

where ffmpeg >nul 2>nul
if errorlevel 1 (
    echo FFmpeg was not found in PATH.
    exit /b 1
)

ffmpeg -hide_banner -loglevel error -y -i "%~dp0audio.mp3" -c:a pcm_s16le "%OUTPUT%\audio.wav"
exit /b %errorlevel%
