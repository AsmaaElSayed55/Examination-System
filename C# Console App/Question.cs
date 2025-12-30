using OOP_Exam;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OOP_Exam
{
    public abstract class Question
    {
        // Header
        public string Header { get; set; }
        // Body 
        public string Body { get; set; }
        // Mark
        public int Mark { get; set; }

        // Array of Answer 
        // My Answer & Right Answer
        public List<Answer> Answers { get; set; }
        public int RightAnswerId { get; set; }
        public abstract void Display();

        public static List<Question> CreateMCQQuestions(int count)
        {
            var list = new List<Question>();

            for (int i = 1; i <= count; i++)
            {
                Console.WriteLine($"Enter Question {i} MCQ Body ");
                string QuBody=Console.ReadLine();

                Console.WriteLine($"Enter Question {i} MCQ Mark ");
                bool isValid =int.TryParse(Console.ReadLine(), out int mark);
                if (!isValid)
                {
                    Console.WriteLine("Please Enter Valid Number");
                }

                Console.WriteLine($"Enter Choise {1}");
                string choice1=Console.ReadLine();

                Console.WriteLine($"Enter Choise {2}");
                string choice2 =Console.ReadLine();

                Console.WriteLine($"Enter Choise {3}");
                string choice3 =Console.ReadLine();

                Console.WriteLine($"Enter Id Of Correct Answer");
                bool IsValid = int.TryParse(Console.ReadLine(), out int correct);
                while (!IsValid)
                {
                    Console.WriteLine("Please Enter Valid Number");
                }

                list.Add(new MCQ
                {
                    Header = $"Q{i}",
                    Body = QuBody,
                    Mark = mark,
                    Answers = new List<Answer>
                    {
                        new Answer(1, choice1),
                        new Answer(2, choice2),
                        new Answer(3, choice3)
                    },
                    RightAnswerId = correct
                });
            }
            return list;
        }

        public static List<Question> CreateTrueOrFalseQuestions(int count)
        {
            var list = new List<Question>();

            for (int i = 1; i <= count; i++)
            {
                Console.WriteLine($"Enter Question {i} True Or False Body ");
                string QuBody = Console.ReadLine();

                Console.WriteLine($"Enter Question {i} True Or False Mark ");
                bool isValid = int.TryParse(Console.ReadLine(), out int mark);
                while (!isValid)
                {
                    Console.WriteLine("Please Enter Valid Number");
                    isValid = int.TryParse(Console.ReadLine(), out mark);
                }

                Console.WriteLine($"Enter Id Of Correct Answer");
                bool IsValid = int.TryParse(Console.ReadLine(), out int correct);
                while (!IsValid)
                {
                    Console.WriteLine("Please Enter Valid Number");
                    IsValid = int.TryParse(Console.ReadLine(), out correct);
                }

                list.Add(new TrueOrFalse
                {
                    Header = $"Q{i}",
                    Body = QuBody,
                    Mark = mark,
                    Answers = new List<Answer>
                    {
                        new Answer(1,"True"),
                        new Answer(2, "false"),
                    },
                    RightAnswerId = correct
                });
            }
            return list;
        }

    }
}
