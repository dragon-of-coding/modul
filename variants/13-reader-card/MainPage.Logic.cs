using System.Collections.ObjectModel;
using Microsoft.Maui.Controls;

namespace ReaderCard
{
    public partial class MainPage : ContentPage
    {
        private ObservableCollection<ReaderRecord> _records;

        private void OnAddClicked(object sender, EventArgs e)
        {
            _errorLabel.Text = "";

            string title = (_titleEntry.Text ?? "").Trim();
            string reader = (_readerEntry.Text ?? "").Trim();
            if (title.Length == 0)
            {
                _errorLabel.Text = "Введите название книги";
                return;
            }
            if (reader.Length == 0)
            {
                _errorLabel.Text = "Введите ФИО читателя";
                return;
            }

            DateTime issueDate = _issuePicker.Date is DateTime d ? d.Date : DateTime.Today;
            if (issueDate > DateTime.Today)
            {
                _errorLabel.Text = "Дата выдачи не может быть позже текущей";
                return;
            }

            ReaderRecord record = new ReaderRecord
            {
                Title = title,
                Reader = reader,
                IssueDate = issueDate,
                HasDueDate = _isWindows
            };

            if (_isWindows)
            {
                string text = (_termEntry.Text ?? "").Trim();
                if (!int.TryParse(text, out int term) || term < 1 || term > 365)
                {
                    _errorLabel.Text = "Срок возврата: целое число от 1 до 365 дней";
                    return;
                }
                record.DueDate = issueDate.AddDays(term);
            }

            _records.Add(record);
            _titleEntry.Text = "";
            _readerEntry.Text = "";
        }

        private void OnClearClicked(object sender, EventArgs e)
        {
            if (!_isWindows) return;
            _titleEntry.Text = "";
            _readerEntry.Text = "";
            _issuePicker.Date = DateTime.Today;
            _termEntry.Text = "14";
            _errorLabel.Text = "";
        }
    }
}
