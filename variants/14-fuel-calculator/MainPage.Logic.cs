using System.Globalization;
using Microsoft.Maui.Controls;

namespace FuelCalculator
{
    public partial class MainPage : ContentPage
    {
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
