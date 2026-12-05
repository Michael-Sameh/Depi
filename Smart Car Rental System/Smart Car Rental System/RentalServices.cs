using Smart_Car_Rental_System;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Smart_Car_Rental_System
{
    internal static class RentalServices
    {
        //Some Examples
        public static List<Customer> customers = new List<Customer>{
            new Customer("Ahmed Hassan", "01012345678", "ahmed.hassan@gmail.com"),
            new Customer("Nour El-Din", "01198765432", "Nour.El-Din@outlook.com"),
            new Customer("Mariam Youssef", "01234567890", "mariam.youssef@outlook.com")};


        public static List<Car> cars = new List<Car>{ new Car("Toyota Corolla", 2022, "Excellent", true, Status.Available),
                new Car("Hyundai Elantra", 2020, "Fair", false, Status.Maintenance),
                new Car("Nissan Sunny", 2021, "Good", false,Status.Rented ),
                new Car("Fiat Tipo", 2019, "Poor", false, Status.Reserved),
                new Car("Ford", 2024, "Good", true, Status.Available)};



        public static List<Transaction> transactions = new List<Transaction>();
        

        public static Manager manager = new Manager("Michael", "01012345678", 15000m, "michael@email.com");
        public static Branch B1 = new Branch(1, "Elite Auto Rental", "Cairo", "01012345678", "9AM-10PM",manager);

        public static void EntryPoint()
        {
            while (true)
            {
                Console.WriteLine("CAR RENTAL SYSTEM - MAIN MENU");
                Console.WriteLine("-----------------------------");
                Console.WriteLine("1. Branch Information");
                Console.WriteLine("2. Show All Users");
                Console.WriteLine("3. Show Available Cars");
                Console.WriteLine("4. Show All Fleet");
                Console.WriteLine("5. Rent a Car");
                Console.WriteLine("6. Return a Car");
                Console.WriteLine("7. Customer Rental History");
                Console.WriteLine("8. Register New Customer");
                Console.WriteLine("");
                Console.WriteLine("0. Exit");
                Console.WriteLine("");
                Console.WriteLine("Enter your choice:");
                int choice;
                while (true) {
                    if (!int.TryParse(Console.ReadLine(), out choice))
                    {
                        Console.WriteLine("Invalid Choice Must be A Number");
                    }else if(choice>8 || choice<0)  
                    {
                            Console.WriteLine("Invalid Choice Must be In The Options");
                        
                    }else
                    {
                        break;
                    }

                    }
                if (choice == 0)
                {
                    break;
                }
                else if (choice == 1)
                {
                    Console.WriteLine(B1);
                    Console.WriteLine("-----------------------------");
                }
                else if (choice == 2)
                {
                    Console.WriteLine(@$"All Registered Users
----------------------------------");
                    Console.WriteLine(manager);
                    Console.WriteLine("-----------------------------");
                    Users.AllUsers(customers);
                    Console.WriteLine("-----------------------------");
                }
                else if (choice == 3)
                {
                    Car.AvailableCars(cars);
                    Console.WriteLine("-----------------------------");
                }
                else if (choice == 4)
                {
                    Car.AllFleet(cars);
                    Console.WriteLine("-----------------------------");
                }
                else if (choice == 5)
                {
                    Car.Rent(customers, transactions, cars);
                }
                else if (choice == 6)
                {
                    Car.Return(customers, transactions, cars);
                }
                else if (choice == 7) {
                    Transaction.RentalHistory(transactions, customers);
                }else if (choice==8)
                {
                    Branch.HandleRegisterCustomer(customers);
                }


            }

        }
       

        

       
    }
}
