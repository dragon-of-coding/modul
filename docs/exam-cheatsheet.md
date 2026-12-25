# Шпаргалка на экзамен: 30–35 минут (.NET 9, один проект, без XAML)

## 1. План по минутам

| Время | Что делать |
|---|---|
| 0–3 мин | Прочитать ТЗ, выписать все `–` и отдельно все `*`. Отметить, что запрещено на мобильной версии. |
| 3–6 мин | Скопировать папку готового варианта (например, `02-task-manager`), переименовать `.csproj`, `.sln`, namespace. |
| 6–12 мин | Модель (один короткий класс) и поля состояния. |
| 12–24 мин | `MainPage.UI.cs`: поля контролов, `BuildUI()`, `Content = layout;`. |
| 24–31 мин | `MainPage.Logic.cs`: обработчики, валидация, `switch`, ранние `return`. |
| 31–35 мин | Сборка Windows (и Android), пробный запуск, сверка с ТЗ по пунктам. |

## 2. Каркас

```csharp
// App.cs
using Microsoft.Maui;
using Microsoft.Maui.Controls;

namespace VariantName;

public class App : Application
{
    protected override Window CreateWindow(IActivationState activationState)
    {
        return new Window(new NavigationPage(new MainPage()));
    }
}
```

```csharp
// MainPage.UI.cs
using Microsoft.Maui.Controls;
using Microsoft.Maui.Devices;
using Microsoft.Maui.Graphics;

namespace VariantName
{
    public partial class MainPage : ContentPage
    {
        private Entry _valueEntry;
        private Label _resultLabel;
        private bool _isWindows;

        public MainPage()
        {
            _isWindows = DeviceInfo.Platform == DevicePlatform.WinUI;
            BuildUI();
        }

        private void BuildUI()
        {
            VerticalStackLayout layout = new VerticalStackLayout { Spacing = 10 };

            _valueEntry = new Entry { Placeholder = "Значение" };
            Button button = new Button { Text = "Рассчитать" };
            button.Clicked += OnCalculateClicked;
            _resultLabel = new Label();

            layout.Children.Add(_valueEntry);
            layout.Children.Add(button);
            layout.Children.Add(_resultLabel);

            if (_isWindows)
            {
                // сюда добавляем всё, что помечено в ТЗ звёздочкой
            }

            Content = layout;
        }
    }
}
```

```csharp
// MainPage.Logic.cs
using Microsoft.Maui.Controls;

namespace VariantName
{
    public partial class MainPage : ContentPage
    {
        private void OnCalculateClicked(object sender, EventArgs e)
        {
            _resultLabel.Text = "";
            // валидация -> ранний return; затем расчёт и вывод
        }
    }
}
```

## 3. Платформа: Windows или Android

Одна строка в конструкторе:

```csharp
_isWindows = DeviceInfo.Platform == DevicePlatform.WinUI;
```

И два приёма:

```csharp
// 1) Элемент создаётся только на десктопе
if (_isWindows)
{
    _termEntry = new Entry { Placeholder = "Срок возврата (дней)", Text = "14" };
    layout.Children.Add(_termEntry);
}

// 2) Страховка в обработчике, который на мобильном не должен работать
private void OnDeleteClicked(object sender, EventArgs e)
{
    if (!_isWindows) return;
    ...
}
```

## 4. Список с выбором (CollectionView)

```csharp
Grid layout = new Grid
{
    RowSpacing = 10,
    RowDefinitions =
    {
        new RowDefinition(GridLength.Auto),
        new RowDefinition(GridLength.Auto),
        new RowDefinition(GridLength.Star)   // список занимает остаток экрана
    }
};

_tasksView = new CollectionView { SelectionMode = SelectionMode.Single };
_tasksView.ItemsSource = _tasks;              // ObservableCollection<TaskItem>
_tasksView.ItemTemplate = new DataTemplate(() =>
{
    Label label = new Label();
    label.SetBinding(Label.TextProperty, "DisplayText");
    return label;
});

Grid.SetRow(_tasksView, 2);
layout.Children.Add(_tasksView);
```

- Выбранный элемент: `TaskItem selected = _tasksView.SelectedItem as TaskItem; if (selected == null) return;`
- После изменения модели перезаписать элемент, чтобы обновился текст:
  ```csharp
  int index = _tasks.IndexOf(selected);
  _tasks[index] = selected;
  _tasksView.SelectedItem = selected;
  ```
- Список не класть внутрь `ScrollView`.
- Модель для списка: одно свойство `DisplayText`, которое собирает строку из полей.

## 5. Платформенные мелочи MAUI 9

- `DatePicker.Date` имеет тип `DateTime?`:
  ```csharp
  DateTime date = _datePicker.Date is DateTime d ? d.Date : DateTime.Today;
  ```
- `CheckBox.IsChecked` имеет тип `bool?`:
  ```csharp
  if (_checks[i].IsChecked == true) ...
  ```
- `CheckBox` не имеет `Content`: подпись — отдельный `Label` рядом в `HorizontalStackLayout`.
- `Picker`: `ItemsSource = массив строк;` затем `SelectedIndex = ...` (`-1` — ничего не выбрано). Событие — `SelectedIndexChanged`.
- `CollectionView` без данных и `SelectedItem = null` не падают.
- Таймер на десктопе:
  ```csharp
  _timer = Dispatcher.CreateTimer();
  _timer.Tick += OnTimerTick;
  // запуск: _timer.Interval = TimeSpan.FromSeconds(seconds); _timer.Start();
  // стоп:   _timer.Stop();
  ```
- Цвета — только если прямо требуются в ТЗ (светофор, «визуально отличается»). Для ошибок достаточно `Label { TextColor = Colors.Red }`.

## 6. Разбор чисел

```csharp
// Целое положительное
if (!int.TryParse((text ?? "").Trim(), out int value) || value <= 0) { ... }

// Неотрицательное дробное (точка или запятая)
string s = (text ?? "").Trim().Replace(',', '.');
if (!decimal.TryParse(s, NumberStyles.AllowDecimalPoint, CultureInfo.InvariantCulture, out decimal number)) { ... }

// Дробное со знаком (температура, калькулятор)
decimal.TryParse(s, NumberStyles.AllowLeadingSign | NumberStyles.AllowDecimalPoint,
    CultureInfo.InvariantCulture, out decimal signedValue);
```

- Для денег/сумм — `decimal`, для площадей/периметров — `decimal`; для ИМТ, топлива, температур — `double`.
- Не более двух знаков после запятой: `decimal.Round(amount, 2) != amount`.
- Переполнение: `try { ... } catch (OverflowException) { _errorLabel.Text = "Слишком большие значения"; return; }`.
- Деление на ноль проверять до операции.
- При ошибке очищать метку результата и писать причину в отдельную метку ошибки.

## 7. Форматирование

```csharp
result.ToString("0.00")          // два знака: ИМТ, топливо, температура
result.ToString("0.##########")  // без лишних нулей: конвертеры, площади
(100.0 * total / goal).ToString("0.#") // процент
```

## 8. Финальный чек-лист по ТЗ

- [ ] Все пункты `–` реализованы.
- [ ] Все пункты `*` есть на Windows и отсутствуют/не работают на Android.
- [ ] Начальное состояние при запуске соответствует ТЗ (цвет, список, дата, диапазон, счётчик, направление перевода).
- [ ] Некорректный ввод не меняет данные и показывает понятную ошибку.
- [ ] Пустой выбор в списке ничего не ломает и не меняет список.
- [ ] Проверены границы: `0`, отрицательные, пустая строка, дробное там, где нельзя, минимум/максимум.
- [ ] После успешного действия поля/результат ведут себя по ТЗ (очистка, сброс, сохранение).
- [ ] Сборка Windows и Android проходит без ошибок.
