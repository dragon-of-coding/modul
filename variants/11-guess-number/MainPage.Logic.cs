using Microsoft.Maui.Controls;

namespace GuessNumber
{
    public partial class MainPage : ContentPage
    {
        private Random _random = new Random();
        private int _min = 1;
        private int _max = 100;
        private int _target;
        private int _attempts = 0;
        private bool _won = false;

        private void StartGame()
        {
            _target = _random.Next(_min, _max + 1);
            _attempts = 0;
            _won = false;
            _hintLabel.Text = "";
            _guessEntry.Text = "";
            _rangeLabel.Text = "Диапазон: от " + _min + " до " + _max;
            if (_isWindows)
            {
                _attemptsLabel.Text = "Количество попыток: 0";
                _boundsErrorLabel.Text = "";
            }
        }

        // Пример для ПК 1.5 (в сборке не участвует): «плохой» вариант того же метода.
        // Минусы: глубокие вложенные if, int.Parse бросает исключение на буквах,
        // тексты ошибок размазаны по веткам.
        // private void OnNewGameClicked(object sender, EventArgs e)
        // {
        //     if (_isWindows)
        //     {
        //         if (_minEntry.Text != null && _maxEntry.Text != null)
        //         {
        //             try
        //             {
        //                 int min = int.Parse(_minEntry.Text.Trim());
        //                 int max = int.Parse(_maxEntry.Text.Trim());
        //                 if (min >= -1000000 && min <= 1000000)
        //                 {
        //                     if (max >= -1000000 && max <= 1000000)
        //                     {
        //                         if (min < max)
        //                         {
        //                             _min = min;
        //                             _max = max;
        //                             StartGame();
        //                         }
        //                         else { _boundsErrorLabel.Text = "Минимум должен быть меньше максимума"; }
        //                     }
        //                     else { _boundsErrorLabel.Text = "Максимум вне диапазона"; }
        //                 }
        //                 else { _boundsErrorLabel.Text = "Минимум вне диапазона"; }
        //             }
        //             catch (FormatException)
        //             {
        //                 _boundsErrorLabel.Text = "Введите целые числа";
        //             }
        //         }
        //     }
        // }
        // Хорошо: TryParse без исключений, одно составное условие и ранний return,
        // при ошибке текущая игра сохраняется.

        private void OnNewGameClicked(object sender, EventArgs e)
        {
            if (!_isWindows)
            {
                StartGame();
                return;
            }

            _boundsErrorLabel.Text = "";
            bool minOk = int.TryParse((_minEntry.Text ?? "").Trim(), out int min);
            bool maxOk = int.TryParse((_maxEntry.Text ?? "").Trim(), out int max);
            if (!minOk || !maxOk || min < -1000000 || min > 1000000 || max < -1000000 || max > 1000000 || min >= max)
            {
                _boundsErrorLabel.Text = "Границы: целые числа от -1000000 до 1000000, минимум меньше максимума";
                return;
            }

            _min = min;
            _max = max;
            StartGame();
        }

        private void OnCheckClicked(object sender, EventArgs e)
        {
            if (_won) return;

            string text = (_guessEntry.Text ?? "").Trim();
            if (!int.TryParse(text, out int guess) || guess < _min || guess > _max)
            {
                _hintLabel.Text = "Введите целое число от " + _min + " до " + _max;
                return;
            }

            if (_isWindows)
            {
                _attempts++;
                _attemptsLabel.Text = "Количество попыток: " + _attempts;
            }
            _guessEntry.Text = "";

            if (guess < _target)
            {
                _hintLabel.Text = "Загаданное число больше";
            }
            else if (guess > _target)
            {
                _hintLabel.Text = "Загаданное число меньше";
            }
            else
            {
                _won = true;
                if (_isWindows) _hintLabel.Text = "Вы угадали! Загаданное число: " + _target + ". Количество попыток: " + _attempts;
                else _hintLabel.Text = "Вы угадали! Загаданное число: " + _target;
            }
        }
    }
}
