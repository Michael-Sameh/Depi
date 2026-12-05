using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sales_Office.Models
{
    internal class owner
    {
        public int id { get; set; }
        public string name { get; set; }
        public List<PropertyOwner> propertyOwner { get; set; }
    }
}
