using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Sales_Office.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sales_Office.Data
{
    internal class PropertyOwnerConfiguration : IEntityTypeConfiguration<PropertyOwner>
    {
        public void Configure(EntityTypeBuilder<PropertyOwner> builder)
        {
            builder.HasKey(pw => new { pw.Property_id, pw.Owner_id });
            builder.HasOne(pw => pw.Property).WithMany(p => p.propertyOwner).HasForeignKey(pw=>pw.Property_id);
            builder.HasOne(pw => pw.Owner).WithMany(o => o.propertyOwner).HasForeignKey(pw => pw.Owner_id);
        }
    }
}
