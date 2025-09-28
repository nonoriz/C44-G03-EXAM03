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
    internal class MemberLoansCofiguration : IEntityTypeConfiguration<MemberLoans>
    {
        public void Configure(EntityTypeBuilder<MemberLoans> builder)
        {
            builder.HasKey(ml => new { ml.MemberId, ml.LoanId , ml.BookId });
        }

    }
}
