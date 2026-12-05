using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EF_musicana_withRelations.Model
{
    internal class MusicianSong
    {
        public int MusicianId { get; set; }
        public musician Musician { get; set; }

        public string SongTitle { get; set; }
        public song Song { get; set; }
    }
}
