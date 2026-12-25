namespace ReaderCard
{
    public class ReaderRecord
    {
        public string Title { get; set; }
        public string Reader { get; set; }
        public DateTime IssueDate { get; set; }
        public DateTime DueDate { get; set; }
        public bool HasDueDate { get; set; }

        public string DisplayText
        {
            get
            {
                string text = Title + " — " + Reader + " — выдана " + IssueDate.ToString("dd.MM.yyyy");
                if (HasDueDate) text += ", вернуть " + DueDate.ToString("dd.MM.yyyy");
                return text;
            }
        }
    }
}
