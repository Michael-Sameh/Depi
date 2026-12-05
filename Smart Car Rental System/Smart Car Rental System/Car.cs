using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Smart_Car_Rental_System
{
    internal class Car
    {
        public string Id { get; set; }
        public string Model { get; set; }
        public int Year { get; set; }
        public string Condition { get; set; }
        public bool Available { get; set; }
        public Status status { get; set; }

        private static int ID;

        static Car()
        {
            ID = 0;
        }

        public Car(string model,int year ,string condition, bool available, Status _status)
        {
            
            ID++;
            Id = $"CAR-{ID:D3}";
            Model = model;
            Year = year;
            Condition = condition;
            Available = available;
            status = _status;
            Branch.TotalVEHICLES++;
        }
        public static void Rent(List<Customer> customers,List<Transaction> transactions,List<Car>cars)
        {
            try {
                Car car;
                Console.Write("Enter Customer ID: ");
                string customer_id = Console.ReadLine();
                Customer customer = Branch.FindCustomer(customers, customer_id);
                if (AvailableCars(cars))
                {
                    Console.Write("Enter Car ID to rent: ");
                        string car_id = Console.ReadLine();
                        car = Branch.FindCar(cars, car_id);
                        if (!car.Available)
                        {
                            Console.WriteLine($"Car {car.Id} is not available(Status: {car.status}).");
                        }
                        else
                        {
                            Console.WriteLine($"Car [{car.Id}] {car.Model} {car.Year} rented by {customer.Name}.Due date: {DateTime.Now.AddDays(14):dd/MM/yy}");

                            transactions.Add(new(car, customer.Id));

                            car.Available = false;
                            car.status = Status.Rented;
                            customer.ActiveRentals++;
                        }
                }
            }catch (Exception e) { Console.WriteLine(e.Message); }
        }
        
        public static void Return(List<Customer> customers, List<Transaction> transactions, List<Car> cars)
        {
            
            try
            {
                Console.Write("Enter Car ID to Return: ");
                string car_id = Console.ReadLine();
                Car car = Branch.FindCar(cars, car_id);
                if (car.status != Status.Rented)
                {
                    Console.WriteLine($"Car [{car.Id}] is not currently rented.");
                }
                else
                {
                        Transaction transaction = FindTransaction(transactions, car);
                        transaction.EndTransaction();
                        car.status = Status.Available;
                        car.Available = true;

                        Customer customer = Branch.FindCustomer(customers, transaction.Customer_Id);
                        customer.ActiveRentals--;

                        Console.WriteLine($"Car [{car.Id}]: {car.Model} {car.Year} returned.");
                        if (transaction.IsLate)
                        {
                            Console.WriteLine($@"Late return fee: {transaction.Fee} EGP");
                        }
                        else
                        {
                            Console.WriteLine("Returned on time. No late fee.");
                        }
                }
            } catch (Exception e) { Console.WriteLine(e.Message); }
            
        }
        
        private static Transaction FindTransaction(List<Transaction> transactions, Car car)
        {
            foreach (var item in transactions)
            {
                if(item.car==car && item.Status == true)
                {
                    return item;
                }
            }
            throw new Exception("No active transaction for this car.");
        }
       

        

        public static bool AvailableCars(List<Car> cars)
        {
            Console.WriteLine(@$"Available Fleet:
----------------------------------");
            bool hasAvailableCars = false;
            foreach (var item in cars)
            {
                if (item.Available)
                {
                    Console.WriteLine(item);
                    hasAvailableCars = true;
                }
            }
            if (!hasAvailableCars)
            {
                Console.WriteLine("No available cars found.");
            }
            return hasAvailableCars;
        }

        public static void AllFleet(List<Car> cars)
        {
            if (cars.Count > 0)
            {
                Console.WriteLine($@"All Fleet
----------------------------------");
                foreach (var item in cars)
                {
                    Console.WriteLine(item);
                }
            }
            else
            {
                Console.WriteLine("No cars found in system.");
            }
        }


        public override string ToString()
        {
            return $"Car [{Id}] - {Model} {Year} | Condition: {Condition} | {status}";
        }
    }
}
