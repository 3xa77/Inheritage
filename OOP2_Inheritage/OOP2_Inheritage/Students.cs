using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OOP2_Inheritage
{
    internal class Students : Person
    {
        private string studentId;

        public string StudentId
        {
            get { return studentId; }
            set { studentId = value; }
        }

        public Students(string name, string address, string studentId) : base(name, address)
        {
            this.StudentId = studentId;
        }
        public void DisplayStudent()
        {
            DisplayPerson();
            Console.WriteLine("Student ID : " + studentId);
        }

    }
}
