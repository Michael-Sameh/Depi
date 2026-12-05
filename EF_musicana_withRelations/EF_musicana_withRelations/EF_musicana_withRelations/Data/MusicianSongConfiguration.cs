using EF_musicana_withRelations.Model;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EF_musicana_withRelations.Data
{
    internal class MusicianSongConfiguration : IEntityTypeConfiguration<MusicianSong>
    {
        public void Configure(EntityTypeBuilder<MusicianSong> builder)
        {
           
            builder.HasKey(ms => new { ms.MusicianId, ms.SongTitle });

            builder.HasOne(ms => ms.Musician)
                   .WithMany()
                   .HasForeignKey(ms => ms.MusicianId)
                   .OnDelete(DeleteBehavior.NoAction);

           
            builder.HasOne(ms => ms.Song)
                   .WithMany()
                   .HasForeignKey(ms => ms.SongTitle)
                   .OnDelete(DeleteBehavior.NoAction);
        }
    }
}
