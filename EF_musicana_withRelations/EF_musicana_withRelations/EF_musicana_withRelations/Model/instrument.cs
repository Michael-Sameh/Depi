using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EF_musicana_withRelations.Model
{
    internal class instrument
    {
        public string Name { get; set; }
        public string Key { get; set; }
        public List<musician>? Musicians { get; set; }
    }
}
