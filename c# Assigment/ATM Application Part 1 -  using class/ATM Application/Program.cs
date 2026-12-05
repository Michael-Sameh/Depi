using System.Diagnostics.Metrics;
using System.Numerics;

namespace ATM_Application
{
    internal class Program
    {
        static void Main(string[] args)
        {

            Client c = new Client(3000);
            c.withdraw();
        }
    }
}
