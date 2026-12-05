using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AST_TASK
{
    internal class Address
    {
        public string Country { get; private set; }
        public string City { get; private set; }
        public int Postalcode { get; private set; }

        public Address(int postalcode, string city, string country) { 
            Country = country;
            City = city;
            Postalcode = postalcode;
        }

        public override string ToString() {
            return $"{Postalcode},{City} - {Country}";
        }



    }
}
