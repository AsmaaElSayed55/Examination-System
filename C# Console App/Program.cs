using OOP_Exam;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
namespace OOP_Exam
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Welcome to Our System , Please Enter Your Name");
            string TeacherName=Console.ReadLine();
            Console.WriteLine($"Welcome {TeacherName} , Do You Want to Create Exam , if Yes Enter 1 Or No Enter 0");
            int.TryParse(Console.ReadLine(), out int input);
            if (input == 0)
            {
                Console.WriteLine("Happy To Work With You ! ");
            }
            else if (input == 1)
            {
                Console.WriteLine("Please Enter Exam Id ");
                int.TryParse(Console.ReadLine(), out int Id);

                Console.WriteLine("Please Enter Exam Subject ");
                string Exam_Name = Console.ReadLine();

                Subject subject = new Subject
                {
                    Id = Id, 
                    Name = Exam_Name
                };

                Console.WriteLine("Enter Time You Want");
                int.TryParse(Console.ReadLine(), out int Time);

                Console.WriteLine("Enter Exam Type , Final --> 1 , Practical --> 0");
                int.TryParse(Console.ReadLine(), out int Exam_Type);
                if (Exam_Type == 1)
                {
                    subject.SubjectExam = new Final();
                    Console.WriteLine("Enter Number Of MCQ Questions You Want");
                    int.TryParse(Console.ReadLine(), out int mcqnum);

                    Console.WriteLine("Enter Number Of True Or False Questions You Want");
                    int.TryParse(Console.ReadLine(), out int tfnum);

                    subject.CreateExam(Time, mcqnum+tfnum);
                    subject.SubjectExam.Questions = Question.CreateMCQQuestions(mcqnum);
                    subject.SubjectExam.Questions = Question.CreateTrueOrFalseQuestions(tfnum);

                }
                else if (Exam_Type == 0)
                {
                    subject.SubjectExam = new Practical();
                    Console.WriteLine("Enter Number Of Questions You Want");
                    int.TryParse(Console.ReadLine(), out int num);

                    subject.CreateExam(Time, num);
                    subject.SubjectExam.Questions = Question.CreateMCQQuestions(num);
                }
                else
                {
                    Console.WriteLine("Please Enter Valid Number");
                }
                
                subject.SubjectExam.ShowExam();
            }
            else
            {
                Console.WriteLine("Please Enter Valid Number");

            }
           
        }
    }
}
