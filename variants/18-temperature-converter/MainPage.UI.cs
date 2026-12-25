using Microsoft.Maui.Controls;
using Microsoft.Maui.Devices;
using Microsoft.Maui.Graphics;

namespace TemperatureConverter
{
    public partial class MainPage : ContentPage
    {
        private Entry _temperatureEntry;
        private Picker _directionPicker;
        private Label _resultLabel;
        private Label _errorLabel;
        private Label _historyLabel;
        private bool _isWindows;

        public MainPage()
        {
            _isWindows = DeviceInfo.Platform == DevicePlatform.WinUI;
            BuildUI();
        }

        private void BuildUI()
        {
            VerticalStackLayout layout = new VerticalStackLayout { Spacing = 10 };

            _temperatureEntry = new Entry { Placeholder = "Температура" };
            _directionPicker = new Picker();
            _directionPicker.ItemsSource = _directions;
            _directionPicker.SelectedIndex = 0;

            _resultLabel = new Label();
            _errorLabel = new Label { TextColor = Colors.Red };

            layout.Children.Add(_temperatureEntry);
            layout.Children.Add(_directionPicker);

            if (_isWindows)
            {
                Button convertButton = new Button { Text = "Конвертировать" };
                convertButton.Clicked += OnConvertClicked;
                layout.Children.Add(convertButton);
            }

            layout.Children.Add(_resultLabel);
            layout.Children.Add(_errorLabel);

            if (_isWindows)
            {
                _historyLabel = new Label();
                layout.Children.Add(new Label { Text = "История:" });
                layout.Children.Add(new ScrollView { Content = _historyLabel, HeightRequest = 150 });
            }
            else
            {
                _directionPicker.SelectedIndexChanged += OnAutoChanged;
                _temperatureEntry.TextChanged += OnValueChanged;
            }

            Content = layout;
        }
    }
}
