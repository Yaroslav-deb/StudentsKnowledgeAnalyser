using StudentsKnowledgeAnalyser.Forms;

namespace StudentsKnowledgeAnalyser
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            ApplicationConfiguration.Initialize();

            Application.Run(new MainForm());
        }
    }
}