using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Examination_System_console_app_
{
    public class Trueorfalse:Question
    {
        public  bool Correctanswer { get; set; }
        public Trueorfalse(string header, int marks, Level level, bool correctAnswer)
            : base(header, marks, level)
        {
            Correctanswer = correctAnswer;
        }
        public override void Display()
        {
            Console.WriteLine($"{Header} (True/False)");
        }
        public override bool CheckAnswer(string answer)
        {
            if (bool.TryParse(answer, out bool userAnswer))
            {
                return userAnswer==Correctanswer;
            }
            return false;
        }
    }
}
