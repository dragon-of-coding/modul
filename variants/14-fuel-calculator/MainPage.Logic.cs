using System.Globalization;
using Microsoft.Maui.Controls;

namespace FuelCalculator
{
    public partial class MainPage : ContentPage
    {
        // Пример для ПК 1.5 (в сборке не участвует): «плохой» вариант того же метода.
        // Минусы: целочисленное деление (int)fuel / (int)distance * 100 теряет дробную часть,
        // double.Parse падает на пустом поле, проверки вложены друг в друга.
        // private void OnCalculateClicked(object sender, EventArgs e)
        // {
        //     _errorLabel.Text = "";
        //     if (_distanceEntry.Text != null && _fuelEntry.Text != null)
        //     {
        //         if (_distanceEntry.Text.Length > 0 && _fuelEntry.Text.Length > 0)
        //         {
        //             double distance = double.Parse(_distanceEntry.Text.Replace(',', '.'));
        //             double fuel = double.Parse(_fuelEntry.Text.Replace(',', '.'));
        //             if (distance > 0 && fuel > 0)
        //             {
        //                 double consumption = (int)fuel / (int)distance * 100;
        //                 _consumptionLabel.Text = "Расход (л/100 км): " + consumption.ToString("0.00");
        //                 if (_isWindows)
        //                 {
        //                     double price = double.Parse(_priceEntry.Text.Replace(',', '.'));
        //                     if (price > 0)
        //                     {
        //                         _tripCostLabel.Text = "Стоимость поездки: " + (fuel * price).ToString("0.00") + " руб.";
        //                         _perKmLabel.Text = "Стоимость 1 км: " + (fuel * price / distance).ToString("0.00") + " руб.";
        //                     }
        //                 }
        //             }
        //         }
        //     }
        // }
        // Хорошо: TryParsePositive с ранним return, обычное деление double,
        // сначала общая проверка, затем расчёт.

        private void OnCalculateClicked(object sender, EventArgs e)
        {
            _errorLabel.Text = "";
            _consumptionLabel.Text = "Расход (л/100 км): —";
            if (_isWindows)
            {
                _tripCostLabel.Text = "Стоимость поездки: —";
                _perKmLabel.Text = "Стоимость 1 км: —";
            }

            if (!TryParsePositive(_distanceEntry.Text, out double distance) || !TryParsePositive(_fuelEntry.Text, out double fuel))
            {
                _errorLabel.Text = "Расстояние и топливо должны быть положительными числами";
                return;
            }

            double price = 0;
            if (_isWindows && !TryParsePositive(_priceEntry.Text, out price))
            {
                _errorLabel.Text = "Цена топлива должна быть положительным числом";
                return;
            }

            double consumption = fuel / distance * 100;
            _consumptionLabel.Text = "Расход (л/100 км): " + consumption.ToString("0.00");
            if (!_isWindows) return;

            double tripCost = fuel * price;
            double perKm = tripCost / distance;
            _tripCostLabel.Text = "Стоимость поездки: " + tripCost.ToString("0.00") + " руб.";
            _perKmLabel.Text = "Стоимость 1 км: " + perKm.ToString("0.00") + " руб.";
        }

        private bool TryParsePositive(string text, out double value)
        {
            value = 0;
            string s = (text ?? "").Trim().Replace(',', '.');
            return double.TryParse(s, NumberStyles.AllowDecimalPoint, CultureInfo.InvariantCulture, out value) && value > 0;
        }

        private void OnClearClicked(object sender, EventArgs e)
        {
            if (!_isWindows) return;
            _distanceEntry.Text = "";
            _fuelEntry.Text = "";
            _priceEntry.Text = "";
            _consumptionLabel.Text = "Расход (л/100 км): —";
            _tripCostLabel.Text = "Стоимость поездки: —";
            _perKmLabel.Text = "Стоимость 1 км: —";
            _errorLabel.Text = "";
        }
    }
}
