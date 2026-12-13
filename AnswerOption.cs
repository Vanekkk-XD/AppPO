using System;
using System.Collections.Generic;

namespace TestingApp
{
    public class AnswerOption
    {
        public string Text { get; private set; }
        public bool IsCorrect { get; private set; }

        public AnswerOption(string text, bool isCorrect)
        {
            if (string.IsNullOrWhiteSpace(text)) throw new ArgumentException("Строка не может быть пустой", nameof(text));
            Text = text;
            IsCorrect = isCorrect;
        }
    }
}
