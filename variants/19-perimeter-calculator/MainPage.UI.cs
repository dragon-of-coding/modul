using Microsoft.Maui.Controls;
using Microsoft.Maui.Devices;
using Microsoft.Maui.Graphics;

namespace PerimeterCalculator
{
    public partial class MainPage : ContentPage
    {
        private Picker _figurePicker;
        private Label _labelA;
        private Entry _entryA;
        private Label _labelB;
        private Entry _entryB;
        private Label _labelC;
        private Entry _entryC;
        private Label _formulaLabel;
        private Label _resultLabel;
        private Label _errorLabel;
        private bool _isWindows;

        public MainPage()
        {
            _isWindows = DeviceInfo.Platform == DevicePlatform.WinUI;
            BuildUI();
            OnFigureChanged(null, null);
        }

        private void BuildUI()
        {
            VerticalStackLayout layout = new VerticalStackLayout { Spacing = 10 };

            _figurePicker = new Picker();
            _figurePicker.ItemsSource = _figures;
            _figurePicker.SelectedIndex = 0;
            _figurePicker.SelectedIndexChanged += OnFigureChanged;

            _labelA = new Label();
            _entryA = new Entry();
            _labelB = new Label();
            _entryB = new Entry();
            _labelC = new Label();
            _entryC = new Entry();

            _resultLabel = new Label();
            _errorLabel = new Label { TextColor = Colors.Red };

            Button calculateButton = new Button { Text = "Рассчитать" };
            calculateButton.Clicked += OnCalculateClicked;

            layout.Children.Add(_figurePicker);
            layout.Children.Add(_labelA);
            layout.Children.Add(_entryA);
            layout.Children.Add(_labelB);
            layout.Children.Add(_entryB);
            layout.Children.Add(_labelC);
            layout.Children.Add(_entryC);

            if (_isWindows)
            {
                _formulaLabel = new Label();
                layout.Children.Add(_formulaLabel);
            }

            layout.Children.Add(calculateButton);
            layout.Children.Add(_resultLabel);
            layout.Children.Add(_errorLabel);

            Content = layout;
        }
    }
}
