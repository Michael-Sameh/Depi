using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sales_Office.Models
{
    internal class SalesOffice
    {
        public int num { get; set; }
        public string location { get; set; }
        public int Manager_id { get; set; }
        public employee Manager { get; set; }
        public List<employee>? employees { get; set; }
        public List<property>? properties { get; set; }

    }
}
