namespace ExpenseCalculator
{
    public class Expense
    {
        public decimal Amount { get; set; }
        public string Category { get; set; }
        public DateTime Date { get; set; }
        public string Description { get; set; }

        public string DisplayText
        {
            get
            {
                string text = Date.ToString("dd.MM.yyyy") + " | " + Category + " | " + Amount.ToString("0.00") + " руб.";
                if (Description.Length > 0) text += " | " + Description;
                return text;
            }
        }
    }
}
