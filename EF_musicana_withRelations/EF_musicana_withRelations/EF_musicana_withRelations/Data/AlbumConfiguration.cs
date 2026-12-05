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
    internal class AlbumConfiguration : IEntityTypeConfiguration<album>
    {
        public void Configure(EntityTypeBuilder<album> builder)
        {
            builder.HasKey(a => a.Id);
            builder.Property(a => a.Title).IsRequired();
            builder.Property(a => a.Date).HasDefaultValueSql("GetDate()");
            builder.HasOne<musician>(a => a.Musician).WithMany(m => m.Albums).HasForeignKey(a=>a.MusicianId);
        }
    }
}
