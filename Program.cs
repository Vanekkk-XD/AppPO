using System;
using System.Collections.Generic;
using System.Linq;

namespace TestingApp
{
    class Program
    {
        static TestingSystem system = new TestingSystem();
        static List<Test> allTests = new List<Test>();
        static List<Attempt> attempts = new List<Attempt>();

        static void Main(string[] args)
        {
            int selectItem = 0;
            while (selectItem != 3)
            {
                Console.Clear();
                Console.WriteLine("Система тестирования\r\n");
                Console.WriteLine("1 - Войти как тьютор");
                Console.WriteLine("2 - Войти как студент");
                Console.WriteLine("3 - Выход");
                selectItem = ReadInt("> ", 1, 3);
                switch (selectItem)
                {
                    case 1:
                        TutorMenu(ReadTutor());
                        break;
                    case 2:
                        StudentMenu(ReadStudent());
                        break;
                }
            }
        }


        static Tutor ReadTutor()
        {
            Console.Clear();
            string lastName = ReadNonEmpty("Фамилия: ");
            string firstName = ReadNonEmpty("Имя: ");
            Console.Write("Отчество (можно пропустить): ");
            string middleName = Console.ReadLine();
            Console.Write("Должность (можно пропустить): ");
            string position = Console.ReadLine();
            return new Tutor(lastName, firstName, middleName, position);
        }

        static Student ReadStudent()
        {
            Console.Clear();
            string lastName = ReadNonEmpty("Фамилия: ");
            string firstName = ReadNonEmpty("Имя: ");
            Console.Write("Отчество (можно пропустить): ");
            string middleName = Console.ReadLine();
            Console.Write("Группа (можно пропустить): ");
            string group = Console.ReadLine();
            return new Student(lastName, firstName, middleName, group);
        }


        static void TutorMenu(Tutor tutor)
        {
            int selectItem = 0;
            while (selectItem != 4)
            {
                Console.Clear();
                Console.WriteLine("Тьютор: " + tutor.About() + "\r\n");
                Console.WriteLine("1 - Создать тест");
                Console.WriteLine("2 - Опубликовать тест");
                Console.WriteLine("3 - Просмотреть мои тесты");
                Console.WriteLine("4 - Назад");
                selectItem = ReadInt("> ", 1, 4);
                switch (selectItem)
                {
                    case 1:
                        CreateTest(tutor);
                        break;
                    case 2:
                        PublishTest(tutor);
                        break;
                    case 3:
                        ShowTutorTests(tutor);
                        break;
                }
            }
        }

        static void CreateTest(Tutor tutor)
        {
            Console.Clear();
            string title = ReadNonEmpty("Название теста: ");
            Subject subject = new Subject(ReadNonEmpty("Предмет: "));
            Test test = tutor.CreateTest(title, subject);

            do
            {
                test.AddQuestion(ReadQuestion());
                Console.WriteLine("Вопрос добавлен. Всего вопросов: " + test.GetQuestionCount());
            }
            while (ReadYesNo("Добавить еще вопрос? (д/н): "));

            system.AddTest(test);
            allTests.Add(test);
            Console.WriteLine("\r\nТест создан как черновик. Опубликуйте его, чтобы студенты его увидели.");
            Pause();
        }

        static Question ReadQuestion()
        {
            Console.WriteLine();
            string text = ReadNonEmpty("Текст вопроса: ");
            int count = ReadInt("Количество вариантов ответа (2-6): ", 2, 6);
            List<AnswerOption> options;
            do
            {
                options = new List<AnswerOption>();
                for (int i = 1; i <= count; i++)
                {
                    string optionText = ReadNonEmpty("Вариант " + i + ": ");
                    bool isCorrect = ReadYesNo("Он правильный? (д/н): ");
                    options.Add(new AnswerOption(optionText, isCorrect));
                }
                if (!options.Any(o => o.IsCorrect))
                {
                    Console.WriteLine("Нужен хотя бы один правильный вариант! Повторите ввод вариантов.");
                }
            }
            while (!options.Any(o => o.IsCorrect));

            Question question = new Question(text);
            foreach (AnswerOption option in options)
            {
                question.AddOption(option);
            }
            return question;
        }

        static void PublishTest(Tutor tutor)
        {
            Console.Clear();
            List<Test> drafts = allTests.Where(t => t.Author == tutor && !t.IsPublished).ToList();
            if (drafts.Count == 0)
            {
                Console.WriteLine("Нет неопубликованных тестов.");
                Pause();
                return;
            }
            for (int i = 0; i < drafts.Count; i++)
            {
                Console.WriteLine((i + 1) + " - " + drafts[i].Title + " (вопросов: " + drafts[i].GetQuestionCount() + ")");
            }
            int number = ReadInt("Номер теста (0 - отмена): ", 0, drafts.Count);
            if (number == 0)
            {
                return;
            }
            try
            {
                drafts[number - 1].Publish();
                Console.WriteLine("Тест опубликован!");
            }
            catch (InvalidOperationException ex)
            {
                Console.WriteLine("Ошибка: " + ex.Message);
            }
            Pause();
        }

        static void ShowTutorTests(Tutor tutor)
        {
            Console.Clear();
            List<Test> mine = allTests.Where(t => t.Author == tutor).ToList();
            if (mine.Count == 0)
            {
                Console.WriteLine("У вас пока нет тестов.");
            }
            foreach (Test test in mine)
            {
                Console.WriteLine("-----------------------------------------------");
                Console.WriteLine(test.Title + " | Предмет: " + test.Subject.Name +
                    " | " + (test.IsPublished ? "опубликован" : "черновик"));
                int q = 1;
                foreach (Question question in test.Questions)
                {
                    Console.WriteLine(q + ". " + question.Text);
                    foreach (AnswerOption option in question.Options)
                    {
                        Console.WriteLine("   [" + (option.IsCorrect ? "+" : " ") + "] " + option.Text);
                    }
                    q++;
                }
            }
            Pause();
        }


        static void StudentMenu(Student student)
        {
            int selectItem = 0;
            while (selectItem != 4)
            {
                Console.Clear();
                Console.WriteLine("Студент: " + student.GetFIO() + "\r\n");
                Console.WriteLine("1 - Список доступных тестов");
                Console.WriteLine("2 - Пройти тест");
                Console.WriteLine("3 - Мои результаты");
                Console.WriteLine("4 - Назад");
                selectItem = ReadInt("> ", 1, 4);
                switch (selectItem)
                {
                    case 1:
                        Console.Clear();
                        ShowAvailableTests(student);
                        Pause();
                        break;
                    case 2:
                        TakeTest(student);
                        break;
                    case 3:
                        ShowResults(student);
                        break;
                }
            }
        }

        static List<Test> ShowAvailableTests(Student student)
        {
            List<Test> tests = student.ViewAvailableTests(system);
            if (tests.Count == 0)
            {
                Console.WriteLine("Доступных тестов пока нет.");
            }
            for (int i = 0; i < tests.Count; i++)
            {
                Console.WriteLine((i + 1) + " - " + tests[i].Title + " (предмет: " + tests[i].Subject.Name +
                    ", вопросов: " + tests[i].GetQuestionCount() + ", автор: " + tests[i].Author.GetFIO() + ")");
            }
            return tests;
        }

        static void TakeTest(Student student)
        {
            Console.Clear();
            List<Test> tests = ShowAvailableTests(student);
            if (tests.Count == 0)
            {
                Pause();
                return;
            }
            int number = ReadInt("Номер теста (0 - отмена): ", 0, tests.Count);
            if (number == 0)
            {
                return;
            }

            Attempt attempt = student.StartTest(tests[number - 1]);
            int q = 1;
            foreach (Question question in attempt.Test.Questions)
            {
                Console.WriteLine("\r\nВопрос " + q + " из " + attempt.Test.GetQuestionCount() + ": " + question.Text);
                for (int i = 0; i < question.Options.Count; i++)
                {
                    Console.WriteLine("  " + (i + 1) + ") " + question.Options[i].Text);
                }
                Console.WriteLine(question.IsMultipleChoice()
                    ? "(несколько вариантов, номера через пробел)"
                    : "(один вариант)");

                StudentAnswer answer = new StudentAnswer(question);
                foreach (int index in ReadSelection(question.Options.Count))
                {
                    answer.SelectOption(question.Options[index - 1]);
                }
                attempt.AddAnswer(answer);
                q++;
            }

            attempts.Add(attempt);
            Console.WriteLine("\r\nТест завершен. Результат: " + attempt.CalculateScore() +
                " из " + attempt.Test.GetQuestionCount());
            Pause();
        }

        static void ShowResults(Student student)
        {
            Console.Clear();
            List<Attempt> mine = attempts.Where(a => a.Student == student).ToList();
            if (mine.Count == 0)
            {
                Console.WriteLine("Вы еще не проходили тесты.");
            }
            foreach (Attempt attempt in mine)
            {
                Console.WriteLine(attempt.Date.ToString("dd.MM.yyyy HH:mm") + " | " + attempt.Test.Title +
                    " | " + attempt.CalculateScore() + " из " + attempt.Test.GetQuestionCount());
            }
            Pause();
        }


        static int ReadInt(string prompt, int min, int max)
        {
            int value;
            bool correctInput;
            do
            {
                Console.Write(prompt);
                correctInput = int.TryParse(Console.ReadLine(), out value) && value >= min && value <= max;
                if (!correctInput)
                {
                    Console.WriteLine("Ошибка ввода!\r\nПовторите ввод");
                }
            }
            while (!correctInput);
            return value;
        }

        static string ReadNonEmpty(string prompt)
        {
            string value;
            do
            {
                Console.Write(prompt);
                value = Console.ReadLine();
                if (string.IsNullOrWhiteSpace(value))
                {
                    Console.WriteLine("Строка не может быть пустой!");
                }
            }
            while (string.IsNullOrWhiteSpace(value));
            return value.Trim();
        }

        static bool ReadYesNo(string prompt)
        {
            while (true)
            {
                Console.Write(prompt);
                string s = (Console.ReadLine() ?? "").Trim().ToLower();
                if (s == "д" || s == "y") return true;
                if (s == "н" || s == "n") return false;
                Console.WriteLine("Введите \"д\" или \"н\"");
            }
        }

        static List<int> ReadSelection(int count)
        {
            while (true)
            {
                Console.Write("Ваш ответ: ");
                string[] parts = (Console.ReadLine() ?? "").Split(new char[] { ' ', ',' }, StringSplitOptions.RemoveEmptyEntries);
                List<int> result = new List<int>();
                bool correctInput = parts.Length > 0;
                foreach (string part in parts)
                {
                    int value;
                    if (!int.TryParse(part, out value) || value < 1 || value > count)
                    {
                        correctInput = false;
                        break;
                    }
                    if (!result.Contains(value)) result.Add(value);
                }
                if (correctInput) return result;
                Console.WriteLine("Ошибка ввода!\r\nВведите номера от 1 до " + count);
            }
        }

        static void Pause()
        {
            Console.Write("\r\nНажмите \"Ввод\" для продолжения");
            Console.ReadLine();
        }
    }
}
