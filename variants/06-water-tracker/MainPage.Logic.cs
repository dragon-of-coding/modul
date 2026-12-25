using Microsoft.Maui.Controls;

namespace WaterTracker
{
    public partial class MainPage : ContentPage
    {
        private int _total = 0;
        private int _goal = 2000;

        private void OnAddClicked(object sender, EventArgs e)
        {
            _errorLabel.Text = "";
            string text = (_volumeEntry.Text ?? "").Trim();
            if (!int.TryParse(text, out int volume) || volume <= 0)
            {
                _errorLabel.Text = "Введите целое положительное число миллилитров";
                return;
            }

            _volumeEntry.Text = "";
            AddPortion(volume);
        }

        private void AddPortion(int volume)
        {
            _errorLabel.Text = "";
            _total += volume;
            UpdateLabels();
        }

        private void OnSetGoalClicked(object sender, EventArgs e)
        {
            if (!_isWindows) return;
            _errorLabel.Text = "";
            string text = (_goalEntry.Text ?? "").Trim();
            if (!int.TryParse(text, out int goal) || goal <= 0)
            {
                _errorLabel.Text = "Норма должна быть целым положительным числом миллилитров";
                return;
            }

            _goal = goal;
            _goalEntry.Text = goal.ToString();
            UpdateLabels();
        }

        // Пример для ПК 1.5 (в сборке не участвует): «плохой» вариант того же метода.
        // Минусы: целочисленное деление _total / _goal * 100 всегда даёт 0 — процент неверный.
        // private void UpdateLabels()
        // {
        //     _totalLabel.Text = "Выпито: " + _total + " мл";
        //     _goalLabel.Text = "Норма: " + _goal + " мл";
        //     _percentLabel.Text = "Выполнено: " + (_total / _goal * 100) + " %";
        // }
        // Хорошо: деление с плавающей точкой (100.0) и единый метод обновления всех меток.

        private void UpdateLabels()
        {
            _totalLabel.Text = "Выпито: " + _total + " мл";
            if (!_isWindows) return;

            _goalLabel.Text = "Норма: " + _goal + " мл";
            _percentLabel.Text = "Выполнено: " + (_total * 100.0 / _goal).ToString("0.#") + " %";
        }
    }
}
