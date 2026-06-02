using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OOP2_Inheritage
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Students s = new Students("Andi", "Yogyakarta", "2025001");
            s.DisplayStudent();

            Lecturer l = new Lecturer("Dr. Budi", "Jakarta", "L001");
            l.DisplayLecturer();
        }
    }
}
