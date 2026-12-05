using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EF_musicana_withRelations.Model
{
    internal class song
    {
        public string Title { get; set; }
        public string Author { get; set; }

        public List<musician> Musicians { get; set; }
        public int AlbumId { get; set; }
        public album Album { get; set; }
    }
}
