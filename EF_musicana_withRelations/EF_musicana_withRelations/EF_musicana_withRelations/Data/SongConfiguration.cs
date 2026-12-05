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
    internal class SongConfiguration : IEntityTypeConfiguration<song>
    {
        public void Configure(EntityTypeBuilder<song> builder)
        {
            builder.HasKey(s=> s.Title);
            builder.Property(s=>s.Author).IsRequired();
            builder.HasOne<album>(s => s.Album).WithMany(a => a.Songs).HasForeignKey(s => s.AlbumId);
        }
    }
}
