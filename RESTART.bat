@echo off
chcp 65001 >nul
cls
echo ========================================
echo    ПЕРЕЗАПУСК ПРИЛОЖЕНИЯ
echo ========================================
echo.
echo Остановка текущего процесса...
taskkill /F /IM dotnet.exe 2>nul
timeout /t 2 /nobreak >nul
echo.
echo Запуск приложения...
cd mediaProject
start cmd /k "dotnet run"
timeout /t 3 /nobreak >nul
echo.
echo ========================================
echo    ПРИЛОЖЕНИЕ ЗАПУЩЕНО!
echo ========================================
echo.
echo Откройте браузер в режиме ИНКОГНИТО:
echo Ctrl+Shift+N
echo.
echo Перейдите на:
echo http://localhost:5000
echo.
echo ========================================
pause
