using System;
using System.Collections.Generic;
using System.Linq;

namespace TestingApp
{
    public class TestingSystem
    {
        private readonly List<Test> tests = new List<Test>();

        public TestingSystem()
        {
        }

        public void AddTest(Test test)
        {
            if (test == null) throw new ArgumentNullException(nameof(test));
            if (!tests.Contains(test)) tests.Add(test);
        }

        public void RemoveTest(Test test)
        {
            tests.Remove(test);
        }

        public List<Test> GetAvailableTests()
        {
            return tests.Where(t => t.IsPublished).ToList();
        }
    }
}
