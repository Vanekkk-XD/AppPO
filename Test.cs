using System;
using System.Collections.Generic;
using System.Linq;

namespace TestingApp
{
    public class Test
    {
        private readonly List<Question> questions = new List<Question>();
        public string Title { get; private set; }
        public Subject Subject { get; private set; }
        public Tutor Author { get; private set; }
        public bool IsPublished { get; private set; }

        public IReadOnlyList<Question> Questions => questions.AsReadOnly();

        public Test(string title, Subject subject, Tutor author)
        {
            if (string.IsNullOrWhiteSpace(title)) throw new ArgumentException("Строка не может быть пустой", nameof(title));
            Title = title;
            Subject = subject ?? throw new ArgumentNullException(nameof(subject));
            Author = author ?? throw new ArgumentNullException(nameof(author));
        }

        public void AddQuestion(Question question)
        {
            EnsureNotPublished();
            questions.Add(question ?? throw new ArgumentNullException(nameof(question)));
        }

        public void RemoveQuestion(int index)
        {
            EnsureNotPublished();
            questions.RemoveAt(index);
        }

        public void Publish()
        {
            if (questions.Count == 0 ||
                questions.Any(q => q.Options.Count < 2 || !q.Options.Any(o => o.IsCorrect)))
                throw new InvalidOperationException(
                    "Нужен хотя бы один вопрос, в каждом не менее 2 вариантов и есть правильный");
            IsPublished = true;
        }

        public int GetQuestionCount()
        {
            return questions.Count;
        }

        private void EnsureNotPublished()
        {
            if (IsPublished) throw new InvalidOperationException("Тест уже опубликован");
        }
    }
}
