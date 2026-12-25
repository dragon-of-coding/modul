using System.Globalization;
using Microsoft.Maui.Controls;

namespace MassConverter
{
    public partial class MainPage : ContentPage
    {
        private string[] _units = { "г", "кг", "ц", "т" };
        private decimal[] _coef = { 1m, 1000m, 100000m, 1000000m };

        private void OnConvertClicked(object sender, EventArgs e)
        {
            _errorLabel.Text = "";
            _resultLabel.Text = "";

            string text = (_valueEntry.Text ?? "").Trim().Replace(',', '.');
            if (!decimal.TryParse(text, NumberStyles.AllowDecimalPoint, CultureInfo.InvariantCulture, out decimal value))
            {
                _errorLabel.Text = "Введите неотрицательное число";
                return;
            }

            int from = 1;
            int to = 0;
            if (_isWindows)
            {
                from = _fromPicker.SelectedIndex;
                to = _toPicker.SelectedIndex;
            }

            try
            {
                decimal result = value * _coef[from] / _coef[to];
                _resultLabel.Text = "Результат: " + result.ToString("0.##########") + " " + _units[to];
            }
            catch (OverflowException)
            {
                _errorLabel.Text = "Слишком большое значение";
            }
        }

        private void OnResetClicked(object sender, EventArgs e)
        {
            if (!_isWindows) return;
            _valueEntry.Text = "";
            _resultLabel.Text = "";
            _errorLabel.Text = "";
            _fromPicker.SelectedIndex = 1;
            _toPicker.SelectedIndex = 0;
        }
    }
}
