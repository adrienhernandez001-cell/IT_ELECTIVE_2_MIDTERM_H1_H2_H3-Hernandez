using ConsoleApp1.Models.Entities;

namespace ConsoleApp1.Models.Repositories
{
    public static class ShoppingCartRepository
    {
        public static ShoppingCart Cart { get; } = new ShoppingCart();
    }
}