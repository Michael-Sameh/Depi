using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ATM_Application
{
    internal class Client
    {
        private decimal balance;
        public Client(decimal balance)
        {
            this.balance = balance;
        }
        public void withdraw()
        {
            Console.WriteLine("Enter the amount to withdraw:");
            if (!decimal.TryParse(Console.ReadLine(), out decimal withdrawn))
            {
                Console.WriteLine("Invalid input! Please enter a valid numeric amount.");
            }
            else
            {
                if (withdrawn > 0 && withdrawn <= balance)
                {
                    balance -= withdrawn;
                    Console.WriteLine($"Withdrawal successful! Your remaining balance is: {balance}");
                }
                else
                {
                    if (withdrawn > balance)
                    {
                        Console.WriteLine("Insufficient funds!");
                    }
                    else
                    {
                        Console.WriteLine("Amount must be greater than zero!");
                    }
                }
            }
        }
    }
}
