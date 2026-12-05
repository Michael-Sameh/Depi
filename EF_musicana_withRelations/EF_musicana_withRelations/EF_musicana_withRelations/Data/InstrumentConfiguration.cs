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
    internal class InstrumentConfiguration : IEntityTypeConfiguration<instrument>
    {
        public void Configure(EntityTypeBuilder<instrument> builder)
        {
            builder.HasKey(i => i.Name);
            builder.Property(k=>k.Key).IsRequired().HasMaxLength(200);
        }
    }
}
