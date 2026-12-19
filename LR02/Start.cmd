@echo off
chcp 65001 >nul
cd /d "%~dp0"
echo Лабораторная работа 2. Требуется .NET 10 SDK.
dotnet build LR02.slnx -c Release || goto failed
echo.
echo Часть 1. Интерфейсы
dotnet run --project Interfaces -c Release --no-build || goto failed
echo.
echo Часть 2. Репозиторий
dotnet run --project RepositoryDemo -c Release --no-build || goto failed
echo.
echo Часть 3. REST API
dotnet run --project UserApi -c Release --no-build -- --demo || goto failed
echo.
echo Демонстрация завершена.
pause
exit /b 0
:failed
echo Проверьте сообщения выше. Для первой сборки нужен доступ к NuGet.
pause
exit /b 1
