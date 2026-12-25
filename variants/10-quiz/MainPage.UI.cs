using Microsoft.Maui.Controls;
using Microsoft.Maui.Devices;

namespace Quiz
{
    public partial class MainPage : ContentPage
    {
        private VerticalStackLayout _gamePanel;
        private Label _questionLabel;
        private Picker _answerPicker;
        private Button _answerButton;
        private Label _messageLabel;
        private Label _finalLabel;
        private Button _newGameButton;
        private CollectionView _reviewView;
        private bool _isWindows;

        public MainPage()
        {
            _isWindows = DeviceInfo.Platform == DevicePlatform.WinUI;
            _questions = CreateQuestions();
            BuildUI();

            if (_isWindows)
            {
                StartGame();
            }
            else
            {
                _reviewView.ItemsSource = _questions;
            }
        }

        private void BuildUI()
        {
            _reviewView = new CollectionView { SelectionMode = SelectionMode.None };
            _reviewView.ItemTemplate = new DataTemplate(() =>
            {
                Label label = new Label();
                label.SetBinding(Label.TextProperty, "DisplayText");
                return label;
            });

            if (!_isWindows)
            {
                Content = _reviewView;
                return;
            }

            _gamePanel = new VerticalStackLayout { Spacing = 10 };
            _questionLabel = new Label();
            _answerPicker = new Picker();
            _answerPicker.SelectedIndexChanged += OnAnswerChanged;
            _answerButton = new Button { Text = "Ответить", IsEnabled = false };
            _answerButton.Clicked += OnAnswerClicked;
            _messageLabel = new Label();

            _gamePanel.Children.Add(_questionLabel);
            _gamePanel.Children.Add(_answerPicker);
            _gamePanel.Children.Add(_answerButton);
            _gamePanel.Children.Add(_messageLabel);

            _finalLabel = new Label { IsVisible = false };
            _newGameButton = new Button { Text = "Новая игра", IsVisible = false };
            _newGameButton.Clicked += OnNewGameClicked;

            Grid layout = new Grid
            {
                RowSpacing = 10,
                RowDefinitions =
                {
                    new RowDefinition(GridLength.Auto),
                    new RowDefinition(GridLength.Auto),
                    new RowDefinition(GridLength.Auto),
                    new RowDefinition(GridLength.Star)
                }
            };
            AddRow(layout, _gamePanel, 0);
            AddRow(layout, _finalLabel, 1);
            AddRow(layout, _newGameButton, 2);
            AddRow(layout, _reviewView, 3);
            _reviewView.IsVisible = false;

            Content = layout;
        }

        private void AddRow(Grid grid, View view, int row)
        {
            Grid.SetRow(view, row);
            grid.Children.Add(view);
        }
    }
}
