using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Examination_System_console_app_
{
    public class MultipleChoice:Question
    {
        public string[] Choices { get; set; } // array for choices
        public List<int> CorrectAnswers { get; set; } //list(correct answer) 

        public MultipleChoice(string header, int marks, Level level, string[] choices, List<int> correctAnswers)
            : base(header, marks, level)
        {
            Choices = choices;
            CorrectAnswers = correctAnswers;
        }

        public override void Display()
        {
            Console.WriteLine(Header);
            for (int i = 0; i < Choices.Length; i++)
                Console.WriteLine($"{i + 1}. {Choices[i]}");
        }

        public override bool CheckAnswer(string answer)
        {
            // convert answer to 1 ,2 
            string[] converttosplit = answer.Split(',');
            List<int> answers = new List<int>();
            for(int i =0;i< converttosplit.Length; i++)
            {
                if (int.TryParse(converttosplit[i].Trim(), out int numbers)) answers.Add(numbers);
            }
            //If the number of answers is different from the number of correct → false
            if (answers.Count != CorrectAnswers.Count)
                return false;
            // sort array and list to check correct answer
            answers.Sort();
            CorrectAnswers.Sort();
            for (int i = 0; i < answers.Count; i++)
            {
                if (answers[i] != CorrectAnswers[i])
                    return false;
            }
            return true; 
        }

    }
}
