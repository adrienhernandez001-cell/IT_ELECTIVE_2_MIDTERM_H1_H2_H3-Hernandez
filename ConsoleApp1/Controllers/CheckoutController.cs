using ConsoleApp1.Models.DTOs;
using ConsoleApp1.Models.Entities;
using ConsoleApp1.Models.Repositories;
using Microsoft.AspNetCore.Mvc;

namespace ConsoleApp1.Controllers
{
    public class CheckoutController : Controller
    {
        public IActionResult Index()
        {
            if (!ShoppingCartRepository.Cart.Items.Any())
            {
                TempData["Error"] = "Shopping cart is empty.";
                return RedirectToAction("Index", "Cart");
            }

            return View(new CheckoutFormDTO());
        }

        [HttpPost]
        public IActionResult Index(CheckoutFormDTO dto)
        {
            if (!ModelState.IsValid)
                return View(dto);

            if (!ShoppingCartRepository.Cart.Items.Any())
            {
                ModelState.AddModelError("", "Shopping cart is empty.");
                return View(dto);
            }

            var transaction = new Transaction
            {
                TransactionId = TransactionRepository.Transactions.Count + 1,
                Date = DateTime.Now,
                CustomerName = dto.CustomerName,
                TotalAmount = ShoppingCartRepository.Cart.GrandTotal,
                PurchasedItems = ShoppingCartRepository.Cart.Items
                    .Select(i => new CartItem
                    {
                        ProductId = i.ProductId,
                        ProductName = i.ProductName,
                        Quantity = i.Quantity,
                        UnitPrice = i.UnitPrice
                    }).ToList()
            };

            TransactionRepository.Transactions.Add(transaction);

            foreach (var item in ShoppingCartRepository.Cart.Items)
            {
                var product = ProductRepository.Products
                    .First(p => p.Id == item.ProductId);

                product.StockQuantity -= item.Quantity;
            }

            ShoppingCartRepository.Cart.Items.Clear();

            return RedirectToAction("Success", new { id = transaction.TransactionId });
        }

        public IActionResult Success(int id)
        {
            var transaction = TransactionRepository.Transactions
                .FirstOrDefault(t => t.TransactionId == id);

            if (transaction == null)
                return RedirectToAction("Index", "Product");

            return View(transaction);
        }
    }
}