using FinanceTrackerSimple.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FinanceTrackerSimple.Forms
{
    public class FinanceManager
    {
        private List<Category> _categories = new List<Category>();
        private List<Transaction> _transactions = new List<Transaction>();

        private int _nextTransactionId = 1;

        public FinanceManager()
        {
            InitializeTestData();
        }

        private void InitializeTestData()
        {
            _categories.Add(new Category { Id = 1, Name = "Зарплата", Type = "Доход" });
            _categories.Add(new Category { Id = 2, Name = "Фриланс", Type = "Доход" });
            _categories.Add(new Category { Id = 3, Name = "Продукты", Type = "Расход" });
            _categories.Add(new Category { Id = 4, Name = "Транспорт", Type = "Расход" });
            _categories.Add(new Category { Id = 5, Name = "Развлечения", Type = "Расход" });
            _categories.Add(new Category { Id = 6, Name = "Кафе", Type = "Расход" });

            _transactions.Add(new Transaction
            {
                Id = _nextTransactionId++,
                Amount = 50000,
                Date = DateTime.Now.AddDays(-5),
                Comment = "Зарплата за месяц",
                Category = _categories[0]
            });

            _transactions.Add(new Transaction
            {
                Id = _nextTransactionId++,
                Amount = 3500,
                Date = DateTime.Now.AddDays(-3),
                Comment = "Продукты в Пятерочке",
                Category = _categories[2]
            });

            _transactions.Add(new Transaction
            {
                Id = _nextTransactionId++,
                Amount = 1000,
                Date = DateTime.Now.AddDays(-1),
                Comment = "Кофе с коллегами",
                Category = _categories[4]
            });

            _transactions.Add(new Transaction
            {
                Id = _nextTransactionId++,
                Amount = 15000,
                Date = DateTime.Now.AddDays(-2),
                Comment = "Разработка сайта",
                Category = _categories[1]
            });

            _transactions.Add(new Transaction
            {
                Id = _nextTransactionId++,
                Amount = 1500,
                Date = DateTime.Now.AddDays(-4),
                Comment = "Заправка автомобиля",
                Category = _categories[3]
            });
        }

        public List<Category> GetAllCategories()
        {
            return _categories.ToList();
        }

        public List<Category> GetCategoriesByType(string type)
        {
            return _categories.Where(c => c.Type == type).ToList();
        }

        public List<Transaction> GetAllTransactions()
        {
            return _transactions.OrderByDescending(t => t.Date).ToList();
        }

        public void AddTransaction(Transaction transaction)
        {
            transaction.Id = _nextTransactionId++;

            _transactions.Add(transaction);
        }

        public void DeleteTransaction(int id)
        {
            var transaction = _transactions.FirstOrDefault(t => t.Id == id);

            if (transaction != null)
            {
                _transactions.Remove(transaction);
            }
        }

        public decimal GetCurrentBalance()
        {
            decimal balance = 0;

            foreach (var transaction in _transactions)
            {
                if (transaction.Category.Type == "Доход")
                    balance += transaction.Amount;
                else
                    balance -= transaction.Amount;
            }

            return balance;
        }

        public decimal GetIncomeTotal()
        {
            return _transactions
                .Where(t => t.Category.Type == "Доход")
                .Sum(t => t.Amount);
        }

        public decimal GetExpenseTotal()
        {
            return _transactions
                .Where(t => t.Category.Type == "Расход")
                .Sum(t => t.Amount);
        }

        public Dictionary<string, decimal> GetExpensesByCategory()
        {
            var result = new Dictionary<string, decimal>();

            var expenses = _transactions.Where(t => t.Category.Type == "Расход");

            foreach (var transaction in expenses)
            {
                string catName = transaction.Category.Name;
                if (result.ContainsKey(catName))
                    result[catName] += transaction.Amount;
                else
                    result[catName] = transaction.Amount;
            }

            return result;
        }
    }
}