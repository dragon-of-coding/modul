using System.Globalization;
using Microsoft.Maui.Controls;

namespace TemperatureConverter
{
    public partial class MainPage : ContentPage
    {
        private string[] _directions = { "°C → °F", "°F → °C" };

        private void OnConvertClicked(object sender, EventArgs e)
        {
            if (!_isWindows) return;
            Calculate(false);
        }

        private void OnAutoChanged(object sender, EventArgs e)
        {
            if (_isWindows) return;
            Calculate(true);
        }

        private void OnValueChanged(object sender, TextChangedEventArgs e)
        {
            if (_isWindows) return;
            Calculate(true);
        }

        // Пример для ПК 1.5 (в сборке не участвует): «плохой» вариант того же метода.
        // Минусы: value * (9 / 5) — 9 / 5 в C# целочисленно равно 1, формула даёт неверный результат;
        // double.Parse падает на пустом вводе, ветки направлений продублированы.
        // private void Calculate(bool isAuto)
        // {
        //     _errorLabel.Text = "";
        //     if (_temperatureEntry.Text != null && _temperatureEntry.Text.Length > 0)
        //     {
        //         double value = double.Parse(_temperatureEntry.Text.Replace(',', '.'));
        //         if (_directionPicker.SelectedIndex == 0)
        //         {
        //             double result = value * (9 / 5) + 32;
        //             _resultLabel.Text = "Результат: " + result.ToString("0.00") + " °F";
        //         }
        //         else
        //         {
        //             double result = (value - 32) * 5 / 9;
        //             _resultLabel.Text = "Результат: " + result.ToString("0.00") + " °C";
        //         }
        //     }
        // }
        // Хорошо: деление с плавающей точкой (value * 9 / 5), TryParse без исключений,
        // одна формула и общий вывод с единицами.

        private void Calculate(bool isAuto)
        {
            _errorLabel.Text = "";
            string text = (_temperatureEntry.Text ?? "").Trim();
            if (text.Length == 0)
            {
                _resultLabel.Text = "";
                if (!isAuto) _errorLabel.Text = "Введите температуру";
                return;
            }

            if (!TryParseNumber(text, out double value))
            {
                _resultLabel.Text = "";
                _errorLabel.Text = "Введите число";
                return;
            }

            bool fromCelsius = _directionPicker.SelectedIndex == 0;
            double result = fromCelsius ? value * 9 / 5 + 32 : (value - 32) * 5 / 9;
            string fromUnit = fromCelsius ? "°C" : "°F";
            string toUnit = fromCelsius ? "°F" : "°C";
            _resultLabel.Text = "Результат: " + result.ToString("0.00") + " " + toUnit;

            if (_isWindows)
            {
                _historyLabel.Text += value.ToString("0.##") + " " + fromUnit + " = " + result.ToString("0.00") + " " + toUnit + "\n";
            }
        }

        private bool TryParseNumber(string text, out double value)
        {
            value = 0;
            string s = text.Trim().Replace(',', '.');
            return double.TryParse(s, NumberStyles.AllowLeadingSign | NumberStyles.AllowDecimalPoint, CultureInfo.InvariantCulture, out value);
        }
    }
}
