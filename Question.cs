using System;
using System.Collections.Generic;
using System.Linq;

namespace TestingApp
{
    public class Question
    {
        private readonly List<AnswerOption> options = new List<AnswerOption>();
        public string Text { get; private set; }

        public IReadOnlyList<AnswerOption> Options => options.AsReadOnly();

        public Question(string text)
        {
            if (string.IsNullOrWhiteSpace(text)) throw new ArgumentException("Строка не может быть пустой", nameof(text));
            Text = text;
        }

        public void AddOption(AnswerOption option)
        {
            options.Add(option ?? throw new ArgumentNullException(nameof(option)));
        }

        public bool IsMultipleChoice()
        {
            return options.Count(o => o.IsCorrect) > 1;
        }

        public bool CheckAnswer(List<AnswerOption> selected)
        {
            if (selected == null || selected.Count == 0) return false;
            return new HashSet<AnswerOption>(options.Where(o => o.IsCorrect)).SetEquals(selected);
        }
    }
}
