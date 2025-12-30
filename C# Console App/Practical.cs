using OOP_Exam;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OOP_Exam
{
    public class Practical : Exam
    {
        public override void ShowExam()
        {
            foreach (var q in Questions)
            {
                q.Display();
                Console.Write("Your Answer: ");
                int input = int.Parse(Console.ReadLine());
            }

            Console.WriteLine(" Correct Answers:");
            foreach (var q in Questions)
            {
                Console.WriteLine($"Q: {q.Header} => Correct: {q.RightAnswerId}");
            }
        }

    }
}
