using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AST_TASK
{
    internal class Package
    {
       
        public string Code { get; private set; }

        public string Category { get; private set; }
        private double _Weight;
        public double Weight { get => _Weight;
            private set {
                if (value > 0)
                    _Weight = value;
            }
        }

        public int _Baserate;
        public int Baserate
        {
            get => _Baserate;
            set
            {
                if (value > 0)
                    _Baserate = value;
            }
        }

        public Address Destination { get; private set; }


        public Package (string code, string category, double weight,int baserate,Address Add)
        {
            Code = code;
            Category = category;
            Weight = weight;
            Destination = Add;
            Baserate = baserate;
        }
        public Package(string code):this(code,"General",2.0,100,new(21500,"Alexandria","Egypt"))
        {

        }
        public decimal CalculateCost() {
            decimal Total = (decimal)(_Baserate + (_Weight * 10));
            return Total;
        }

        public override string ToString()
        {
            return @$"item code :{Code},
Category :{Category},
Weight :{_Weight}KG,
Baserate :{_Baserate}EGP,
destination address :{Destination},
Total Cost :{CalculateCost()}EGP";
        }
    }
}
