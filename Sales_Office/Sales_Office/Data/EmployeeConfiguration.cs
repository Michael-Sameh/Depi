using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ChangeTracking;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Sales_Office.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sales_Office.Data
{
    internal class EmployeeConfiguration : IEntityTypeConfiguration<employee>
    {
        public void Configure(EntityTypeBuilder<employee> builder)
        {
            builder.HasOne(e => e.SalesOfficeWorkingIn).WithMany(s => s.employees).HasForeignKey(e => e.SalesOfficeNum).OnDelete(DeleteBehavior.NoAction);

        }
    }
}
