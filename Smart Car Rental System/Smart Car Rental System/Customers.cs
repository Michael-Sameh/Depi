using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Smart_Car_Rental_System
{
    internal class Customer:Users
    {
        public DateTime Joined { get; set; }
        public int ActiveRentals;
        private static int ID;

        static Customer()
        {
            ID = 0;
        }
        public Customer(string name, string phone,string email = "N/A") : base(name, phone, email)
        {
            ID++;
            Id = $"CUST-{ID:D3}";
            Joined = DateTime.Now;
            ActiveRentals = 0;
            Branch.TotalCustomers++;
        }
        public override string ToString()
        {
            return @$"--- CUSTOMER PROFILE ---
ID : {Id} | Name : {Name} | Joined : {Joined:dd/MM/yy}
Phone : {Phone} | Email : {Email} | Active Rentals : {ActiveRentals}";
        }
    }
}
