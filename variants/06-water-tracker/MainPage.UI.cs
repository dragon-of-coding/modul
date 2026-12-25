using Microsoft.Maui.Controls;
using Microsoft.Maui.Devices;
using Microsoft.Maui.Graphics;

namespace WaterTracker
{
    public partial class MainPage : ContentPage
    {
        private Entry _volumeEntry;
        private Label _totalLabel;
        private Entry _goalEntry;
        private Label _goalLabel;
        private Label _percentLabel;
        private Label _errorLabel;
        private bool _isWindows;

        public MainPage()
        {
            _isWindows = DeviceInfo.Platform == DevicePlatform.WinUI;
            BuildUI();
            UpdateLabels();
        }

        private void BuildUI()
        {
            VerticalStackLayout layout = new VerticalStackLayout { Spacing = 10 };

            _volumeEntry = new Entry { Placeholder = "Объём порции, мл" };
            Button addButton = new Button { Text = "Добавить" };
            addButton.Clicked += OnAddClicked;

            Button btn200 = new Button { Text = "200 мл" };
            btn200.Clicked += (sender, e) => AddPortion(200);
            Button btn250 = new Button { Text = "250 мл" };
            btn250.Clicked += (sender, e) => AddPortion(250);
            Button btn500 = new Button { Text = "500 мл" };
            btn500.Clicked += (sender, e) => AddPortion(500);

            HorizontalStackLayout fixedButtons = new HorizontalStackLayout { Spacing = 10 };
            fixedButtons.Children.Add(btn200);
            fixedButtons.Children.Add(btn250);
            fixedButtons.Children.Add(btn500);

            _totalLabel = new Label();

            layout.Children.Add(_volumeEntry);
            layout.Children.Add(addButton);
            layout.Children.Add(fixedButtons);
            layout.Children.Add(_totalLabel);

            if (_isWindows)
            {
                _goalEntry = new Entry { Placeholder = "Норма, мл", Text = "2000" };
                Button goalButton = new Button { Text = "Установить норму" };
                goalButton.Clicked += OnSetGoalClicked;
                _goalLabel = new Label();
                _percentLabel = new Label();

                layout.Children.Add(_goalEntry);
                layout.Children.Add(goalButton);
                layout.Children.Add(_goalLabel);
                layout.Children.Add(_percentLabel);
            }

            _errorLabel = new Label { TextColor = Colors.Red };
            layout.Children.Add(_errorLabel);

            Content = layout;
        }
    }
}
