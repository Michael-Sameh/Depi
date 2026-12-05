using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EF_musicana_withRelations.Model
{
    internal class album
    {
        public int Id { get; set; }
        public DateOnly Date { get; set; }
        public string Title { get; set; }
        public int MusicianId { get; set; }
        public musician Musician { get; set; }
        public List<song> Songs { get; set; }

    }
}
