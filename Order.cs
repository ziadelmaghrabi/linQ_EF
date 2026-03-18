using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace E_commerce_System.Models
{
    public class Order
    {
        public int Id { get; set; }
        public DateTime OrderDate { get; set; }

        // Many-to-One: Order → Customer
        public int CustomerId { get; set; }
        public Customer Customer { get; set; }

        // Many-to-Many: Order ↔ Product
        public ICollection<OrderDetail> OrderDetails { get; set; }
    }
}
