using System.Globalization;

namespace ExamTests
{
    // Короткий пример логики, которую тестируем.
    // В реальном варианте сюда копируются правила из MainPage.Logic.cs (без MAUI-контролов).
    public class ExamLogic
    {
        public int Total { get; private set; }
        public int Goal { get; private set; } = 2000;
        public int Counter { get; private set; }
        public List<string> Items { get; } = new List<string>();

        public static bool TryParsePositive(string text, out int value)
        {
            value = 0;
            return int.TryParse((text ?? "").Trim(), out value) && value > 0;
        }

        public static bool TryParseSum(string text, out decimal value)
        {
            value = 0;
            string s = (text ?? "").Trim().Replace(',', '.');
            if (!decimal.TryParse(s, NumberStyles.AllowDecimalPoint, CultureInfo.InvariantCulture, out value)) return false;
            return value > 0 && decimal.Round(value, 2) == value;
        }

        public static bool TryDivide(double a, double b, out double result)
        {
            result = 0;
            if (b == 0) return false;
            result = a / b;
            return true;
        }

        public static string NormalizeAddress(string text)
        {
            string normalized = (text ?? "").Trim().ToLower();
            while (normalized.Contains("  "))
            {
                normalized = normalized.Replace("  ", " ");
            }
            return normalized;
        }

        public static bool IsValidPhone(string text)
        {
            string phone = (text ?? "").Trim();
            if (phone.StartsWith("+7")) return phone.Length == 12 && IsDigits(phone, 2);
            if (phone.StartsWith("8")) return phone.Length == 11 && IsDigits(phone, 1);
            return false;
        }

        private static bool IsDigits(string text, int start)
        {
            for (int i = start; i < text.Length; i++)
            {
                if (text[i] < '0' || text[i] > '9') return false;
            }
            return true;
        }

        public bool AddItem(string name)
        {
            string trimmed = (name ?? "").Trim();
            if (trimmed.Length == 0) return false;
            foreach (string item in Items)
            {
                if (string.Equals(item, trimmed, StringComparison.OrdinalIgnoreCase)) return false;
            }
            Items.Add(trimmed);
            return true;
        }

        public void Increase()
        {
            Counter++;
        }

        public void Decrease()
        {
            if (Counter > 0) Counter--;
        }

        public bool TryAddWater(string text)
        {
            if (!TryParsePositive(text, out int volume)) return false;
            Total += volume;
            return true;
        }

        public void SetGoal(int goal)
        {
            if (goal > 0) Goal = goal;
        }

        public double GetPercent()
        {
            return Total * 100.0 / Goal;
        }
    }
}
