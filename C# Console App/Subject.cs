using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OOP_Exam
{
    public class Subject
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public Exam SubjectExam { get; set; }

        public void CreateExam(int Time , int num)
        {
            SubjectExam.TimeOfExam=Time;
            SubjectExam.NumberOfQustions=num;   
        }
        
    }
}
