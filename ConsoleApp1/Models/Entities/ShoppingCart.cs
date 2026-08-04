using System.Linq;

namespace ConsoleApp1.Models.Entities
{
    public class ShoppingCart
    {
        public List<CartItem> Items { get; set; } = new();

        public decimal GrandTotal => Items.Sum(x => x.LineTotal);
    }
}