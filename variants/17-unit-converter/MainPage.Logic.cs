using System.Globalization;
using Microsoft.Maui.Controls;

namespace UnitConverter
{
    public partial class MainPage : ContentPage
    {
        private string[] _categories = { "Масса", "Расстояние" };
        private string[] _massUnits = { "мг", "г", "кг", "ц", "т" };
        private double[] _massCoef = { 0.001, 1, 1000, 100000, 1000000 };
        private string[] _distanceUnits = { "мм", "см", "дм", "м", "км" };
        private double[] _distanceCoef = { 0.001, 0.01, 0.1, 1, 1000 };

        private void OnCategoryChanged(object sender, EventArgs e)
        {
            bool mass = _categoryPicker.SelectedIndex == 0;
            _fromPicker.ItemsSource = mass ? _massUnits : _distanceUnits;
            _toPicker.ItemsSource = mass ? _massUnits : _distanceUnits;
            _fromPicker.SelectedIndex = 0;
            _toPicker.SelectedIndex = mass ? 2 : 4;
            _resultLabel.Text = "";
            _errorLabel.Text = "";
        }

        private void OnValueChanged(object sender, TextChangedEventArgs e)
        {
            if (_isWindows) return;
            Calculate(true);
        }

        private void OnAutoChanged(object sender, EventArgs e)
        {
            if (_isWindows) return;
            Calculate(true);
        }

        private void OnConvertClicked(object sender, EventArgs e)
        {
            if (!_isWindows) return;
            Calculate(false);
        }

        // Пример для ПК 1.5 (в сборке не участвует): «плохой» вариант того же метода.
        // Минусы: категория обрабатывается разветвлённым if/else с копипастом,
        // double.Parse падает на пустом вводе, вывод единиц перепутан (масса для расстояния).
        // private void Calculate(bool isAuto)
        // {
        //     string text = _valueEntry.Text.Trim();
        //     if (text.Length > 0)
        //     {
        //         double value = double.Parse(text.Replace(',', '.'));
        //         if (value >= 0)
        //         {
        //             double result = 0;
        //             if (_categoryPicker.SelectedIndex == 0)
        //             {
        //                 double[] coef = { 0.001, 1, 1000, 100000, 1000000 };
        //                 result = value * coef[_fromPicker.SelectedIndex] / coef[_toPicker.SelectedIndex];
        //             }
        //             else
        //             {
        //                 double[] coef = { 0.001, 0.01, 0.1, 1, 1000 };
        //                 result = value * coef[_fromPicker.SelectedIndex] / coef[_toPicker.SelectedIndex];
        //             }
        //             _resultLabel.Text = value + " " + _massUnits[_fromPicker.SelectedIndex] + " = " + result + " " + _massUnits[_toPicker.SelectedIndex];
        //         }
        //         else { _errorLabel.Text = "Введите неотрицательное число"; }
        //     }
        // }
        // Хорошо: массивы _massCoef/_distanceCoef выбираются одним методом, TryParse без исключений,
        // ранние return и единый вывод результата с правильными единицами.

        private void Calculate(bool isAuto)
        {
            _errorLabel.Text = "";
            string text = (_valueEntry.Text ?? "").Trim();
            if (text.Length == 0)
            {
                _resultLabel.Text = "";
                if (!isAuto) _errorLabel.Text = "Введите значение";
                return;
            }

            if (!TryParseNonNegative(text, out double value))
            {
                _resultLabel.Text = "";
                _errorLabel.Text = "Введите неотрицательное число";
                return;
            }

            int from = _fromPicker.SelectedIndex;
            int to = _toPicker.SelectedIndex;
            if (from < 0 || to < 0) return;

            double[] coef = GetCoef();
            string[] units = GetUnits();
            double result = value * coef[from] / coef[to];
            _resultLabel.Text = value.ToString("0.##########") + " " + units[from] + " = " + result.ToString("0.##########") + " " + units[to];
        }

        private bool UseMass()
        {
            if (!_isWindows) return true;
            return _categoryPicker.SelectedIndex == 0;
        }

        private double[] GetCoef()
        {
            return UseMass() ? _massCoef : _distanceCoef;
        }

        private string[] GetUnits()
        {
            return UseMass() ? _massUnits : _distanceUnits;
        }

        private bool TryParseNonNegative(string text, out double value)
        {
            value = 0;
            string s = text.Trim().Replace(',', '.');
            return double.TryParse(s, NumberStyles.AllowDecimalPoint, CultureInfo.InvariantCulture, out value);
        }
    }
}
