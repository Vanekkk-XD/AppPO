using System;
using System.Collections.Generic;

namespace TestingApp
{
    public class Subject
    {
        public string Name { get; private set; }

        public Subject(string name)
        {
            if (string.IsNullOrWhiteSpace(name)) throw new ArgumentException("Строка не может быть пустой", nameof(name));
            Name = name;
        }
    }
}
