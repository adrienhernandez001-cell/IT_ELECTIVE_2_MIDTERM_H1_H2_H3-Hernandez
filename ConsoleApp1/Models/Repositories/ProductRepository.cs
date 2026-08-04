using ConsoleApp1.Models.Entities;

namespace ConsoleApp1.Models.Repositories
{
    public static class ProductRepository
    {
        public static List<Product> Products { get; } = new List<Product>
        {
            new Product
            {
                Id = 1,
                Name = "Mechanical Keyboard",
                Price = 2999.00m,
                StockQuantity = 10
            },
            new Product
            {
                Id = 2,
                Name = "Gaming Mouse",
                Price = 1499.00m,
                StockQuantity = 15
            },
            new Product
            {
                Id = 3,
                Name = "27-inch Monitor",
                Price = 8999.00m,
                StockQuantity = 5
            },
            new Product
            {
                Id = 4,
                Name = "1TB SSD",
                Price = 4499.00m,
                StockQuantity = 8
            },
            new Product
            {
                Id = 5,
                Name = "16GB DDR4 RAM",
                Price = 2499.00m,
                StockQuantity = 12
            },
            new Product
            {
                Id = 6,
                Name = "Gaming Headset",
                Price = 1999.00m,
                StockQuantity = 20
            },
            new Product
            {
                Id = 7,
                Name = "1080p Webcam",
                Price = 1799.00m,
                StockQuantity = 7
            },
            new Product
            {
                Id = 8,
                Name = "64GB USB Flash Drive",
                Price = 499.00m,
                StockQuantity = 30
            }
        };
    }
}