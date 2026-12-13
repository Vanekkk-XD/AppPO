using System;
using System.Collections.Generic;

namespace TestingApp
{
    public class Tutor : Person
    {
        public string Position { get; private set; }

        public Tutor(string lastName, string firstName, string middleName, string position)
            : base(lastName, firstName, middleName)
        {
            Position = position ?? "";
        }

        public Test CreateTest(string title, Subject subject)
        {
            return new Test(title, subject, this);
        }

        public string About()
        {
            return GetFIO() + ", должность: " + Position;
        }
    }
}
