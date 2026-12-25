using Microsoft.Maui.Controls;
using Microsoft.Maui.Devices;
using Microsoft.Maui.Graphics;

namespace GuessNumber
{
    public partial class MainPage : ContentPage
    {
        private Label _rangeLabel;
        private Entry _guessEntry;
        private Button _checkButton;
        private Button _newGameButton;
        private Label _hintLabel;
        private Entry _minEntry;
        private Entry _maxEntry;
        private Label _attemptsLabel;
        private Label _boundsErrorLabel;
        private bool _isWindows;

        public MainPage()
        {
            _isWindows = DeviceInfo.Platform == DevicePlatform.WinUI;
            BuildUI();
            StartGame();
        }

        private void BuildUI()
        {
            VerticalStackLayout layout = new VerticalStackLayout { Spacing = 10 };

            _rangeLabel = new Label();

            if (_isWindows)
            {
                _minEntry = new Entry { Placeholder = "Минимум", Text = "1" };
                _maxEntry = new Entry { Placeholder = "Максимум", Text = "100" };
                _boundsErrorLabel = new Label { TextColor = Colors.Red };
            }

            _guessEntry = new Entry { Placeholder = "Ваше число" };
            _checkButton = new Button { Text = "Проверить" };
            _checkButton.Clicked += OnCheckClicked;
            _newGameButton = new Button { Text = "Новая игра" };
            _newGameButton.Clicked += OnNewGameClicked;
            _hintLabel = new Label();

            layout.Children.Add(_rangeLabel);
            layout.Children.Add(_guessEntry);
            layout.Children.Add(_checkButton);
            layout.Children.Add(_newGameButton);
            layout.Children.Add(_hintLabel);

            if (_isWindows)
            {
                _attemptsLabel = new Label();
                layout.Children.Add(_minEntry);
                layout.Children.Add(_maxEntry);
                layout.Children.Add(_boundsErrorLabel);
                layout.Children.Add(_attemptsLabel);
            }

            Content = layout;
        }
    }
}
