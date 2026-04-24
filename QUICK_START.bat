@echo off
chcp 65001 >nul
cls
echo ========================================
echo  ?? Медиацентр "Полимер" - Быстрый старт
echo ========================================
echo.
echo ? Все файлы исправлены!
echo.
echo ?? Инструкция:
echo.
echo 1. Остановите старое приложение (Ctrl+C)
echo 2. Запустите это приложение
echo 3. Откройте http://localhost:5000
echo 4. Нажмите Ctrl+Shift+R для очистки кэша
echo.
echo ========================================
echo.
pause
echo.
echo Запуск приложения...
echo.

cd mediaProject
dotnet run

pause
