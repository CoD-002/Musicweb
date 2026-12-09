@echo off
chcp 65001 >nul
title MusicStream - Launcher

echo ========================================
echo  MusicStream - Автоматический запуск
echo ========================================
echo.

REM Добавление PostgreSQL и .NET в PATH, если не заданы
if exist "C:\Program Files\PostgreSQL\18\bin" set "PATH=%PATH%;C:\Program Files\PostgreSQL\18\bin"
if exist "C:\Program Files\PostgreSQL\17\bin" set "PATH=%PATH%;C:\Program Files\PostgreSQL\17\bin"
if exist "C:\Program Files\PostgreSQL\16\bin" set "PATH=%PATH%;C:\Program Files\PostgreSQL\16\bin"
if exist "C:\Program Files\dotnet" set "PATH=%PATH%;C:\Program Files\dotnet"

set "PGPASSWORD=postgres"

REM Проверка PostgreSQL
echo [1/5] Проверка PostgreSQL...
pg_isready -h localhost -p 5432 -U postgres >nul 2>&1
if errorlevel 1 (
    echo ОШИБКА: PostgreSQL не запущен или недоступен.
    echo Убедитесь, что служба PostgreSQL запущена ^(postgresql-x64-16 / 17 / 18^).
    pause
    exit /b 1
)
echo PostgreSQL доступен.

REM Создание базы данных
echo [2/5] Проверка/создание базы данных musicstream...
psql -h localhost -p 5432 -U postgres -d postgres -c "SELECT 1 FROM pg_database WHERE datname='musicstream'" | findstr "1" >nul
if errorlevel 1 (
    echo Создание базы данных musicstream...
    psql -h localhost -p 5432 -U postgres -d postgres -c "CREATE DATABASE musicstream;"
    if errorlevel 1 (
        echo ОШИБКА: Не удалось создать базу данных.
        pause
        exit /b 1
    )
    echo База данных создана.
) else (
    echo База данных уже существует.
)

REM Проверка .NET runtime / SDK
echo [3/5] Проверка .NET 8...
dotnet --list-runtimes | findstr "Microsoft.NETCore.App 8." >nul
if errorlevel 1 (
    echo ОШИБКА: .NET 8 runtime не найден.
    echo Установите .NET 8 Runtime или SDK.
    pause
    exit /b 1
)
echo .NET 8 найден.

REM Сборка и запуск API
echo [4/5] Сборка и запуск API (ASP.NET Core)...
cd /d "%~dp0MusicStream.Api"
dotnet --list-sdks | findstr "^8\." >nul
if not errorlevel 1 (
    dotnet build -c Debug >nul
)
if not exist "bin\Debug\net8.0\MusicStream.Api.dll" (
    echo ОШИБКА: Собраный API не найден (bin\Debug\net8.0\MusicStream.Api.dll).
    echo Установите .NET 8 SDK с https://dotnet.microsoft.com/download/dotnet/8.0
    pause
    exit /b 1
)

echo.
echo ========================================
echo  API запускается на http://localhost:5000
echo  Swagger UI: http://localhost:5000/swagger
echo ========================================
echo.
echo ВАЖНО: Получите Jamendo Client ID на https://devportal.jamendo.com
echo и укажите его в appsettings.Development.json -> Jamendo:ClientId
echo.
echo ВАЖНО: Пароль PostgreSQL для пользователя postgres должен быть "postgres"
echo (или обновите ConnectionStrings:Default в appsettings.Development.json)
echo.

set ASPNETCORE_ENVIRONMENT=Development
start "MusicStream API" cmd /k "dotnet MusicStream.Api.dll --urls http://localhost:5000"

REM Даем время API запуститься
timeout /t 3 >nul

REM Запуск клиента
echo [5/5] Установка зависимостей и запуск клиента (React + Vite)...
cd /d "%~dp0MusicStream.Client"
if not exist "node_modules" (
    echo Установка npm-пакетов (первый запуск)...
    npm install
    if errorlevel 1 (
        echo ОШИБКА: npm install не удался.
        pause
        exit /b 1
    )
)

echo.
echo ========================================
echo  Клиент запускается на http://localhost:5173
echo ========================================
echo.

start "MusicStream Client" cmd /k "npm run dev"

echo.
echo Готово! Оба процесса запущены в отдельных окнах.
echo.
echo - API: http://localhost:5000 (Swagger: /swagger)
echo - Клиент: http://localhost:5173
echo.
echo Администратор по умолчанию: [EMAIL_1] / Admin123!
echo.
pause