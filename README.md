# HabitTracker - трекер привычек

Итоговый учебный проект по курсу «Разработка мобильных приложений на .NET MAUI».
Приложение для отслеживания ежедневных привычек на .NET MAUI (Android).
Позволяет создавать привычки, отмечать выполнение, следить за серией, прогрессом и статистикой.

## Возможности

- создание, редактирование и удаление привычек;
- ежедневная отметка выполнения и отмена отметки;
- расчёт текущей и эффективной серии, прогресса и статистики;
- сортировка и фильтрация списка привычек;
- светлая и тёмная тема, спокойная палитра;
- локальное хранение данных в SQLite.

## Требования

- .NET 10, .NET MAUI (`net10.0-android`);
- JetBrains Rider;
- Android-эмулятор или устройство;
- SQLite (`sqlite-net-pcl`);
- xUnit и coverlet для тестов и покрытия.

## Структура решения

| Проект | Назначение |
|---|---|
| `HabitTracker.Core` | модели, бизнес-правила и сервисы без зависимости от UI |
| `HabitTracker` | MAUI-приложение: страницы, ViewModel, хранение данных |
| `HabitTracker.Tests` | модульные тесты Core |

## Сборка и запуск

```powershell
dotnet build HabitTracker/HabitTracker.csproj -p:SkipTests=true
dotnet build -t:Run -f net10.0-android HabitTracker/HabitTracker.csproj
```

## Тесты

```powershell
dotnet test HabitTracker.Tests/HabitTracker.Tests.csproj
```

Покрытие строк проекта Core должно быть не ниже 80 % (фактически около 93 %).

## Проверка перед отправкой

В репозитории есть Git-хук `pre-push`: перед каждым `git push` он запускает тесты
`HabitTracker.Tests` в конфигурации Release. Если тесты падают, push прерывается.

Один раз после клонирования подключите хуки:

```powershell
git config core.hooksPath .githooks
```

## Непрерывная интеграция

GitHub Actions (`.github/workflows/tests.yml`) при каждом push в `main` или `develop`
и при каждом pull request в эти ветки собирает `HabitTracker.Core` и тесты на Ubuntu,
запускает их с проверкой покрытия и сохраняет артефакты `test-results` и `coverage`.

Само MAUI-приложение в CI не собирается: для него нужен Android SDK, поэтому
проверяются только Core и тесты.

## Документация

- Отчёт по практике `docs/report`.
- Скриншоты: `docs/images/`.
