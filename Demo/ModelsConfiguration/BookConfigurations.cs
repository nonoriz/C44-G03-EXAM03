using Demo.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Demo.ModelsConfiguration
{
    internal class BookConfigurations : IEntityTypeConfiguration<Book>
    {
        public void Configure(Microsoft.EntityFrameworkCore.Metadata.Builders.EntityTypeBuilder<Book> builder)
        {

            #region properties configuration
            builder.Property(b => b.Title).HasColumnType("varchar")
                   .HasMaxLength(50);
            builder.Property(b => b.Price).HasPrecision(6, 2);

            builder.ToTable(tb =>
            {
                tb.HasCheckConstraint("publicationYear_check", "YEAR(PublicationYear) Between 1950 And YEAR(GETDATE())");
                tb.HasCheckConstraint("availableCopies_check", "AvailableCopies <= TotalCopies");
            });
            #endregion

            #region relationships
            builder.HasOne(b => b.Category)
                .WithMany(b => b.CategoryBooks)
                .HasForeignKey(b => b.CategoryId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.HasOne(b => b.Author)
                .WithMany(b => b.AuthorBooks)
                .HasForeignKey(b => b.AuthorId)
                .OnDelete(DeleteBehavior.Restrict);
            #endregion

        }
    }
}
