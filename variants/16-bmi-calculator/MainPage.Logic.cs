using System.Globalization;
using Microsoft.Maui.Controls;

namespace BmiCalculator
{
    public partial class MainPage : ContentPage
    {
        private string[] _units = { "метры (м)", "сантиметры (см)" };

        private void OnUnitChanged(object sender, EventArgs e)
        {
            _heightEntry.Placeholder = _unitPicker.SelectedIndex == 1 ? "Рост (см)" : "Рост (м)";
        }

        private void OnCalculateClicked(object sender, EventArgs e)
        {
            _errorLabel.Text = "";
            _resultLabel.Text = "";
            if (_isWindows) _categoryLabel.Text = "";

            if (!TryParsePositive(_massEntry.Text, out double mass) || !TryParsePositive(_heightEntry.Text, out double height))
            {
                _errorLabel.Text = "Масса и рост должны быть положительными числами";
                return;
            }

            if (_isWindows && _unitPicker.SelectedIndex == 1)
            {
                height = height / 100;
            }

            double bmi = mass / (height * height);
            _resultLabel.Text = "ИМТ: " + bmi.ToString("0.00");

            if (_isWindows)
            {
                _categoryLabel.Text = "Категория: " + GetCategory(bmi);
            }
        }

        // Пример для ПК 1.5 (в сборке не участвует): «плохой» вариант того же метода.
        // Минусы: длинная лестница вложенных if/else с повторными проверками bmi —
        // легко запутаться в границах шкалы и пропустить случай.
        // private string GetCategory(double bmi)
        // {
        //     if (bmi <= 16)
        //     {
        //         return "выраженный дефицит массы";
        //     }
        //     else
        //     {
        //         if (bmi > 16)
        //         {
        //             if (bmi < 18.5) return "недостаточная масса";
        //             else
        //             {
        //                 if (bmi >= 18.5 && bmi < 25) return "норма";
        //                 else
        //                 {
        //                     if (bmi >= 25 && bmi < 30) return "избыточная масса";
        //                     else
        //                     {
        //                         if (bmi >= 30 && bmi < 35) return "ожирение I степени";
        //                         else
        //                         {
        //                             if (bmi >= 35 && bmi < 40) return "ожирение II степени";
        //                             else return "ожирение III степени";
        //                         }
        //                     }
        //                 }
        //             }
        //         }
        //     }
        //     return "";
        // }
        // Хорошо: плоская последовательность if с ранними return — все границы шкалы видны сразу.

        private string GetCategory(double bmi)
        {
            if (bmi <= 16) return "выраженный дефицит массы";
            if (bmi < 18.5) return "недостаточная масса";
            if (bmi < 25) return "норма";
            if (bmi < 30) return "избыточная масса";
            if (bmi < 35) return "ожирение I степени";
            if (bmi < 40) return "ожирение II степени";
            return "ожирение III степени";
        }

        private bool TryParsePositive(string text, out double value)
        {
            value = 0;
            string s = (text ?? "").Trim().Replace(',', '.');
            return double.TryParse(s, NumberStyles.AllowDecimalPoint, CultureInfo.InvariantCulture, out value) && value > 0;
        }
    }
}
