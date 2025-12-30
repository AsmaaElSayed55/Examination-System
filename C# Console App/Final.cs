using OOP_Exam;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.ConstrainedExecution;
using System.Text;
using System.Threading.Tasks;

namespace OOP_Exam
{
    public class Final : Exam
    {
        public override void ShowExam()
        {
            int score = 0;
            foreach (var q in Questions)
            {
                q.Display();
                Console.Write("Your Answer: ");
                int input = int.Parse(Console.ReadLine());
                if (input == q.RightAnswerId)
                    score += q.Mark;
            }

            Console.WriteLine($" Final Score: {score} / {TotalMark()}");
        }

        private int TotalMark() =>
            Questions.Sum(q => q.Mark);
    }
}
