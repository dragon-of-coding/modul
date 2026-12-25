using Microsoft.Maui.Controls;
using Microsoft.Maui.Devices;
using Microsoft.Maui.Graphics;

namespace BmiCalculator
{
    public partial class MainPage : ContentPage
    {
        private Entry _massEntry;
        private Entry _heightEntry;
        private Picker _unitPicker;
        private Label _resultLabel;
        private Label _categoryLabel;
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

            _massEntry = new Entry { Placeholder = "Масса (кг)" };
            _heightEntry = new Entry { Placeholder = "Рост (м)" };

            layout.Children.Add(_massEntry);
            layout.Children.Add(_heightEntry);

            if (_isWindows)
            {
                _unitPicker = new Picker();
                _unitPicker.ItemsSource = _units;
                _unitPicker.SelectedIndex = 0;
                _unitPicker.SelectedIndexChanged += OnUnitChanged;
                layout.Children.Add(_unitPicker);
            }

            Button calculateButton = new Button { Text = "Рассчитать" };
            calculateButton.Clicked += OnCalculateClicked;

            _resultLabel = new Label();
            _categoryLabel = new Label();
            _errorLabel = new Label { TextColor = Colors.Red };

            layout.Children.Add(calculateButton);
            layout.Children.Add(_resultLabel);

            if (_isWindows)
            {
                layout.Children.Add(_categoryLabel);
            }

            layout.Children.Add(_errorLabel);
            Content = layout;
        }
    }
}
