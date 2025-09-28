using Demo.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Demo.ModelsConfiguration
{
    internal class FineConfiguration : IEntityTypeConfiguration<Fine>
    {
        public void Configure(Microsoft.EntityFrameworkCore.Metadata.Builders.EntityTypeBuilder<Fine> builder)
        {
            builder.Property(f => f.Amount).HasPrecision(6,2);
            builder.Property(f => f.Status).HasConversion<string>();
            builder.Property(f => f.IssuedDate).HasDefaultValueSql("GETDATE()");
        }
    }
    
}
