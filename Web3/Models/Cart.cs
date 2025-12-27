using System.Collections.Generic;
using System.Linq;

namespace Web3.Models
{
    public class CartItem
    {
        public int ProductId { get; set; }
        public string? Name { get; set; }
        public string? ImageUrl { get; set; }
        public double? Price { get; set; }
        public int Quantity { get; set; } = 1;

        public double Total => (Price ?? 0) * Quantity;
    }

    public class Cart
    {
        public List<CartItem> Items { get; set; } = new List<CartItem>();

        public int TotalItems => Items.Sum(i => i.Quantity);
        public double Subtotal => Items.Sum(i => i.Total);
        public double Shipping { get; set; } = 0;
        public double Total => Subtotal + Shipping;
    }
}


