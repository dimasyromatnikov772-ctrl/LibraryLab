@echo off
chcp 65001 >nul
cd /d "%~dp0"
where dotnet >nul 2>nul
if errorlevel 1 (
  echo Для запуска нужен .NET 10 SDK. Страница загрузки https://dotnet.microsoft.com/download/dotnet/10.0
  pause
  exit /b 1
)
dotnet run --project Library.UI
if errorlevel 1 (
  echo Не удалось запустить проект. Проверьте .NET 10 SDK и подключение к NuGet.
  pause
  exit /b 1
)
echo.
echo Все пять проверок выполнены.
pause
