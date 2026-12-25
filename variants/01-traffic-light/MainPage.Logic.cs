using Microsoft.Maui.Controls;
using Microsoft.Maui.Graphics;

namespace TrafficLight
{
    public partial class MainPage : ContentPage
    {
        private int _colorIndex = 0;
        private bool _isAuto = false;

        private void OnSwitchClicked(object sender, EventArgs e)
        {
            if (_isAuto) return;
            SwitchColor();
        }

        private void SwitchColor()
        {
            _colorIndex = (_colorIndex + 1) % 3;
            UpdateColors();
        }

        private void UpdateColors()
        {
            _redLabel.BackgroundColor = _colorIndex == 0 ? Colors.Red : Colors.LightGray;
            _yellowLabel.BackgroundColor = _colorIndex == 1 ? Colors.Yellow : Colors.LightGray;
            _greenLabel.BackgroundColor = _colorIndex == 2 ? Colors.Green : Colors.LightGray;
        }

        private void OnStartClicked(object sender, EventArgs e)
        {
            if (!_isWindows || _isAuto) return;
            _errorLabel.Text = "";
            if (!int.TryParse(_intervalEntry.Text, out int seconds) || seconds < 1 || seconds > 60)
            {
                _errorLabel.Text = "Интервал должен быть целым числом от 1 до 60";
                return;
            }
            _timer.Interval = TimeSpan.FromSeconds(seconds);
            _timer.Start();
            _isAuto = true;
            _switchButton.IsEnabled = false;
            _startButton.IsEnabled = false;
            _stopButton.IsEnabled = true;
            _intervalEntry.IsEnabled = false;
        }

        private void OnStopClicked(object sender, EventArgs e)
        {
            if (!_isAuto) return;
            _timer.Stop();
            _isAuto = false;
            _switchButton.IsEnabled = true;
            _startButton.IsEnabled = true;
            _stopButton.IsEnabled = false;
            _intervalEntry.IsEnabled = true;
        }

        private void OnTimerTick(object sender, EventArgs e)
        {
            SwitchColor();
        }
    }
}
