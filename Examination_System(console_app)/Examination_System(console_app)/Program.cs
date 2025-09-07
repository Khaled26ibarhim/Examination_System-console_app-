namespace Examination_System_console_app_
{
    public enum Level
    {
        Easy=1 ,
        Medium=2 ,
        Hard =3
    }
    public enum Examtype
    {
        Practical=1,
        Final =2
    }

    internal class Program
    {
        static List<Question> questionBank = new List<Question>();

        static void Main(string[] args)
        {
            while (true)
            {
                Console.WriteLine("............ Examination System ...............");
       
                Console.WriteLine("1. Doctor Mode");
                Console.WriteLine("2. Student Mode");
                Console.WriteLine("3. Exit");
                int choice = vaildinteger("Choose option: ");
                if (choice == -1) break;
                switch (choice)
                {
                    case 1:
                        DoctorMode();
                        break;
                    case 2:
                        StudentMode();
                        break;
                    case 3:
                        Environment.Exit(0);
                        break;
                    default:
                        Console.WriteLine(  "enter the correct choice");
                        break;
                }

            }

            static void DoctorMode()
            {
                int numberofquestion = vaildinteger("How many questions to add? ");
                if (numberofquestion == -1) return;
                for (int i = 0; i < numberofquestion; i++)
                {
                    int type_question;
                    int levelChoice;
                    while (true)
                    {
                        Console.WriteLine($"Adding Question {i + 1}:-");
                        type_question = vaildinteger("Select type: 1.True/False  2.Choose One  3.Multiple Choice");
                        if (type_question == -1) return;
                        if (type_question >= 1 && type_question <= 3) break;
                         Console.WriteLine("your choice out of scope");    
                    }

                    while (true)
                    {
                        levelChoice = vaildinteger("Select level: 1.Easy  2.Medium  3.Hard");
                        if (levelChoice == -1) return;
                        if (levelChoice >= 1 && levelChoice <= 3)
                            break;
                        Console.WriteLine("your choice out of scope");
                    }
                    Level level = (Level)levelChoice;



                    string header = Check_vaild_string("Enter question header: ");
                    if (header == "") return;

                    
                    int marks = vaildinteger("Enter marks: ");
                    if(marks == -1) return;
                    switch (type_question)
                    {
                        case 1://true or false
                            Console.Write("Enter correct answer (true/false): ");
                            string answerss = Console.ReadLine();
                            if (!bool.TryParse(answerss, out bool anss))
                            {
                                Console.WriteLine("Invalid input"); return;
                            }
                            questionBank.Add(new Trueorfalse(header, marks, level, anss));
                            break;
                        case 2://choice one
                            string[] questionchoices = new string[4];
                            for (int c = 0; c < 4; c++)
                            {
                                questionchoices[c] = Check_vaild_string($"Choice {c + 1}:- ");
                                if (questionchoices[c] == "") return;
                            }
                            int correct;
                            while (true)
                            {
                                correct = vaildinteger("Enter correct choice number from 1 to 4: ");
                                if (correct == -1) break;
                                if (correct >=1 && correct <= 4)
                                    break;
                                Console.WriteLine("Your choice out of scope. Try again.");
                            }
                            questionBank.Add(new ChooseOne(header, marks, level, questionchoices,correct ));
                            break;
                           
                           
                        case 3://multiple choice

                            string[] questionschoices = new string[4];
                            for (int m = 0; m < 4; m++)
                            {
                                questionschoices[m] = Check_vaild_string($"Choice {m + 1}:- ");
                                if (questionschoices[m] == "") return;
                            }
                            List<int> corrects = new List<int>();
                            string qusmultipleinput = Check_vaild_string("Enter correct answers (comma separated, e.g. 1,3): ");
                            if (qusmultipleinput == "") return;
                            string[] ssplitt = qusmultipleinput.Split(',');
                            for(int s = 0; s< ssplitt.Length; s++)
                            {
                                if (int.TryParse(ssplitt[s].Trim(),out int numberchoices))
                                {
                                    if (numberchoices >= 1 && numberchoices <= 4) 
                                        corrects.Add(numberchoices);
                                    else
                                        Console.WriteLine("Your choice out of scope. Try again.");
                                }
                                else Console.WriteLine("invaild");
                            }
                            questionBank.Add(new MultipleChoice(header, marks, level, questionschoices, corrects));
                            break;
                        default:
                            Console.WriteLine("enter the correct choices");
                            break; 

                    }
                }
            }
            static void StudentMode()
            {
                // input exam type 
                int choice_exa;
                int levelChoice;
                while (true)
                {
                    choice_exa = vaildinteger("Select exam type: 1.Practical  2.Final");
                    if(choice_exa == 0) return;
                    if (choice_exa >= 1 && choice_exa <= 2) break;
                    Console.WriteLine("Your choice out of scope. Try again.");
                }
                Examtype examType = (Examtype)choice_exa;

                //input question level
                while (true)
                {
                    levelChoice = vaildinteger("Select level: 1.Easy  2.Medium  3.Hard");
                    if(levelChoice == 0) return;    
                    if(levelChoice >= 1 && levelChoice <= 3) break;
                    Console.WriteLine("Your choice out of scope. Try again.");
                }
                Level level = (Level)levelChoice;

                // Get qusetion with the same level
                List<Question> Typequestions = new List<Question>();
                for(int i =0; i<questionBank.Count; i++)
                {
                    if (questionBank[i].Level == level) Typequestions.Add(questionBank[i]); 
                }
                //Check the bank 
                if (Typequestions.Count == 0)
                {
                    Console.WriteLine("No questions available for this level!");
                    return;
                }
                // Determine exam questions
                List<Question> EExamQuestions = new List<Question>();
                if (examType == Examtype.Practical)
                {
                    int half_questions = Typequestions.Count / 2;
                    for (int i = 0; i < half_questions; i++)
                    {
                        EExamQuestions.Add(Typequestions[i]);
                    }
                }
                else
                {
                    for (int i = 0;i < Typequestions.Count; i++)
                    {
                        EExamQuestions.Add(Typequestions[i]);
                    }
                }

                //Exam grades
                double score = 0.0;
                double total = 0.0;
                for(int i=0;i<EExamQuestions.Count;i++)
                {
                    total += EExamQuestions[i].Marks;

                }

                // Exam questions
                for (int i= 0; i < EExamQuestions.Count; i++)
                {
                    EExamQuestions[i].Display();
                    Console.WriteLine("please Enter Your Answer:- ");
                    var answers = Console.ReadLine(); 
                    if (answers == "") return;
                    if (EExamQuestions[i].CheckAnswer(answers)) score += EExamQuestions[i].Marks;
                }
     
                Console.WriteLine(" score is >>> " + score + " final degree>>> " + total);
            }


        }
        public static string Check_vaild_string(string message)
        {
            Console.WriteLine(message);
            string input = Console.ReadLine();
            if (string.IsNullOrEmpty(input) || int.TryParse(input, out _))
            {
                Console.WriteLine("Invaild Number Maybe Input Is Empty Or Int");
                return "";
            }
            return input;
        }

        public static int vaildinteger(string masssage)
        {
            Console.WriteLine(masssage);
            string input = Console.ReadLine();
            if (input == null || !int.TryParse(input, out int numm))
            {
                Console.WriteLine("invaild input");
                return -1;
            }
            return numm;
        }
    }
}
