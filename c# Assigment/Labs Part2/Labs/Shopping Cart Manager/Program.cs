namespace Shopping_Cart_Manager
{
    internal class Program
    {
        static void Main(string[] args)
        {
            List<double> prices = new List<double>();
            double p;
            while (true)
            {
                Console.WriteLine($"Write Price For item no.{prices.Count + 1} ");
                if (double.TryParse(Console.ReadLine(), out p))
                {
                    if (p == 0)
                    {
                        break;
                    }
                    else if (p < 0)
                    {
                        Console.WriteLine("Invalid Price must be greater than zero!");
                    }
                    else
                    {
                        prices.Add(p);
                    }
                }
                else
                {
                    Console.WriteLine("Invalid Price");
                }
            }
            PrintReceipt(prices);
            PrintReceipt(prices, 10);
        }
        static void PrintReceipt(List<double> prices)
        {
            double sum = 0;
            foreach (double price in prices)
            {
                sum += price;
            }
            Console.WriteLine($"Total Bill: {sum}");
        }

        static void PrintReceipt(List<double> prices, double discount)
        {
            double sum = 0;
            foreach (double price in prices)
            {
                sum += price;
            }
            Console.WriteLine($"Discounted Total Bill: {sum - (sum * (discount / 100))}");
        }
    }
}
