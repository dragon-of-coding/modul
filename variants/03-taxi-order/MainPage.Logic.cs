using Microsoft.Maui.Controls;

namespace TaxiOrder
{
    public partial class MainPage : ContentPage
    {
        private void OnOrderClicked(object sender, EventArgs e)
        {
            _resultLabel.Text = "";

            if (!TryParseAddress(_fromEntry.Text, out string from))
            {
                _resultLabel.Text = "Исправьте поле «Откуда»: укажите «Улица, номер дома»";
                return;
            }
            if (!TryParseAddress(_toEntry.Text, out string to))
            {
                _resultLabel.Text = "Исправьте поле «Куда»: укажите «Улица, номер дома»";
                return;
            }
            if (from == to)
            {
                _resultLabel.Text = "Исправьте поле «Куда»: адрес совпадает с адресом отправления";
                return;
            }
            if (_isWindows && !IsValidPhone(_phoneEntry.Text))
            {
                _resultLabel.Text = "Исправьте поле «Номер телефона»: +7 и 10 цифр или 8 и 10 цифр, без пробелов, скобок и дефисов";
                return;
            }

            _resultLabel.Text = "Заказ оформлен";
        }

        private bool TryParseAddress(string text, out string normalized)
        {
            normalized = "";
            string[] parts = (text ?? "").Split(',');
            if (parts.Length != 2) return false;

            string street = Normalize(parts[0]);
            string house = parts[1].Trim();
            if (street.Length == 0) return false;
            if (house.Length == 0 || !IsDigits(house, 0)) return false;
            if (!int.TryParse(house, out int number) || number <= 0) return false;

            normalized = street + ", " + number;
            return true;
        }

        private string Normalize(string text)
        {
            string[] words = text.Trim().Split(new char[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);
            string result = "";
            foreach (string word in words)
            {
                result += word.ToLower() + " ";
            }
            return result.Trim();
        }

        // Пример для ПК 1.5 (в сборке не участвует): «плохой» вариант того же метода.
        // Минусы: проверка цифр продублирована для +7 и 8, глубокие вложенные if, магические длины 12 и 11.
        // private bool IsValidPhone(string text)
        // {
        //     string phone = (text ?? "").Trim();
        //     if (phone.StartsWith("+7"))
        //     {
        //         if (phone.Length == 12)
        //         {
        //             bool digitsOk = true;
        //             for (int i = 2; i < phone.Length; i++)
        //             {
        //                 if (phone[i] < '0' || phone[i] > '9') digitsOk = false;
        //             }
        //             if (digitsOk) return true;
        //         }
        //     }
        //     else
        //     {
        //         if (phone.StartsWith("8"))
        //         {
        //             if (phone.Length == 11)
        //             {
        //                 bool digitsOk = true;
        //                 for (int i = 1; i < phone.Length; i++)
        //                 {
        //                     if (phone[i] < '0' || phone[i] > '9') digitsOk = false;
        //                 }
        //                 if (digitsOk) return true;
        //             }
        //         }
        //     }
        //     return false;
        // }
        // Хорошо: общий метод IsDigits и ранние return — короче и без копипаста.

        private bool IsValidPhone(string text)
        {
            string phone = (text ?? "").Trim();
            if (phone.StartsWith("+7")) return phone.Length == 12 && IsDigits(phone, 2);
            if (phone.StartsWith("8")) return phone.Length == 11 && IsDigits(phone, 1);
            return false;
        }

        private bool IsDigits(string text, int start)
        {
            for (int i = start; i < text.Length; i++)
            {
                if (text[i] < '0' || text[i] > '9') return false;
            }
            return true;
        }
    }
}
