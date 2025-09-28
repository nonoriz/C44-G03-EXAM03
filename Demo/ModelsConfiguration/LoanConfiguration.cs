using Demo.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Demo.ModelsConfiguration
{
    internal class LoanConfiguration : IEntityTypeConfiguration<Loan>
    {
        public void Configure(EntityTypeBuilder<Loan> builder)
        {
            #region properties configuration
            builder.Property(l => l.LoanDate).HasDefaultValueSql("GETDATE()");
            builder.Property(l => l.Status).HasConversion<string>();
            #endregion

            #region relationships configuration
            builder.HasOne(l => l.LoanFine)
                .WithOne(f => f.Loan)
                .HasForeignKey<Fine>(f => f.LoanId)
                .OnDelete(DeleteBehavior.Cascade);
            #endregion
        }
    }
}
