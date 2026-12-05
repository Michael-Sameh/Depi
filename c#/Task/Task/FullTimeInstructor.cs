using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Task
{
    internal class FullTimeInstructor : Instructor,IPrintable
    {
        public decimal Salary { get; set; }
        public decimal Bonus { get; set; }
        public FullTimeInstructor(int id, string name, string email, decimal salary, decimal bonus) : base(id, name, email)
        {
            Salary = salary;
            Bonus = bonus;
        }
        public void Print()
        {
            Console.WriteLine($"Id : {Id}, Name : {Name}, Email : {Email}, Salary : {Salary}, Bonus : {Bonus}");
        }
    }
}
