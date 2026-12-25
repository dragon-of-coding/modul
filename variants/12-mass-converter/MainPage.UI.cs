using Microsoft.Maui.Controls;
using Microsoft.Maui.Devices;
using Microsoft.Maui.Graphics;

namespace MassConverter
{
    public partial class MainPage : ContentPage
    {
        private Entry _valueEntry;
        private Picker _fromPicker;
        private Picker _toPicker;
        private Label _resultLabel;
        private Label _errorLabel;
        private bool _isWindows;

        public MainPage()
        {
            _isWindows = DeviceInfo.Platform == DevicePlatform.WinUI;
            BuildUI();
        }

        private void BuildUI()
        {
            VerticalStackLayout layout = new VerticalStackLayout { Spacing = 10 };

            if (_isWindows)
            {
                _fromPicker = new Picker { Title = "Из" };
                _fromPicker.ItemsSource = _units;
                _fromPicker.SelectedIndex = 1;
                _toPicker = new Picker { Title = "В" };
                _toPicker.ItemsSource = _units;
                _toPicker.SelectedIndex = 0;
                layout.Children.Add(_fromPicker);
                layout.Children.Add(_toPicker);
            }
            else
            {
                layout.Children.Add(new Label { Text = "кг → г" });
            }

            _valueEntry = new Entry { Placeholder = "Значение" };
            Button convertButton = new Button { Text = "Конвертировать" };
            convertButton.Clicked += OnConvertClicked;
            _resultLabel = new Label();
            _errorLabel = new Label { TextColor = Colors.Red };

            layout.Children.Add(_valueEntry);
            layout.Children.Add(convertButton);
            layout.Children.Add(_resultLabel);
            layout.Children.Add(_errorLabel);

            if (_isWindows)
            {
                Button resetButton = new Button { Text = "Сброс" };
                resetButton.Clicked += OnResetClicked;
                layout.Children.Add(resetButton);
            }

            Content = layout;
        }
    }
}
