namespace Student_Grades
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int n;
            Console.WriteLine("how many students to enter?");
            if (int.TryParse(Console.ReadLine(), out n))
            {
                if (n >= 0)
                {
                    int[] grades = new int[n];
                    int i = 0;
                    while (i < grades.Length)
                    {
                        Console.WriteLine($"Enter student no.{i + 1}:");
                        if (int.TryParse(Console.ReadLine(), out int g))
                        {
                            if (g > 0 && g < 100)
                            {
                                grades[i] = g;
                                i++;
                            }
                            else
                            {
                                Console.WriteLine("not between 0 & 100");
                            }
                        }
                        else
                        {
                            Console.WriteLine("invalid number");
                        }
                    }
                    Console.WriteLine($"Total Without Bonus : {calculateTotal(grades)}");
                    Console.WriteLine($"Total With Bonus : {calculateTotal(grades, 5)}");
                }
                else
                {
                    Console.WriteLine("invalid size!");
                }
            }
            else
            {
                Console.WriteLine("invalid size!");
            }


        }
        static int calculateTotal(int[] grades)
        {
            int sum = 0;
            foreach (int item in grades)
            {
                sum += item;
            }
            return sum;
        }
        static int calculateTotal(int[] grades, int bonus)
        {
            int sum = 0;
            foreach (int item in grades)
            {
                sum += item;
            }
            return sum + bonus;
        }
    }
}
