using System.Globalization;
using Microsoft.Maui.Controls;

namespace PerimeterCalculator
{
    public partial class MainPage : ContentPage
    {
        private string[] _figures = { "Квадрат", "Прямоугольник", "Треугольник" };
        private string[] _formulas = { "P = 4 * a", "P = 2 * (a + b)", "P = a + b + c" };

        private void OnFigureChanged(object sender, EventArgs e)
        {
            int index = _figurePicker.SelectedIndex;
            if (index < 0) return;

            _labelA.Text = "Сторона a";
            _labelB.Text = "Сторона b";
            _labelC.Text = "Сторона c";
            _labelB.IsVisible = index >= 1;
            _entryB.IsVisible = index >= 1;
            _labelC.IsVisible = index == 2;
            _entryC.IsVisible = index == 2;

            _entryA.Text = "";
            _entryB.Text = "";
            _entryC.Text = "";
            _resultLabel.Text = "";
            _errorLabel.Text = "";

            if (_isWindows) _formulaLabel.Text = "Формула: " + _formulas[index];
        }

        // Пример для ПК 1.5 (в сборке не участвует): «плохой» вариант того же метода.
        // Минусы: у каждой фигуры своя ветка с повторной проверкой полей,
        // double.Parse без TryParse, проверка треугольника — длинным условием в ветке.
        // private void OnCalculateClicked(object sender, EventArgs e)
        // {
        //     _errorLabel.Text = "";
        //     if (_figurePicker.SelectedIndex == 0)
        //     {
        //         double a = double.Parse(_entryA.Text.Replace(',', '.'));
        //         if (a > 0) _resultLabel.Text = "Периметр: " + (4 * a);
        //         else _errorLabel.Text = "Введите положительные числа";
        //     }
        //     else
        //     {
        //         if (_figurePicker.SelectedIndex == 1)
        //         {
        //             double a = double.Parse(_entryA.Text.Replace(',', '.'));
        //             double b = double.Parse(_entryB.Text.Replace(',', '.'));
        //             if (a > 0 && b > 0) _resultLabel.Text = "Периметр: " + (2 * (a + b));
        //             else _errorLabel.Text = "Введите положительные числа";
        //         }
        //         else
        //         {
        //             double a = double.Parse(_entryA.Text.Replace(',', '.'));
        //             double b = double.Parse(_entryB.Text.Replace(',', '.'));
        //             double c = double.Parse(_entryC.Text.Replace(',', '.'));
        //             if (a > 0 && b > 0 && c > 0 && a + b > c && a + c > b && b + c > a)
        //                 _resultLabel.Text = "Периметр: " + (a + b + c);
        //             else _errorLabel.Text = "Ошибка";
        //         }
        //     }
        // }
        // Хорошо: TryParsePositive с ранним return, switch по фигуре,
        // проверка треугольника вынесена в понятное отдельное условие.

        private void OnCalculateClicked(object sender, EventArgs e)
        {
            _errorLabel.Text = "";
            _resultLabel.Text = "";

            int index = _figurePicker.SelectedIndex;
            if (!TryParsePositive(_entryA.Text, out decimal a))
            {
                _errorLabel.Text = "Введите положительные числа";
                return;
            }

            decimal perimeter;
            try
            {
                switch (index)
                {
                    case 0:
                        perimeter = 4 * a;
                        break;
                    case 1:
                        if (!TryParsePositive(_entryB.Text, out decimal b))
                        {
                            _errorLabel.Text = "Введите положительные числа";
                            return;
                        }
                        perimeter = 2 * (a + b);
                        break;
                    case 2:
                        if (!TryParsePositive(_entryB.Text, out decimal sideB) || !TryParsePositive(_entryC.Text, out decimal c))
                        {
                            _errorLabel.Text = "Введите положительные числа";
                            return;
                        }
                        if (a + sideB <= c || a + c <= sideB || sideB + c <= a)
                        {
                            _errorLabel.Text = "Треугольник с такими сторонами не существует";
                            return;
                        }
                        perimeter = a + sideB + c;
                        break;
                    default:
                        return;
                }
            }
            catch (OverflowException)
            {
                _errorLabel.Text = "Слишком большие значения";
                return;
            }

            _resultLabel.Text = "Периметр: " + perimeter.ToString("0.##########");
        }

        private bool TryParsePositive(string text, out decimal value)
        {
            value = 0;
            string s = (text ?? "").Trim().Replace(',', '.');
            return decimal.TryParse(s, NumberStyles.AllowDecimalPoint, CultureInfo.InvariantCulture, out value) && value > 0;
        }
    }
}
