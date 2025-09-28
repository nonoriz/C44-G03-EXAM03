using Demo.Models.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Demo.Models
{
    internal class Loan
    {
        #region properties
        public int Id { get; set; }

        public DateTime LoanDate { get; set; }

        public LoanStatus Status { get; set; }
        #endregion

        #region Navigation properties

        public Fine? LoanFine { get; set; }
        public ICollection<MemberLoans> LoanMembers { get; set; } = new HashSet<MemberLoans>();
        #endregion
    }
}
