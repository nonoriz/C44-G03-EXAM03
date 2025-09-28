using Demo.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Demo.ModelsConfiguration
{
    internal class MemberConfiguration : IEntityTypeConfiguration<Member>
    {
        public void Configure(Microsoft.EntityFrameworkCore.Metadata.Builders.EntityTypeBuilder<Member> builder)
        {
            builder.Property(m => m.Name).HasColumnType("varchar")
                 .HasMaxLength(50);
 
            builder.Property(m => m.Email).HasColumnType("varchar")
                .HasMaxLength(100);
            builder.Property(m => m.PhoneNumber).HasColumnType("varchar")
                .HasMaxLength(11);
            builder.Property(m => m.Address).HasColumnType("varchar")
                .HasMaxLength(100);
            builder.Property(m => m.MembershipDate).HasDefaultValueSql("GETDATE()");
            builder.Property(m => m.Status).HasConversion<string>();

            builder.ToTable(tb =>
            {
                tb.HasCheckConstraint("validEmailCheck", "Email Like '%_@_%._%'");
                tb.HasCheckConstraint("validPhoneNumberCheck", "PhoneNumber NOT LIKE '%[^0-9]%'");
            });
        }
   

    }
}
