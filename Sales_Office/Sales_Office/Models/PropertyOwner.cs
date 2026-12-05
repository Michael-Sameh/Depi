using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sales_Office.Models
{
    internal class PropertyOwner
    {
        public int Percent_Owned { get; set; }
        public int Property_id { get; set; }
        public property Property {  get; set; }
        public int Owner_id { get; set; }
        public owner Owner { get; set; }

    }
}
