using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Smart_Car_Rental_System
{
    internal class Transaction
    {
        public int Id { get; private set; }
        public Car car { get; set; }
        public decimal Fee = 0;
        public DateTime Rented { get; set; }
        public DateTime Due { get; set; }
        public DateTime Returned_Date { get; set; }
        public bool IsLate;

        public bool Status { get; set; }

        public string Customer_Id { get; set; }
        
        private static int ID;
        static Transaction()
        {
            ID = 1000;
        }

        public Transaction(Car _car, string customer_Id)
        {
            ID++;
            Id = ID;
            car = _car;
            Rented = DateTime.Now.Date;
            Customer_Id = customer_Id;
            Due = Rented.AddDays(14);
            Status = true;
        }


        public static void RentalHistory(List<Transaction> transactions,List<Customer> customers )
        {
            Console.Write("Enter Customer ID: ");
            string customer_id=Console.ReadLine();
            bool HasTransaction=false;
            try
            {
                Customer cust = Branch.FindCustomer(customers, customer_id);
                if (cust != null)
                {
                    foreach (var item in transactions)
                    {
                        if (item.Customer_Id == cust.Id)
                        {
                            HasTransaction = true;
                            Console.WriteLine(item);
                        }
                    }
                    if (!HasTransaction)
                    {
                        Console.WriteLine("No rental history found.");
                    }
                }
            }
            catch (Exception e)
            {
                Console.WriteLine(e.Message);
            }
        }
        public void EndTransaction()
        {
            Returned_Date= DateTime.Now;
            Status=false;
            IsLate = Returned_Date > Due;
            if (IsLate)
            {
                Fee = (Returned_Date - Due).Days * 150;
            }
           
        }
        public override string ToString()
        {
            string returned;
            string status;
            string fee="None";
            if(Status)
            {
                returned = "Not returned yet";
                status = "Active";
            }else
            {
                returned = Returned_Date.ToString("dd/MM/yy");
                status = "Returned";
               if(IsLate)
                {
                    
                    fee = $"{Fee} EGP";
                }
            }

            return $@"--- Transaction #{Id} ------------------
Car : {car.Model}
Car ID : {car.Id}
Rented : {Rented:dd/MM/yy}
Due : {Due:dd/MM/yy}
Returned : {returned}
Status : {status}
Fee : {fee}";

        }
    }
}
