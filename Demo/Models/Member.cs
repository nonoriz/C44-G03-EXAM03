using Demo.Models.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Demo.Models
{
    internal class Member
    {
        #region properties
        public int Id { get; set; }

        public string Name { get; set; } = null!;
        public string Email { get; set; } = null!;
        public string PhoneNumber { get; set; } = null!;

        public string ?Address { get; set; }

        public DateTime MembershipDate { get; set; }

        public MemberStatus Status { get; set; }
        #endregion

        #region Navigation properties
        public ICollection<MemberLoans> MemberLoans { get; set; } = new HashSet<MemberLoans>();
        #endregion
    }
}

