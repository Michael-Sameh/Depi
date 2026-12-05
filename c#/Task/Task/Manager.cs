using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Task
{
    internal abstract class Manager
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Email { get; set; }
        public DateTime MGRStartDate { get; set; }
        public Instructor instructor {  get; set; }

        public Manager(int id,string name,string email,DateTime mgrstartdate,Instructor instruct)
        {
            Id=id; 
            Name=name; 
            Email=email; 
            MGRStartDate=mgrstartdate;
            instructor = instruct;
        }

        public abstract void EvaluateInstructor(decimal EvaluationPercent);
    }
}
