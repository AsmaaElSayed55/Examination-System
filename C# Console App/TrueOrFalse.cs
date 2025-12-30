using OOP_Exam;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OOP_Exam
{
    public class TrueOrFalse:Question
    {
        public bool RightAnswer { get; set; }
        public override void Display()
        {
            Console.WriteLine($"{Header}: {Body}");
            Console.WriteLine("1. True");
            Console.WriteLine("2. False");
        }
    }
}
