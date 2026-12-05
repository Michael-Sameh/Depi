using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Task
{
    internal class DepartmentManager : Manager
    {
        public DepartmentManager(int id, string name, string email, DateTime mgrstartdate, Instructor instruct) : base(id, name, email, mgrstartdate,instruct)
        {
        }

        public override void EvaluateInstructor(decimal EvaluationPercent)
        {
            Console.WriteLine($"Manager {Name} is Department Manager Evaluted Instructor {instructor.Name} with {EvaluationPercent}");
        }
    }
}
