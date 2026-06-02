using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OOP2_Inheritage
{
    internal class Person
    {
        protected string name;
        protected string address;

        public string Name
        {
            get { return name; }
            set { name = value; }
        }
        public string Address
        {
            get { return address; }
            set { address = value; }
        }
        public Person(string name, string address) 
        {
            this.name = name;
            this.address = address;
        }

        public void DisplayPerson()
        {
            Console.WriteLine("Nama : " + name);
            Console.WriteLine("Addres : " + address);
        }
    }
}
