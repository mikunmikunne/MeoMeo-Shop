using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;

namespace Web3.Models
{
    public class Product
    {
        public int Id { get; set; }
        public string? Name { get; set; }
        public string? Description { get; set; }
        public double? Price { get; set; }
        public string? ImageUrl { get; set; }
        public int? CategoryId { get; set; }
        public Category? Category { get; set; }
        public ICollection<OrderProduct>? OrderProducts { get; set; }

        // Do not map this in EF Core unless you add a corresponding DB column or a value conversion.
        [NotMapped]
        public List<string> Images { get; set; } = new List<string>();
    }
}
