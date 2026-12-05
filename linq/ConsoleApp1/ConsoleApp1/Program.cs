using System.Linq;

namespace ConsoleApp1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region overiew
            //int[] numbers = [5, 10, 8, 3, 6, 12];
            //IEnumerable<int> squey = from num in numbers where num % 2 == 0 orderby num select num;
            //IEnumerable<int> mquery = numbers.Where(num => num % 2 == 0).OrderBy(n => n);
            //foreach (var item in squey)
            //{
            //    Console.Write(item + " ");
            //}
            //Console.WriteLine();
            //Console.WriteLine("-------------------------");
            //foreach (var item in mquery)
            //{
            //    Console.Write(item + " ");

            //}
            //List<int> numbers = [5, 4, 1, 3, 9, 8, 6, 7, 2, 0];
            //var q1 = numbers.Where(n => n > 7 || n < 3);
            //foreach (var item in q1)
            //{
            //    Console.WriteLine(item);
            //}
            //Console.WriteLine("------------------------");
            //var q2 = numbers.Where(n => n > 7 || n < 3).OrderBy(n => n);
            //foreach (var item in q2)
            //{
            //    Console.WriteLine(item);
            //}
            //Console.WriteLine("------------------------");
            //string[] groupingQuery = ["carrots", "cabbage", "broccoli", "beans", "barley"];
            //var q3 = groupingQuery.GroupBy(n => n[0]);
            //foreach (var item in q3)
            //{
            //    Console.WriteLine(item.Key);
            //    foreach (var item1 in item)
            //    {
            //        Console.WriteLine(item1);
            //    }
            //    Console.WriteLine("------------------------------");
            //}
            //Console.WriteLine("------------------------------------------------------------------");
            //var q4 = from item in groupingQuery group item by item[0];
            //foreach (var item in q4)
            //{
            //    Console.WriteLine(item.Key);
            //    foreach (var item1 in item)
            //    {
            //        Console.WriteLine(item1);
            //    }
            //    Console.WriteLine("------------------------------");
            //}
            //Console.WriteLine("------------------------------------------------------------------");

            //List<int> numbers1 = [5, 4, 1, 3, 9, 8, 6, 7, 2, 0];
            //List<int> numbers2 = [15, 14, 11, 13, 19, 18, 16, 17, 12, 10];
            //double avg = numbers1.Average();
            //var concatedlist = numbers1.Concat(numbers2);
            //foreach (var item in concatedlist)
            //{
            //    Console.WriteLine(item);
            //}

            //int[] ids = [111, 114, 112];
            //var query = from c in countries
            //            where ids.Contains(c.id)
            //            select new
            //            {
            //                Fname = c.Name,
            //                ar = c.Area
            //            };
            //foreach (var item in query)
            //{
            //    Console.WriteLine(item.Fname + " " + item.ar);
            //}

            #endregion


            //string[] words = ["the", "quick", "brown", "fox", "jumps"];
            //var query=from word in words where word.Length ==3 select word;
            //var query = words.Where(w => w.Length == 3);


            //List<string> words = ["an", "apple", "a", "day"];
            //var query = from word in words select word.Substring(0, 1);
            //var query = words.Select(w => w.Substring(0, 1));
            //List<string> phrases = ["an apple a day", "the quick brown fox"];
            //var query=from p in phrases from w in p.Split(" ") select w;
            //var query = phrases.SelectMany(p => p.Split(" "));
            //foreach (var item in query)
            //{
            //    Console.WriteLine(item);
            //}






        }
        //        record City(string Name, long Population);
        //        record Country(string Name, double Area, long Population, List<City> Cities,int id);
        //        record Product(string Name, string Category);

        //        static readonly City[] cities = [
        //    new City("Tokyo", 37_833_000),
        //    new City("Delhi", 30_290_000),
        //    new City("Shanghai", 27_110_000),
        //    new City("São Paulo", 22_043_000),
        //    new City("Mumbai", 20_412_000),
        //    new City("Beijing", 20_384_000),
        //    new City("Cairo", 18_772_000),
        //    new City("Dhaka", 17_598_000),
        //    new City("Osaka", 19_281_000),
        //    new City("New York-Newark", 18_604_000),
        //    new City("Karachi", 16_094_000),
        //    new City("Chongqing", 15_872_000),
        //    new City("Istanbul", 15_029_000),
        //    new City("Buenos Aires", 15_024_000),
        //    new City("Kolkata", 14_850_000),
        //    new City("Lagos", 14_368_000),
        //    new City("Kinshasa", 14_342_000),
        //    new City("Manila", 13_923_000),
        //    new City("Rio de Janeiro", 13_374_000),
        //    new City("Tianjin", 13_215_000)
        //];

        //        static readonly Country[] countries = [
        //            new Country ("Vatican City", 0.44, 526, [new City("Vatican City", 826)],111),
        //    new Country ("Monaco", 2.02, 38_000, [new City("Monte Carlo", 38_000)],120),
        //    new Country ("Nauru", 21, 10_900, [new City("Yaren", 1_100)],135),
        //    new Country ("Tuvalu", 26, 11_600, [new City("Funafuti", 6_200)],114),
        //    new Country ("San Marino", 61, 33_900, [new City("San Marino", 4_500)],112),
        //    new Country ("Liechtenstein", 160, 38_000, [new City("Vaduz", 5_200)],178),
        //    new Country ("Marshall Islands", 181, 58_000, [new City("Majuro", 28_000)],657),
        //    new Country ("Saint Kitts & Nevis", 261, 53_000, [new City("Basseterre", 13_000)],835)
        //        ];
    }
}
