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
    internal class MusicianConfiguration : IEntityTypeConfiguration<musician>
    {
        public void Configure(EntityTypeBuilder<musician> builder)
        {
            builder.HasKey(m => m.Id);
            builder.Property(m => m.Name).IsRequired();
            builder.Property(m => m.Phone).IsRequired();
            builder.HasMany<song>(m => m.Songs).WithMany(s => s.Musicians).UsingEntity<MusicianSong>();
            builder.HasMany<instrument>(m=>m.Instruments).WithMany(instruments => instruments.Musicians);
        }
    }
}
