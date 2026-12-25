using System.Collections.ObjectModel;
using System.Globalization;
using Microsoft.Maui.Controls;

namespace ExpenseCalculator
{
    public partial class MainPage : ContentPage
    {
        private string[] _categories = { "Еда", "Транспорт", "Развлечения" };
        private ObservableCollection<Expense> _expenses;

        private void OnAddClicked(object sender, EventArgs e)
        {
            _errorLabel.Text = "";

            string text = (_amountEntry.Text ?? "").Trim().Replace(',', '.');
            if (!decimal.TryParse(text, NumberStyles.AllowDecimalPoint, CultureInfo.InvariantCulture, out decimal amount) || amount <= 0)
            {
                _errorLabel.Text = "Введите положительную сумму";
                return;
            }
            if (decimal.Round(amount, 2) != amount)
            {
                _errorLabel.Text = "Сумма может иметь не более двух знаков после запятой";
                return;
            }
            if (_categoryPicker.SelectedIndex < 0)
            {
                _errorLabel.Text = "Выберите категорию";
                return;
            }

            DateTime date = _datePicker.Date is DateTime d ? d.Date : DateTime.Today;
            if (date > DateTime.Today)
            {
                _errorLabel.Text = "Дата не может быть позже текущей";
                return;
            }

            Expense expense = new Expense
            {
                Amount = amount,
                Category = _categories[_categoryPicker.SelectedIndex],
                Date = date,
                Description = (_descriptionEntry.Text ?? "").Trim()
            };
            InsertByDate(expense);

            _amountEntry.Text = "";
            _descriptionEntry.Text = "";
        }

        // Пример для ПК 1.5 (в сборке не участвует): «плохой» вариант того же метода.
        // Минусы: после каждого добавления весь список заново сортируется пузырьком —
        // лишние проходы по коллекции и лишние уведомления списку.
        // private void InsertByDate(Expense expense)
        // {
        //     _expenses.Add(expense);
        //     for (int i = 0; i < _expenses.Count - 1; i++)
        //     {
        //         for (int j = 0; j < _expenses.Count - 1 - i; j++)
        //         {
        //             if (_expenses[j].Date < _expenses[j + 1].Date)
        //             {
        //                 Expense temp = _expenses[j];
        //                 _expenses[j] = _expenses[j + 1];
        //                 _expenses[j + 1] = temp;
        //             }
        //         }
        //     }
        // }
        // Хорошо: вставка сразу на нужное место — один проход, остальные элементы не трогаются.

        private void InsertByDate(Expense expense)
        {
            for (int i = 0; i < _expenses.Count; i++)
            {
                if (_expenses[i].Date < expense.Date)
                {
                    _expenses.Insert(i, expense);
                    return;
                }
            }
            _expenses.Add(expense);
        }

        private void OnDeleteClicked(object sender, EventArgs e)
        {
            if (!_isWindows) return;
            Expense selected = _expensesView.SelectedItem as Expense;
            if (selected == null) return;

            _expenses.Remove(selected);
            _expensesView.SelectedItem = null;
        }
    }
}
