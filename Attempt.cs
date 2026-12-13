using System;
using System.Collections.Generic;
using System.Linq;

namespace TestingApp
{
    // Попытка прохождения теста
    public class Attempt
    {
        private readonly List<StudentAnswer> answers = new List<StudentAnswer>();
        public Student Student { get; private set; }
        public Test Test { get; private set; }
        public DateTime Date { get; private set; }

        public Attempt(Student student, Test test)
        {
            Student = student ?? throw new ArgumentNullException(nameof(student));
            Test = test ?? throw new ArgumentNullException(nameof(test));
            if (!test.IsPublished) throw new InvalidOperationException("Тест не опубликован");
            Date = DateTime.Now;
        }

        // Повторный ответ на тот же вопрос заменяет прежний
        public void AddAnswer(StudentAnswer answer)
        {
            if (answer == null) throw new ArgumentNullException(nameof(answer));
            if (!Test.Questions.Contains(answer.Question))
                throw new ArgumentException("Вопрос не из этого теста");
            answers.RemoveAll(a => a.Question == answer.Question);
            answers.Add(answer);
        }

        // Количество правильно отвеченных вопросов
        public int CalculateScore()
        {
            return answers.Count(a => a.IsCorrect());
        }
    }
}
