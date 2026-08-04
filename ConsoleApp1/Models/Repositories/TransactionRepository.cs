using ConsoleApp1.Models.Entities;

namespace ConsoleApp1.Models.Repositories
{
    public static class TransactionRepository
    {
        public static List<Transaction> Transactions { get; } = new List<Transaction>();
    }
}