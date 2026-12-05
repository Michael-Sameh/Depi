using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Task
{
    internal class BranchManager : Manager,IPrintable
    {
        public BranchManager(int id, string name, string email, DateTime mgrstartdate,Instructor instruct) : base(id, name, email, mgrstartdate,instruct)
        {
        }

        public override void EvaluateInstructor(decimal EvaluationPercent)
        {
            Console.WriteLine($"Manager {Name} is Branch Manager Evaluted Instructor {instructor.Name} with {EvaluationPercent}");
        }
        public void Print()
        {
            Console.WriteLine($"Id : {Id}, Name : {Name}, Email : {Email}, start date: {MGRStartDate}");
        }
    }
}
