using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Demo.Models
{
    internal class Book
    {
        #region properties
        public int Id { get; set; }
        public string Title { get; set; } = null!;

        public decimal Price { get; set; }

        public DateTime PublicationYear { get; set; }

        public int AvailableCopies { get; set; }

        public int TotalCopies { get; set; }
        #endregion

        #region Navigation property
        public int AuthorId { get; set; }
        public Author Author { get; set; }=null!;

        public ICollection<MemberLoans> BookLoans { get; set; }=new HashSet<MemberLoans>();   

        public int CategoryId { get; set; }
        public Category Category { get; set; }=null!;
        #endregion
    }
}
