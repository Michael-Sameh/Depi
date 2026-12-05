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
    internal class PropertyConfiguration : IEntityTypeConfiguration<property>
    {
        public void Configure(EntityTypeBuilder<property> builder)
        {
            builder.HasOne(p => p.SalesOffice).WithMany(s => s.properties).HasForeignKey(p => p.SalesOfficeNum);
        }
    }
}
