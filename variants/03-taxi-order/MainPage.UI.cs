using Microsoft.Maui.Controls;
using Microsoft.Maui.Devices;

namespace TaxiOrder
{
    public partial class MainPage : ContentPage
    {
        private Entry _fromEntry;
        private Entry _toEntry;
        private Entry _phoneEntry;
        private Label _resultLabel;
        private bool _isWindows;

        public MainPage()
        {
            _isWindows = DeviceInfo.Platform == DevicePlatform.WinUI;
            BuildUI();
        }

        private void BuildUI()
        {
            VerticalStackLayout layout = new VerticalStackLayout { Spacing = 10 };

            _fromEntry = new Entry { Placeholder = "Откуда: улица, дом" };
            _toEntry = new Entry { Placeholder = "Куда: улица, дом" };
            Button orderButton = new Button { Text = "Заказать такси" };
            orderButton.Clicked += OnOrderClicked;
            _resultLabel = new Label();

            layout.Children.Add(_fromEntry);
            layout.Children.Add(_toEntry);

            if (_isWindows)
            {
                _phoneEntry = new Entry { Placeholder = "Номер телефона" };
                layout.Children.Add(_phoneEntry);
            }

            layout.Children.Add(orderButton);
            layout.Children.Add(_resultLabel);

            Content = layout;
        }
    }
}
