using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sales_Office.Models
{
    internal class employee
    {
        public int id { get; set; }
        public string name { get; set; }
        public SalesOffice? SalesOffice_Managed { get; set; }
        public int SalesOfficeNum { get; set; }
        public SalesOffice SalesOfficeWorkingIn { get; set; }
    }
}
