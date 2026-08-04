using ConsoleApp1.Models.DTOs;
using ConsoleApp1.Models.Entities;
using ConsoleApp1.Models.Repositories;
using Microsoft.AspNetCore.Mvc;

namespace ConsoleApp1.Controllers
{
    public class CartController : Controller
    {
        public IActionResult Index()
        {
            return View(ShoppingCartRepository.Cart);
        }

        [HttpPost]
        public IActionResult Add(AddToCartDTO dto)
        {
            if (!ModelState.IsValid)
            {
                return RedirectToAction("Index", "Product");
            }

            var product = ProductRepository.Products
                .FirstOrDefault(p => p.Id == dto.ProductId);

            if (product == null)
            {
                return RedirectToAction("Index", "Product");
            }

            if (dto.Quantity > product.StockQuantity)
            {
                TempData["Error"] = "Requested quantity exceeds available stock.";
                return RedirectToAction("Index", "Product");
            }

            var existingItem = ShoppingCartRepository.Cart.Items
                .FirstOrDefault(i => i.ProductId == dto.ProductId);

            if (existingItem != null)
            {
                if (existingItem.Quantity + dto.Quantity > product.StockQuantity)
                {
                    TempData["Error"] = "Not enough stock available.";
                    return RedirectToAction("Index", "Product");
                }

                existingItem.Quantity += dto.Quantity;
            }
            else
            {
                ShoppingCartRepository.Cart.Items.Add(new CartItem
                {
                    ProductId = product.Id,
                    ProductName = product.Name,
                    Quantity = dto.Quantity,
                    UnitPrice = product.Price
                });
            }

            return RedirectToAction("Index");
        }

        [HttpPost]
        public IActionResult Remove(int productId)
        {
            var item = ShoppingCartRepository.Cart.Items
                .FirstOrDefault(i => i.ProductId == productId);

            if (item != null)
            {
                ShoppingCartRepository.Cart.Items.Remove(item);
            }

            return RedirectToAction("Index");
        }

        [HttpPost]
        public IActionResult Update(UpdateCartDTO dto)
        {
            if (!ModelState.IsValid)
                return RedirectToAction("Index");

            var item = ShoppingCartRepository.Cart.Items
                .FirstOrDefault(i => i.ProductId == dto.ProductId);

            if (item == null)
                return RedirectToAction("Index");

            var product = ProductRepository.Products
                .First(p => p.Id == dto.ProductId);

            if (dto.Quantity > product.StockQuantity)
            {
                TempData["Error"] = "Quantity exceeds available stock.";
                return RedirectToAction("Index");
            }

            item.Quantity = dto.Quantity;

            return RedirectToAction("Index");
        }
    }
}