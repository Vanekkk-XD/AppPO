using System;
using System.Collections.Generic;

namespace TestingApp
{
    public abstract class Person
    {
        public string LastName { get; private set; }
        public string FirstName { get; private set; }
        public string MiddleName { get; private set; }

        protected Person(string lastName, string firstName, string middleName)
        {
            if (string.IsNullOrWhiteSpace(lastName)) throw new ArgumentException("Строка не может быть пустой", nameof(lastName));
            if (string.IsNullOrWhiteSpace(firstName)) throw new ArgumentException("Строка не может быть пустой", nameof(firstName));
            LastName = lastName;
            FirstName = firstName;
            MiddleName = middleName ?? "";
        }

        public string GetFIO()
        {
            return (LastName + " " + FirstName + " " + MiddleName).Trim();
        }
    }
}
