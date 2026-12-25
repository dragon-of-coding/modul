using System.Globalization;
using Microsoft.Maui.Controls;

namespace AreaCalculator
{
    public partial class MainPage : ContentPage
    {
        private string[] _figures = { "Прямоугольник", "Треугольник", "Параллелограмм", "Трапеция", "Ромб" };
        private string[] _namesA = { "Сторона a", "Основание a", "Основание a", "Основание a", "Диагональ d1" };
        private string[] _namesB = { "Сторона b", "Высота h", "Высота h", "Основание b", "Диагональ d2" };
        private string[] _formulas = { "S = a * b", "S = a * h / 2", "S = a * h", "S = (a + b) * h / 2", "S = d1 * d2 / 2" };

        private void OnFigureChanged(object sender, EventArgs e)
        {
            int index = _figurePicker.SelectedIndex;
            if (index < 0) return;

            _labelA.Text = _namesA[index];
            _labelB.Text = _namesB[index];
            _labelC.Text = "Высота h";
            _labelC.IsVisible = index == 3;
            _entryC.IsVisible = index == 3;

            _entryA.Text = "";
            _entryB.Text = "";
            _entryC.Text = "";
            _resultLabel.Text = "";
            _errorLabel.Text = "";

            if (_isWindows) _formulaLabel.Text = "Формула: " + _formulas[index];
        }

        // Пример для ПК 1.5 (в сборке не участвует): «плохой» вариант того же метода.
        // Минусы: для каждой фигуры свой блок с повторным разбором полей,
        // глубокие вложенные if, double.Parse падает на пустом вводе.
        // private void OnCalculateClicked(object sender, EventArgs e)
        // {
        //     _errorLabel.Text = "";
        //     double a = double.Parse(_entryA.Text.Replace(',', '.'));
        //     double b = double.Parse(_entryB.Text.Replace(',', '.'));
        //     if (_figurePicker.SelectedIndex == 0)
        //     {
        //         if (a > 0 && b > 0) _resultLabel.Text = "Площадь: " + (a * b);
        //         else _errorLabel.Text = "Введите положительные числа";
        //     }
        //     else
        //     {
        //         if (_figurePicker.SelectedIndex == 1)
        //         {
        //             if (a > 0 && b > 0) _resultLabel.Text = "Площадь: " + (a * b / 2);
        //             else _errorLabel.Text = "Введите положительные числа";
        //         }
        //         // и так ещё три фигуры; у трапеции свой отдельный разбор _entryC
        //     }
        // }
        // Хорошо: TryParsePositive с ранним return, switch по фигуре,
        // одна проверка на все фигуры, переполнение обрабатывается.

        private void OnCalculateClicked(object sender, EventArgs e)
        {
            _errorLabel.Text = "";
            _resultLabel.Text = "";

            int index = _figurePicker.SelectedIndex;
            if (!TryParsePositive(_entryA.Text, out decimal a) || !TryParsePositive(_entryB.Text, out decimal b))
            {
                _errorLabel.Text = "Введите положительные числа";
                return;
            }

            decimal area;
            try
            {
                switch (index)
                {
                    case 0:
                        area = a * b;
                        break;
                    case 1:
                        area = a * b / 2;
                        break;
                    case 2:
                        area = a * b;
                        break;
                    case 3:
                        if (!TryParsePositive(_entryC.Text, out decimal h))
                        {
                            _errorLabel.Text = "Введите положительные числа";
                            return;
                        }
                        area = (a + b) * h / 2;
                        break;
                    case 4:
                        area = a * b / 2;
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

            _resultLabel.Text = "Площадь: " + area.ToString("0.##########") + " кв. ед.";
        }

        private bool TryParsePositive(string text, out decimal value)
        {
            value = 0;
            string s = (text ?? "").Trim().Replace(',', '.');
            return decimal.TryParse(s, NumberStyles.AllowDecimalPoint, CultureInfo.InvariantCulture, out value) && value > 0;
        }
    }
}
