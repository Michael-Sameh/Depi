using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using System.Text;
using System.Threading.Tasks;
using ValidationHelper;

namespace Smart_Car_Rental_System
{
    internal class Branch
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Address { get; set; }
        public string phone;
        public string Phone { get => phone;
            set {
                if (Validate.Phone(value))
                    phone = value;
                else
                    throw new Exception("Phone must contain at least one digit");
            }
        }
        public string Hours {  get; set; }
        public Manager Manager { get; set; }
        static public int TotalCustomers = 0;
        static public int TotalVEHICLES = 0;

        public Branch(int id,string name , string address, string phone,string hours,Manager manager)
        {
            Id = id;
            Name = name;
            Address = address;
            Phone = phone;
            Hours = hours;
            Manager = manager;
        }

        public static Customer FindCustomer(List<Customer> customers, string customer_id)
        {
            foreach (var item in customers)
            {
                if (item.Id == customer_id.ToUpper())
                {
                    return item;
                }
            }
            throw new Exception("Customer not found.");
            
        }
        public static Car FindCar(List<Car> cars, string car_id)
        {
            foreach (var item in cars)
            {
                if (item.Id == car_id.ToUpper())
                {
                    return item;
                }
            }
            throw new Exception("Car not found.");
        }

        public static void HandleRegisterCustomer(List<Customer> customers)
        {
            string name;
            string phone;
            string email;
            while (true)
            {
                try
                {
                    Console.WriteLine("Enter Full Name:");
                     name = Console.ReadLine();
                    Console.WriteLine("Enter Phone Number:");
                     phone = Console.ReadLine();
                    Console.WriteLine("Enter Email Address:");
                     email = Console.ReadLine();
                    customers.Add(new(name, phone, email));
                    break;
                }
                catch (Exception ex)
                {

                    Console.WriteLine(ex.Message);
                }
            }
            
            Console.WriteLine($"Customer: {name} - [{customers[customers.Count - 1].Id}] registered.");
            

        }
        public override string ToString()
        {
            return $@"RENTAL BRANCH INFO
----------------------------------
ID : BR-{Id}
Name : {Name} Branch
Address : {Address}
Phone : {phone}
Hours : {Hours}
Manager : {Manager.Name}
Total Customers : {TotalCustomers}
Total Vehicles : {TotalVEHICLES}";
        }


    }
}
