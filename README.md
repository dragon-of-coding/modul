# Модульный экзамен: 19 вариантов на C# + .NET MAUI (.NET 9)

Готовые решения под **Windows и Android** в максимально простом «студенческом» стиле: без XAML, без лишних проектов и библиотек. Всё рассчитано на то, чтобы успеть написать и запустить за 30–35 минут на экзамене.

## Что в каждом варианте

Один проект MAUI (`.csproj` в корне папки варианта) на **.NET 9**:

```text
variants/02-task-manager/
  TaskManager.sln
  TaskManager.csproj
  global.json              # закрепляет .NET 9
  App.cs                   # создание окна
  MauiProgram.cs           # запуск MAUI
  MainPage.UI.cs           # интерфейс: поля и BuildUI()
  MainPage.Logic.cs        # обработчики и логика
  TaskItem.cs              # короткая модель (если нужна)
  Platforms/               # стандартные файлы Android/Windows из шаблона
  Resources/               # иконка и заставка
  Properties/
```

Правила стиля:

- интерфейс только на C#, без XAML;
- только базовые элементы: `VerticalStackLayout`, `HorizontalStackLayout`, `Grid`, `Button`, `Entry`, `Label`, `Picker`, `CheckBox`, `DatePicker`, `CollectionView`, `ScrollView`;
- различие платформ — одной строкой: `_isWindows = DeviceInfo.Platform == DevicePlatform.WinUI;`;
- всё, что помечено в ТЗ `*`, добавляется только при `_isWindows`; на мобильной версии этих элементов нет;
- списки — стандартный `CollectionView` + `DataTemplate` с одним `Label`, привязанным к `DisplayText`;
- никаких `readonly`, `sealed`, `protected`, `StringBuilder`, LINQ; только `public` и `private`.

## Требования

- Visual Studio 2022 с рабочей нагрузкой «Разработка приложений .NET MAUI» (.NET 9)
  или .NET 9 SDK с workload `maui-windows` и `maui-android`;
- для Android — эмулятор/устройство с API 24+.

## Запуск

В Visual Studio: открыть `<Name>.sln` (или `<Name>.csproj`), выбрать Windows Machine или Android-эмулятор, нажать F5.

Из командной строки:

```powershell
# Windows
dotnet build variants/02-task-manager/TaskManager.csproj -f net9.0-windows10.0.19041.0
dotnet build variants/02-task-manager/TaskManager.csproj -f net9.0-windows10.0.19041.0 -t:Run

# Android
dotnet build variants/02-task-manager/TaskManager.csproj -f net9.0-android -t:Run

# Проверить все 19 вариантов (Windows + Android)
./scripts/check-all.ps1
```

## Варианты

| № | Приложение | Папка | Ключевая логика | Только Windows (`*`) |
|---|---|---|---|---|
| 1 | Светофор | `variants/01-traffic-light` | цикл цветов, таймер 1–60 с | авторежим, интервал |
| 2 | Управление задачами | `variants/02-task-manager` | JSON в `AppDataDirectory`, валидация | выбор, «Выполнено», «Удалить» |
| 3 | Вызов такси | `variants/03-taxi-order` | адреса, нормализация, телефон | поле телефона и его проверка |
| 4 | Трекер упражнений | `variants/04-fitness-tracker` | уникальные названия, счётчики | «Сбросить», «Удалить» |
| 5 | Купюрообменник | `variants/05-cash-exchange` | жадный алгоритм, расчёт в `decimal` | история расчётов |
| 6 | Учёт воды | `variants/06-water-tracker` | сумма, норма, процент | норма и процент |
| 7 | Личные расходы | `variants/07-expense-calculator` | категории, сортировка по дате | удаление выбранной записи |
| 8 | Список дел | `variants/08-todo-list` | текст 1–100 символов | «Выполнено» и статус |
| 9 | Калькулятор | `variants/09-calculator` | 4 операции, переполнение, деление на 0 | `*`, `/`, «Сброс» |
| 10 | Викторина | `variants/10-quiz` | 5 вопросов, состояние игры | игра и итоги; Android — просмотр ответов |
| 11 | Угадай число | `variants/11-guess-number` | диапазон, попытки, случайное число | свои границы, счётчик попыток |
| 12 | Конвертер массы | `variants/12-mass-converter` | коэффициенты г/кг/ц/т | выбор единиц, «Сброс» |
| 13 | Карточка читателя | `variants/13-reader-card` | даты, срок возврата | срок, дата возврата, «Очистить» |
| 14 | Расход топлива | `variants/14-fuel-calculator` | расход, стоимость, 2 знака | цена, стоимость поездки и 1 км, «Очистить» |
| 15 | Площадь фигуры | `variants/15-area-calculator` | 5 фигур, формулы, поля по фигуре | формула |
| 16 | Калькулятор ИМТ | `variants/16-bmi-calculator` | ИМТ и категории по шкале | единицы роста, категория |
| 17 | Перевод величин | `variants/17-unit-converter` | масса и расстояние, коэффициенты | категории, «Перевести»; Android — масса и автопересчёт |
| 18 | Конвертер температур | `variants/18-temperature-converter` | °C ↔ °F, история | кнопка и история; Android — автопересчёт |
| 19 | Расчёт периметра | `variants/19-perimeter-calculator` | 3 фигуры, неравенства треугольника | формула |

## Как быстро начать новый вариант на экзамене

1. Скопировать папку любого варианта (например, `02-task-manager`) и переименовать под свой вариант.
2. Переименовать `.csproj` и `.sln`, в `.csproj` поменять `RootNamespace`, `ApplicationTitle`, `ApplicationId`.
3. В `App.cs`, `MauiProgram.cs`, `Platforms/Android/*.cs`, `Platforms/Windows/App.cs` заменить имя namespace на новое.
4. Переписать `MainPage.UI.cs`, `MainPage.Logic.cs` и модель по своему ТЗ.

## Документация для подготовки

- [`xunit-template/`](xunit-template/README.md) — отдельный шаблон xUnit-тестов (11 тестов на типовые проверки, запуск `dotnet test`).
- [`docs/profiling-and-complexity.md`](docs/profiling-and-complexity.md) — отладка, Debug/Trace, Stopwatch, профилировщик Visual Studio и подсчёт сложности алгоритма (Big O).
- [`docs/exam-cheatsheet.md`](docs/exam-cheatsheet.md) — план на 30–35 минут, шаблоны кода и частые грабли.
- [`docs/criteria-checklist.md`](docs/criteria-checklist.md) — что показать преподавателю по ПК 1.1–1.6.
- [`scripts/check-all.ps1`](scripts/check-all.ps1) — повторная сборка всех 19 вариантов под Windows и Android.

## Проверка

Проверено локально на .NET SDK 9.0.321, MAUI 9.0.0:

- все 19 вариантов собираются под Windows — 0 ошибок, 0 предупреждений;
- все 19 вариантов собираются под Android — 0 ошибок, 0 предупреждений;
- все 19 Windows-приложений запущены и остаются активными (smoke-тест).

Android-приложения собраны, но на эмуляторе/устройстве не запускались — для запуска нужен эмулятор или подключённый телефон.
