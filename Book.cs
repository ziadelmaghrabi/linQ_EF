using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LibrarySystem.Models
{
    public class Book
    {
        public int Id { get; set; }          // Primary Key
        public string Title { get; set; }
        public string ISBN { get; set; }
        public int AuthorId { get; set; }    // FK to Author

        // Navigation Properties
        public Author Author { get; set; }
        public ICollection<Loan> Loans { get; set; }
    }
}
