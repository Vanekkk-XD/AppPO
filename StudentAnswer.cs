using System;
using System.Collections.Generic;
using System.Linq;

namespace TestingApp
{
    public class StudentAnswer
    {
        private readonly List<AnswerOption> selectedOptions = new List<AnswerOption>();
        public Question Question { get; private set; }

        public StudentAnswer(Question question)
        {
            Question = question ?? throw new ArgumentNullException(nameof(question));
        }

        public void SelectOption(AnswerOption option)
        {
            if (!Question.Options.Contains(option))
                throw new ArgumentException("Вариант не относится к вопросу");
            if (!selectedOptions.Contains(option)) selectedOptions.Add(option);
        }

        public bool IsCorrect()
        {
            return Question.CheckAnswer(selectedOptions);
        }
    }
}
