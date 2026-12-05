using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Smart_Car_Rental_System
{
    internal class Manager:Users
    {
        public decimal Salary { get; set; }
        public DateTime Hired { get; set; }
        private static int ID;

        static Manager()
        {
            ID = 0;
        }
        public Manager(string name, string phone, decimal salary, string email = "N/A") : base(name, phone, email)
        {
            ID++;
            Id = $"MGR-{ID:D3}";
            Salary = salary;
            Hired = DateTime.Now;
        }
        public override string ToString()
        {
            return @$"--- MANAGER PROFILE ---
ID : {Id} | Name : {Name} | Phone : {Phone}
Salary : ${Salary} | Hired : {Hired:dd/MM/yy}";
        }
    }
}
