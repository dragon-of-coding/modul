using Microsoft.Maui.Controls;
using Microsoft.Maui.Devices;
using Microsoft.Maui.Graphics;

namespace UnitConverter
{
    public partial class MainPage : ContentPage
    {
        private Picker _categoryPicker;
        private Picker _fromPicker;
        private Picker _toPicker;
        private Entry _valueEntry;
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
                _categoryPicker = new Picker();
                _categoryPicker.ItemsSource = _categories;
                _categoryPicker.SelectedIndex = 0;
                layout.Children.Add(_categoryPicker);
            }

            _fromPicker = new Picker { Title = "Из" };
            _fromPicker.ItemsSource = _massUnits;
            _fromPicker.SelectedIndex = 0;
            _toPicker = new Picker { Title = "В" };
            _toPicker.ItemsSource = _massUnits;
            _toPicker.SelectedIndex = 2;

            _valueEntry = new Entry { Placeholder = "Значение" };
            _resultLabel = new Label();
            _errorLabel = new Label { TextColor = Colors.Red };

            layout.Children.Add(_fromPicker);
            layout.Children.Add(_toPicker);
            layout.Children.Add(_valueEntry);

            if (_isWindows)
            {
                Button convertButton = new Button { Text = "Перевести" };
                convertButton.Clicked += OnConvertClicked;
                layout.Children.Add(convertButton);
            }

            layout.Children.Add(_resultLabel);
            layout.Children.Add(_errorLabel);

            if (_isWindows)
            {
                _categoryPicker.SelectedIndexChanged += OnCategoryChanged;
            }
            else
            {
                _fromPicker.SelectedIndexChanged += OnAutoChanged;
                _toPicker.SelectedIndexChanged += OnAutoChanged;
                _valueEntry.TextChanged += OnValueChanged;
            }

            Content = layout;
        }
    }
}
