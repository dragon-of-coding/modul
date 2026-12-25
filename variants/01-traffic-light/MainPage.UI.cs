using Microsoft.Maui.Controls;
using Microsoft.Maui.Devices;
using Microsoft.Maui.Graphics;

namespace TrafficLight
{
    public partial class MainPage : ContentPage
    {
        private Label _redLabel;
        private Label _yellowLabel;
        private Label _greenLabel;
        private Button _switchButton;
        private Entry _intervalEntry;
        private Button _startButton;
        private Button _stopButton;
        private Label _errorLabel;
        private IDispatcherTimer _timer;
        private bool _isWindows;

        public MainPage()
        {
            _isWindows = DeviceInfo.Platform == DevicePlatform.WinUI;
            BuildUI();
            UpdateColors();
        }

        private void BuildUI()
        {
            VerticalStackLayout layout = new VerticalStackLayout { Spacing = 10 };

            _redLabel = new Label
            {
                Text = "КРАСНЫЙ",
                HeightRequest = 60,
                HorizontalTextAlignment = TextAlignment.Center,
                VerticalTextAlignment = TextAlignment.Center
            };
            _yellowLabel = new Label
            {
                Text = "ЖЁЛТЫЙ",
                HeightRequest = 60,
                HorizontalTextAlignment = TextAlignment.Center,
                VerticalTextAlignment = TextAlignment.Center
            };
            _greenLabel = new Label
            {
                Text = "ЗЕЛЁНЫЙ",
                HeightRequest = 60,
                HorizontalTextAlignment = TextAlignment.Center,
                VerticalTextAlignment = TextAlignment.Center
            };

            _switchButton = new Button { Text = "Переключить цвет" };
            _switchButton.Clicked += OnSwitchClicked;

            layout.Children.Add(_redLabel);
            layout.Children.Add(_yellowLabel);
            layout.Children.Add(_greenLabel);
            layout.Children.Add(_switchButton);

            if (_isWindows)
            {
                _intervalEntry = new Entry { Placeholder = "Интервал, сек (1–60)", Text = "3" };
                _startButton = new Button { Text = "Запустить" };
                _startButton.Clicked += OnStartClicked;
                _stopButton = new Button { Text = "Остановить", IsEnabled = false };
                _stopButton.Clicked += OnStopClicked;

                HorizontalStackLayout buttons = new HorizontalStackLayout { Spacing = 10 };
                buttons.Children.Add(_startButton);
                buttons.Children.Add(_stopButton);

                layout.Children.Add(_intervalEntry);
                layout.Children.Add(buttons);

                _timer = Dispatcher.CreateTimer();
                _timer.Tick += OnTimerTick;
            }

            _errorLabel = new Label { TextColor = Colors.Red };
            layout.Children.Add(_errorLabel);

            Content = layout;
        }
    }
}
