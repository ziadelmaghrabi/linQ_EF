using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace day03_EF.Models
{
    public class Book
    {
        // Q1: "Id" became a Primary Key by convention because EF Core automatically treats
        // properties named "Id" or "<ClassName>Id" as the primary key without explicit configuration.
        public int Id{ get; set; }
        public string Title { get; set; }

        // Q2: "Price" is NOT NULL because decimal is a Value Type (non-nullable by default)
        public decimal Price { get; set; }
        public DateTime? PublishedDate { get; set; }
        // Q2: "Country" is nullable because string is reference type and nullable by default
    }
}
