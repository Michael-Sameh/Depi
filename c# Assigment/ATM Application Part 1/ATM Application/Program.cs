using System.Diagnostics.Metrics;
using System.Numerics;

namespace ATM_Application
{
    internal class Program
    {
        static void Main(string[] args)
        {
            decimal balance = 3000m;
            Console.WriteLine("Enter the amount to withdraw:");
            if(!decimal.TryParse(Console.ReadLine(), out decimal withdrawn))
            {
                Console.WriteLine("Invalid input! Please enter a valid numeric amount.");
            }else
            {
                if(withdrawn>0 && withdrawn<=balance)
                {
                    balance-=withdrawn;
                    Console.WriteLine($"Withdrawal successful! Your remaining balance is: {balance}");
                }else
                {
                    if(withdrawn > balance)
                    {
                        Console.WriteLine("Insufficient funds!");
                    }else
                    {
                        Console.WriteLine("Amount must be greater than zero!");
                    }
                }
            }
        }
    }
}
