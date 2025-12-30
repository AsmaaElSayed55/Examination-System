using OOP_Exam;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OOP_Exam
{
    public class MCQ :Question 
    {
        //public List<string> Choices {  get; set; }
        //public int RightAnswerId { get; set; }
        public override void Display()
        {
            Console.WriteLine($"{Header}: {Body}");
            foreach (var answer in Answers)
            {
                Console.WriteLine(answer);
            }
        }

    }
}
