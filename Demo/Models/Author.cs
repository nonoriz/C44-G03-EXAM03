using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Demo.Models
{
    internal class Author
    {
        #region properties
        public int Id { get; set; }

        public string FirstName { get; set; } = null!;
        public string LastName { get; set; } = null!;

        public DateTime DateOfBirth { get; set; }

        #endregion

        #region Navigation properties
        public ICollection<Book> AuthorBooks { get; set; } = new HashSet<Book>();
        #endregion
    }
}

