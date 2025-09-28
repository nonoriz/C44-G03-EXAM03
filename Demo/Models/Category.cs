using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Demo.Models
{
    internal class Category
    {
        #region Properties
        public int Id { get; set; }
        public string Title { get; set; } = null!;

        public string Description { get; set; } = null!;
        #endregion

        #region Navigation properties
        public ICollection<Book> CategoryBooks { get; set; } = new HashSet<Book>();
        #endregion
    }
}
