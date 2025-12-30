using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OOP_Exam
{
    public abstract class Exam
    {
        public int TimeOfExam { set; get; } // by Minutes
        public int NumberOfQustions { set; get; }

        public List<Question> Questions { get; set; }

        // public void ShowExam();
        public abstract void ShowExam();

    }
}
