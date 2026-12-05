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
    internal class sales_office_configuration : IEntityTypeConfiguration<SalesOffice>
    {
        public void Configure(EntityTypeBuilder<SalesOffice> builder)
        {
            builder.HasKey(s=>s.num);
            builder.HasOne(s => s.Manager).WithOne(e => e.SalesOffice_Managed).HasForeignKey<SalesOffice>(s=>s.Manager_id).OnDelete(DeleteBehavior.NoAction);
        }
    }
}
