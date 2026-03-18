using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LibrarySystem.Models
{
    public class Author
    {
        public int Id { get; set; }          // Primary Key
        public string Name { get; set; }
        public DateTime BirthDate { get; set; }

        // Navigation Property
        public ICollection<Book> Books { get; set; }
    }
}
