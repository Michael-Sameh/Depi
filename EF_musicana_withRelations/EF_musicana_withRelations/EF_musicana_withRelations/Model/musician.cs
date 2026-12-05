using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EF_musicana_withRelations.Model
{
    internal class musician
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string? Street { get; set; }
        public string? City { get; set; }

        public string Phone { get; set; }
        public List<album>? Albums{ get; set; }

        public List<song>? Songs { get; set; }

        public List<instrument>? Instruments { get; set; }


    }
}
