using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Examination_System_console_app_
{
    public abstract class Question
    {
        public string Header { get; set; }
        public int Marks { get; set; }
        public Level Level { get; set; }

        public Question(string header, int marks, Level level)
        {
            Header = header;
            Marks = marks;
            Level = level;
        }

        public abstract void Display();
        public abstract bool CheckAnswer(string answer);
    }
}
