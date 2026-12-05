using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sales_Office.Models
{
    internal class property
    {
        public int id { get; set; }
        public string address { get; set; }
        public string city { get; set; }
        public string state { get; set; }
        public string zip { get; set; }
        public int SalesOfficeNum { get; set; }
        public SalesOffice SalesOffice { get; set; }
        public List<PropertyOwner>? propertyOwner { get; set; }
    }
}
