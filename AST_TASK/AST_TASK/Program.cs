namespace AST_TASK
{
    internal class Program
    {
        static void Main(string[] args)
        {
            List<Package> packages = new List<Package>();
            for(int i=0;i<2;i++)
            {

                Console.WriteLine($"item no. {i+1}");
                string code;
                do
                {
                    Console.Write("Enter code :");
                    code = Console.ReadLine();
                    if (code == "")
                    {
                        Console.WriteLine("Enter Valid Code");
                    }
                    else
                    {
                        break;
                    }
                } while (true);



                Console.Write("Enter category :");
                string category = Console.ReadLine();
                if (category == "")
                    category = "General";

                Console.Write("Enter weight(KG) :");
                double weight;
                if (!double.TryParse(Console.ReadLine(), out double weight_result))
                {
                    weight = 2.0;
                }
                else
                {
                    weight= weight_result;
                }


                Console.Write("Enter baserate :");
                int baserate;
                if (!int.TryParse(Console.ReadLine(), out int baserate_result))
                {
                    baserate = 100;
                }
                else
                {
                    baserate = baserate_result;
                }



                Console.Write("Enter country :");
                string country = Console.ReadLine();
                if (country == "")
                    country = "Egypt";


                Console.Write("Enter city :");
                string city= Console.ReadLine();
                if (city == "")
                    city = "Alexandria";



                Console.Write("Enter postalcode :");
                int postalcode;
                if (!int.TryParse(Console.ReadLine(), out int postalcode_result))
                {
                    postalcode = 21500;
                }
                else
                {
                    postalcode = postalcode_result;
                }


                packages.Add(new Package(code, category, weight, baserate, new(postalcode, city, country)));
            }
            Console.WriteLine("======================================================================================================");
            foreach (var item in packages)
            {
                Console.WriteLine(item);
                Console.WriteLine("================================================================================");
            }
            
        }
    }
}
