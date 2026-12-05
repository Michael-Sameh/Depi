namespace Numbers_Statistics
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("How many numbers do you want to enter?");
            if (!int.TryParse(Console.ReadLine(), out int size))
            {
                Console.WriteLine("invalid size!");
            }
            else
            {
                if (size >= 0)
                {
                    int[] numbers = new int[size];
                    int i = 0;
                    while (i < numbers.Length)
                    {
                        Console.WriteLine($"Enter number {i + 1}:");
                        if (int.TryParse(Console.ReadLine(), out numbers[i]))
                        {
                            i++;
                        }
                        else
                        {
                            Console.WriteLine("Invalid number");
                        }
                    }


                    int sum = 0;
                    double avg;
                    int min = numbers[0];
                    int max = numbers[0];

                    foreach (int item in numbers)
                    {
                        sum += item;
                        if (item < min)
                        {
                            min = item;
                        }
                        if (item > max)
                        {
                            max = item;
                        }
                    }

                    avg = (double)sum / numbers.Length;
                    Console.WriteLine($"Total Sum: {sum}");
                    Console.WriteLine($"Average: {avg}");
                    Console.WriteLine($"Maximum Number: {max}");
                    Console.WriteLine($"Minimum Number: {min}");
                }
                else
                {
                    Console.WriteLine("invalid size!");
                }
            }


        }
    }
}
