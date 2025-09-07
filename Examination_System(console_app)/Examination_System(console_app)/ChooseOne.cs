using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Examination_System_console_app_
{
    public class ChooseOne:Question
    {
        public string[] Choices { get; set; }
        public int CorrectChoice { get; set; }

        public ChooseOne(string header, int marks, Level level, string[] choices, int correctChoice)
            : base(header, marks, level)
        {
            Choices = choices;
            CorrectChoice = correctChoice;
        }
        public override void Display()
        {
            Console.WriteLine(Header);
            for (int i = 0; i < Choices.Length; i++)
                Console.WriteLine($"{i + 1}: {Choices[i]}");
        }
        public override bool CheckAnswer(string answer)
        {
            if(int.TryParse(answer, out int choice))
            {
                return choice == CorrectChoice;
            }
            return false;
        }

    }
}
