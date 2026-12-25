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
