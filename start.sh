#!/bin/bash

echo "========================================"
echo " CRM Медиацентр \"Полимер\" - Запуск"
echo "========================================"
echo ""

cd mediaProject

echo "Проверка .NET SDK..."
if ! command -v dotnet &> /dev/null; then
    echo ""
    echo "ОШИБКА: .NET SDK не установлен!"
    echo "Скачайте с: https://dotnet.microsoft.com/download/dotnet/8.0"
    exit 1
fi

dotnet --version

echo ""
echo "Запуск приложения..."
echo ""
echo "После запуска откройте браузер:"
echo "  http://localhost:5000"
echo "  или"
echo "  https://localhost:5001"
echo ""
echo "Для остановки нажмите Ctrl+C"
echo ""
echo "========================================"
echo ""

dotnet run
