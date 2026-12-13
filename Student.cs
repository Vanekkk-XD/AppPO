using System;
using System.Collections.Generic;

namespace TestingApp
{
    public class Student : Person
    {
        public string Group { get; private set; }

        public Student(string lastName, string firstName, string middleName, string group)
            : base(lastName, firstName, middleName)
        {
            Group = group ?? "";
        }

        public List<Test> ViewAvailableTests(TestingSystem system)
        {
            if (system == null) throw new ArgumentNullException(nameof(system));
            return system.GetAvailableTests();
        }

        public Attempt StartTest(Test test)
        {
            return new Attempt(this, test);
        }
    }
}
