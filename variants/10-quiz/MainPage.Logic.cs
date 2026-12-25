using System.Collections.ObjectModel;
using Microsoft.Maui.Controls;

namespace Quiz
{
    public partial class MainPage : ContentPage
    {
        private ObservableCollection<Question> _questions;
        private int _index = 0;
        private int _score = 0;
        private bool _answered = false;

        private ObservableCollection<Question> CreateQuestions()
        {
            ObservableCollection<Question> questions = new ObservableCollection<Question>();
            questions.Add(new Question { Text = "Столица России?", Options = new string[] { "Москва", "Санкт-Петербург", "Казань" }, Correct = 0 });
            questions.Add(new Question { Text = "Сколько дней в неделе?", Options = new string[] { "5", "7", "10" }, Correct = 1 });
            questions.Add(new Question { Text = "Чему равно 2 + 2 × 2?", Options = new string[] { "6", "8", "4" }, Correct = 0 });
            questions.Add(new Question { Text = "Самая большая планета Солнечной системы?", Options = new string[] { "Земля", "Марс", "Юпитер" }, Correct = 2 });
            questions.Add(new Question { Text = "Сколько цветов в радуге?", Options = new string[] { "7", "5", "9" }, Correct = 0 });
            return questions;
        }

        private void StartGame()
        {
            if (!_isWindows) return;
            foreach (Question question in _questions)
            {
                question.Selected = -1;
            }
            _index = 0;
            _score = 0;
            _answered = false;
            _gamePanel.IsVisible = true;
            _finalLabel.IsVisible = false;
            _newGameButton.IsVisible = false;
            _reviewView.IsVisible = false;
            ShowQuestion();
        }

        private void ShowQuestion()
        {
            Question question = _questions[_index];
            _questionLabel.Text = "Вопрос " + (_index + 1) + " из " + _questions.Count + ": " + question.Text;
            _answerPicker.ItemsSource = question.Options;
            _answerPicker.SelectedIndex = -1;
            _answerPicker.IsEnabled = true;
            _answerButton.Text = "Ответить";
            _answerButton.IsEnabled = false;
            _messageLabel.Text = "";
        }

        private void OnAnswerChanged(object sender, EventArgs e)
        {
            if (_answered) return;
            _answerButton.IsEnabled = _answerPicker.SelectedIndex >= 0;
        }

        private void OnAnswerClicked(object sender, EventArgs e)
        {
            if (!_isWindows) return;
            if (!_answered)
            {
                ConfirmAnswer();
                return;
            }
            GoNext();
        }

        // Пример для ПК 1.5 (в сборке не участвует): «плохой» вариант того же метода.
        // Минусы: для каждого варианта ответа своя ветка, проверка «верно/неверно»
        // и сообщение продублированы, легко забыть одну из веток.
        // private void ConfirmAnswer()
        // {
        //     if (_answerPicker.SelectedIndex == 0)
        //     {
        //         if (_questions[_index].Correct == 0) { _score++; _messageLabel.Text = "Верно!"; }
        //         else { _messageLabel.Text = "Неверно. Правильный ответ: " + _questions[_index].Options[_questions[_index].Correct]; }
        //     }
        //     else
        //     {
        //         if (_answerPicker.SelectedIndex == 1)
        //         {
        //             if (_questions[_index].Correct == 1) { _score++; _messageLabel.Text = "Верно!"; }
        //             else { _messageLabel.Text = "Неверно. Правильный ответ: " + _questions[_index].Options[_questions[_index].Correct]; }
        //         }
        //         else
        //         {
        //             if (_answerPicker.SelectedIndex == 2)
        //             {
        //                 if (_questions[_index].Correct == 2) { _score++; _messageLabel.Text = "Верно!"; }
        //                 else { _messageLabel.Text = "Неверно. Правильный ответ: " + _questions[_index].Options[_questions[_index].Correct]; }
        //             }
        //         }
        //     }
        //     _answerPicker.IsEnabled = false;
        //     _answerButton.Text = "Далее";
        //     _answerButton.IsEnabled = true;
        //     _answered = true;
        // }
        // Хорошо: выбор сохраняется в question.Selected, проверка одна на все вопросы,
        // состояние _answered меняется в одном месте.

        private void ConfirmAnswer()
        {
            int selected = _answerPicker.SelectedIndex;
            if (selected < 0) return;

            Question question = _questions[_index];
            question.Selected = selected;
            _answered = true;
            _answerPicker.IsEnabled = false;
            _answerButton.Text = "Далее";
            _answerButton.IsEnabled = true;

            if (selected == question.Correct)
            {
                _score++;
                _messageLabel.Text = "Верно!";
            }
            else
            {
                _messageLabel.Text = "Неверно. Правильный ответ: " + question.Options[question.Correct];
            }
        }

        private void GoNext()
        {
            if (_index < _questions.Count - 1)
            {
                _index++;
                _answered = false;
                ShowQuestion();
                return;
            }
            ShowResults();
        }

        private void ShowResults()
        {
            _gamePanel.IsVisible = false;
            _finalLabel.Text = "Правильных ответов: " + _score + " из " + _questions.Count;
            _finalLabel.IsVisible = true;
            _reviewView.ItemsSource = null;
            _reviewView.ItemsSource = _questions;
            _reviewView.IsVisible = true;
            _newGameButton.IsVisible = true;
        }

        private void OnNewGameClicked(object sender, EventArgs e)
        {
            if (!_isWindows) return;
            StartGame();
        }
    }
}
