using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Task
{
    internal class PartTimeInstructor : Instructor,IPrintable
    {
        public int Hours { get; set; }
        public decimal HourRate { get; set; }
        public PartTimeInstructor(int id, string name, string email,int hours,decimal hourrate) : base(id, name, email)
        {
            Hours = hours;
            HourRate = hourrate;
        }

        public void Print()
        {
            Console.WriteLine($"Id : {Id}, Name : {Name}, Email : {Email}, Hours : {Hours}, Hour Rate : {HourRate}");
        }
    }
}
