using System.Globalization;
using Microsoft.Maui.Controls;

namespace CashExchange
{
    public partial class MainPage : ContentPage
    {
        private int[] _denominations = { 5000, 2000, 1000, 500, 200, 100, 50 };

        // Пример для ПК 1.5 (в сборке не участвует): «плохой» вариант того же метода.
        // Минусы: расчёт скопирован для каждого номинала, длинная проверка выбора,
        // double вместо decimal (ошибки округления), double.Parse падает на пустом поле.
        // private void OnCalculateClicked(object sender, EventArgs e)
        // {
        //     _errorLabel.Text = "";
        //     double amount = double.Parse(_amountEntry.Text.Replace(',', '.'));
        //     if (amount > 0)
        //     {
        //         if (_checks[0].IsChecked == true || _checks[1].IsChecked == true || _checks[2].IsChecked == true ||
        //             _checks[3].IsChecked == true || _checks[4].IsChecked == true || _checks[5].IsChecked == true ||
        //             _checks[6].IsChecked == true)
        //         {
        //             double remainder = amount;
        //             if (_checks[0].IsChecked == true)
        //             {
        //                 int count = (int)(remainder / 5000);
        //                 remainder -= count * 5000;
        //             }
        //             if (_checks[1].IsChecked == true)
        //             {
        //                 int count = (int)(remainder / 2000);
        //                 remainder -= count * 2000;
        //             }
        //             // и так ещё для 1000, 500, 200, 100 и 50
        //         }
        //     }
        // }
        // Хорошо: номиналы в массиве и один цикл, decimal вместо double,
        // ранние return и общая проверка выбора.

        private void OnCalculateClicked(object sender, EventArgs e)
        {
            _errorLabel.Text = "";
            _resultLabel.Text = "";
            _remainderLabel.Text = "Остаток: —";

            bool hasSelected = false;
            for (int i = 0; i < _checks.Length; i++)
            {
                if (_checks[i].IsChecked == true) hasSelected = true;
            }
            if (!hasSelected)
            {
                _errorLabel.Text = "Выберите хотя бы один номинал";
                return;
            }

            string text = (_amountEntry.Text ?? "").Trim().Replace(',', '.');
            if (!decimal.TryParse(text, NumberStyles.AllowDecimalPoint, CultureInfo.InvariantCulture, out decimal amount) || amount <= 0)
            {
                _errorLabel.Text = "Введите положительную сумму";
                return;
            }
            if (decimal.Round(amount, 2) != amount)
            {
                _errorLabel.Text = "Сумма может иметь не более двух знаков после запятой";
                return;
            }

            decimal remainder = amount;
            string result = "";
            string selected = "";
            for (int i = 0; i < _denominations.Length; i++)
            {
                if (_checks[i].IsChecked != true) continue;

                int denomination = _denominations[i];
                decimal count = decimal.Truncate(remainder / denomination);
                decimal sum = count * denomination;
                remainder -= sum;
                result += $"{denomination} руб.: {count} шт., сумма {sum:0.00} руб.\n";
                if (selected.Length > 0) selected += ", ";
                selected += denomination;
            }

            _resultLabel.Text = result.TrimEnd('\n');
            _remainderLabel.Text = "Остаток: " + remainder.ToString("0.00") + " руб.";

            if (_isWindows)
            {
                string line = DateTime.Now.ToString("HH:mm:ss") + " | сумма " + amount.ToString("0.00") + " руб. | номиналы: " + selected + " | остаток " + remainder.ToString("0.00") + " руб. | " + result.Replace("\n", "; ");
                _historyLabel.Text = line + "\n" + _historyLabel.Text;
            }
        }
    }
}
