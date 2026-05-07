# Lab2_FIO

Лабораторная работа №2: юнит-тестирование проектов.

## Состав

- `OwnRegistration` - библиотека с методом проверки регистрации из лабораторной работы №1.
- `OwnRegistration.Tests` - xUnit-тесты для собственного проекта.
- `ExternalRegistration` - изученная внешняя реализация метода проверки регистрации.
- `ExternalRegistration.Tests` - xUnit-тесты для внешней реализации.
- `Lab2_UnitTesting_Report.docx` - отчет по лабораторной работе.
- `own-test-results.txt` - результат запуска тестов собственного проекта.
- `external-test-results.txt` - результат запуска тестов внешнего проекта.

## Запуск тестов

```powershell
dotnet test .\OwnRegistration.Tests\OwnRegistration.Tests.csproj
dotnet test .\ExternalRegistration.Tests\ExternalRegistration.Tests.csproj
```

## Статистика

- Собственный проект: 35 тестов, 35 пройдено, 0 не пройдено.
- Внешний проект: 38 тестов, 21 пройден, 17 не пройдено.
