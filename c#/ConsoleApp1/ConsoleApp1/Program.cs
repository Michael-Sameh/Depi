namespace ConsoleApp1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int n;
            List<int> grades = new List<int>();
            Console.WriteLine("how many students to enter?");
            if (int.TryParse(Console.ReadLine(), out n))
            {
                for (int i = 0; i < n; i++)
                {
                    if (int.TryParse(Console.ReadLine(), out int g)) {
                        if (g > 0 && g < 100)
                        {
                            grades.Add(g);
                        }
                    }
                }
            }
            int sum = 0;
            foreach (int g in grades)
            {
                sum += g;
            }

        }
    }
}