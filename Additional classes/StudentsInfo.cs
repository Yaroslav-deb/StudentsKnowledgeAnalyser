using System.Collections.Generic;

namespace StudentsKnowledgeAnalyser
{
    public class StudentInfo
    {
        public string Name { get; set; }
        public List<string> Languages { get; set; } = new List<string>();
    }
}