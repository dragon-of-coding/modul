using System.Globalization;
using Microsoft.Maui.Controls;

namespace MassConverter
{
    public partial class MainPage : ContentPage
    {
        private string[] _units = { "г", "кг", "ц", "т" };
        private decimal[] _coef = { 1m, 1000m, 100000m, 1000000m };

        // Пример для ПК 1.5 (в сборке не участвует): «плохой» вариант того же метода.
        // Минусы: коэффициенты зашиты в разветвлённый if/else с магическими числами,
        // double.Parse падает на пустом вводе; добавить единицу — переписать весь метод.
        // private void OnConvertClicked(object sender, EventArgs e)
        // {
        //     _errorLabel.Text = "";
        //     double value = double.Parse(_valueEntry.Text.Replace(',', '.'));
        //     int from = _fromPicker.SelectedIndex;
        //     int to = _toPicker.SelectedIndex;
        //     double result = 0;
        //     if (from == 0)
        //     {
        //         if (to == 0) result = value;
        //         else if (to == 1) result = value / 1000;
        //         else if (to == 2) result = value / 100000;
        //         else result = value / 1000000;
        //     }
        //     else if (from == 1)
        //     {
        //         if (to == 0) result = value * 1000;
        //         else if (to == 1) result = value;
        //         else if (to == 2) result = value / 100;
        //         else result = value / 1000;
        //     }
        //     // и ещё две такие же ветки для центнеров и тонн
        //     _resultLabel.Text = "Результат: " + result + " " + _units[to];
        // }
        // Хорошо: единицы и коэффициенты в массивах, одна формула value * from / to,
        // TryParse без исключений, переполнение обрабатывается.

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
