namespace Quiz
{
    public class Question
    {
        public string Text { get; set; }
        public string[] Options { get; set; }
        public int Correct { get; set; }
        public int Selected { get; set; } = -1;

        public string DisplayText
        {
            get
            {
                string result = Text + "\n";
                for (int i = 0; i < Options.Length; i++)
                {
                    if (i == Correct) result += "  + " + Options[i] + " (правильный)\n";
                    else if (i == Selected) result += "  - " + Options[i] + " (выбран)\n";
                    else result += "    " + Options[i] + "\n";
                }
                return result.TrimEnd('\n');
            }
        }
    }
}
