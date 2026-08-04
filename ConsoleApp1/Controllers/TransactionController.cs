using ConsoleApp1.Models.Repositories;
using Microsoft.AspNetCore.Mvc;

namespace ConsoleApp1.Controllers
{
    public class TransactionController : Controller
    {
        public IActionResult Index()
        {
            return View(TransactionRepository.Transactions);
        }

        public IActionResult Details(int id)
        {
            var transaction = TransactionRepository.Transactions
                .FirstOrDefault(t => t.TransactionId == id);

            if (transaction == null)
                return RedirectToAction("Index");

            return View(transaction);
        }
    }
}