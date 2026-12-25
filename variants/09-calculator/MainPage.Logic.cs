using System.Globalization;
using Microsoft.Maui.Controls;

namespace Calculator
{
    public partial class MainPage : ContentPage
    {
        private string[] _baseOperations = { "+", "-" };
        private string[] _allOperations = { "+", "-", "*", "/" };

        // Пример для ПК 1.5 (в сборке не участвует): «плохой» вариант того же метода.
        // Минусы: глубокая вложенность if/else, double.Parse падает на пустом вводе,
        // деление на ноль не проверяется.
        // private void OnCalculateClicked(object sender, EventArgs e)
        // {
        //     _errorLabel.Text = "";
        //     _resultLabel.Text = "";
        //     if (_firstEntry.Text != null && _secondEntry.Text != null)
        //     {
        //         if (_firstEntry.Text.Length > 0 && _secondEntry.Text.Length > 0)
        //         {
        //             double a = double.Parse(_firstEntry.Text.Replace(',', '.'));
        //             double b = double.Parse(_secondEntry.Text.Replace(',', '.'));
        //             if (_operationPicker.SelectedIndex == 0)
        //             {
        //                 _resultLabel.Text = "Результат: " + (a + b);
        //             }
        //             else
        //             {
        //                 if (_operationPicker.SelectedIndex == 1)
        //                 {
        //                     _resultLabel.Text = "Результат: " + (a - b);
        //                 }
        //                 else
        //                 {
        //                     if (_operationPicker.SelectedIndex == 2)
        //                     {
        //                         _resultLabel.Text = "Результат: " + (a * b);
        //                     }
        //                     else
        //                     {
        //                         _resultLabel.Text = "Результат: " + (a / b);
        //                     }
        //                 }
        //             }
        //         }
        //     }
        // }
        // Хорошо: TryParse + ранний return, switch по операции, проверка b == 0,
        // переполнение обрабатывается через OverflowException, decimal даёт точность.

        private void OnCalculateClicked(object sender, EventArgs e)
        {
            _errorLabel.Text = "";
            _resultLabel.Text = "";

            if (!TryParseNumber(_firstEntry.Text, out decimal a) || !TryParseNumber(_secondEntry.Text, out decimal b))
            {
                _errorLabel.Text = "Введите корректные числа";
                return;
            }
            if (_operationPicker.SelectedIndex < 0) return;

            string operation = _allOperations[_operationPicker.SelectedIndex];
            decimal result;
            try
            {
                switch (operation)
                {
                    case "+":
                        result = a + b;
                        break;
                    case "-":
                        result = a - b;
                        break;
                    case "*":
                        if (!_isWindows) return;
                        result = a * b;
                        break;
                    case "/":
                        if (!_isWindows) return;
                        if (b == 0)
                        {
                            _errorLabel.Text = "Деление на ноль невозможно";
                            return;
                        }
                        result = a / b;
                        break;
                    default:
                        return;
                }
            }
            catch (OverflowException)
            {
                _errorLabel.Text = "Результат слишком большой";
                return;
            }

            _resultLabel.Text = "Результат: " + result.ToString("0.##########");
        }

        private bool TryParseNumber(string text, out decimal value)
        {
            value = 0;
            string s = (text ?? "").Trim().Replace(',', '.');
            return decimal.TryParse(s, NumberStyles.AllowLeadingSign | NumberStyles.AllowDecimalPoint, CultureInfo.InvariantCulture, out value);
        }

        private void OnResetClicked(object sender, EventArgs e)
        {
            if (!_isWindows) return;
            _firstEntry.Text = "";
            _secondEntry.Text = "";
            _resultLabel.Text = "";
            _errorLabel.Text = "";
        }
    }
}
