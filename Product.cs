using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace E_commerce_System.Models
{
    public class Product
    {
        public int Id { get; set; }

        [Required]
        [MaxLength(150)]
        public string Name { get; set; }

        public decimal Price { get; set; }

        // Many-to-One: Product → Category
        public int CategoryId { get; set; }
        public Category Category { get; set; }

        // Many-to-Many: Product ↔ Order
        public ICollection<OrderDetail> OrderDetails { get; set; }

    }
}
