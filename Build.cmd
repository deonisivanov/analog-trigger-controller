@echo off
cd /d "%~dp0"
dotnet run --project Tests -c Release || goto fail
dotnet publish App -c Release -r win-x64 --self-contained true -o dist || goto fail
echo Ready: dist\AnalogTriggerController.exe
pause
exit /b 0
:fail
echo Build failed. Check .NET 10 SDK and NuGet access.
pause
exit /b 1
