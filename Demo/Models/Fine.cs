using Demo.Models.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Demo.Models
{
    internal class Fine
    {
        #region properties
        public int Id { get; set; }
        public decimal Amount { get; set; }
        public DateTime IssuedDate { get; set; }
        public DateTime PaidDate { get; set; }

        public FineStatus Status { get; set; }
        #endregion

        #region Navigation Properties
        public int LoanId { get; set; }
        public Loan Loan { get; set; } = null!;
        #endregion
    }
}
