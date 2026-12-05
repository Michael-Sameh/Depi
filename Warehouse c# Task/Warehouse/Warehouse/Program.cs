namespace Warehouse
{
    internal class Program
    {
        static void Main(string[] args)
        {
            WareHouse myWarehouse = new WareHouse("Central Hub", "Cairo, Egypt", "Main Branch",2);

            Product prod1 = new Product (101,"Premium Laptop",3000);
            Product prod2 = new Product (102,"Wireless Mouse" ,5422);
            Product prod3 = new Product (103,"Mechanical Keyboard",5762);

            Console.WriteLine("==========================Add==========================");
            myWarehouse.Add(prod1);
            myWarehouse.Add(prod2);
            Console.WriteLine($"Count: {myWarehouse.Count}");
            Console.WriteLine($"Capacity: {myWarehouse.Capacity}");
            Console.WriteLine("==============================AddWithResize===========================");
            myWarehouse.Add(prod3);
            Console.WriteLine($"Count: {myWarehouse.Count}");
            Console.WriteLine($"Capacity: {myWarehouse.Capacity}");
            Console.WriteLine("========================foreach=====================");
            foreach (var item in myWarehouse)
            {
                Console.WriteLine(item);
            }
            Console.WriteLine($"Count: {myWarehouse.Count}");
            Console.WriteLine("=====================Remove========================");
            myWarehouse.Remove(prod1);
            foreach (var item in myWarehouse)
            {
                Console.WriteLine(item);
            }
            Console.WriteLine($"Count: {myWarehouse.Count}");
        }
    }
}
