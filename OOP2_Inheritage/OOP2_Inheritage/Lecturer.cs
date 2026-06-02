using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OOP2_Inheritage
{
    internal class Lecturer : Person
    {
        private string lecturerId;

        public string LecturerId
        {
            get { return lecturerId; }
            set { lecturerId = value; }
        }

        public Lecturer(string name,string address, string lecturerId) : base(name, address)
        {
           this.lecturerId=lecturerId;
        }
        public void DisplayLecturer()
        {
            DisplayPerson();
            Console.WriteLine("Lecturer ID : " + lecturerId);
        }

    }
}
