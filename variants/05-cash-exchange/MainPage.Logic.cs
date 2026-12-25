using System.Globalization;
using Microsoft.Maui.Controls;

namespace CashExchange
{
    public partial class MainPage : ContentPage
    {
        private int[] _denominations = { 5000, 2000, 1000, 500, 200, 100, 50 };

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
