using Microsoft.Maui.Controls;
using Microsoft.Maui.Devices;
using Microsoft.Maui.Graphics;

namespace Calculator
{
    public partial class MainPage : ContentPage
    {
        private Entry _firstEntry;
        private Entry _secondEntry;
        private Picker _operationPicker;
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

            _firstEntry = new Entry { Placeholder = "Первое число" };
            _secondEntry = new Entry { Placeholder = "Второе число" };
            _operationPicker = new Picker();
            _operationPicker.ItemsSource = _isWindows ? _allOperations : _baseOperations;
            _operationPicker.SelectedIndex = 0;

            Button calculateButton = new Button { Text = "Вычислить" };
            calculateButton.Clicked += OnCalculateClicked;

            _resultLabel = new Label();
            _errorLabel = new Label { TextColor = Colors.Red };

            layout.Children.Add(_firstEntry);
            layout.Children.Add(_secondEntry);
            layout.Children.Add(_operationPicker);
            layout.Children.Add(calculateButton);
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
