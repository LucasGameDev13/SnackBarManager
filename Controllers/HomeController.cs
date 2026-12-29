
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SnackBarManager.Data;
using SnackBarManager.Models;


namespace SnackBarManager.Controllers
{
    public class HomeController : Controller
    {
        private readonly AppDataBase _context;

        public HomeController(AppDataBase context)
        {
            _context = context;
        }

        public IActionResult Index(string id)
        {
            Filters filters = new Filters(id);

            ViewBag.Filters = filters;

            ViewBag.Categories = _context.Category.ToList();

            ViewBag.Transactions = _context.Transaction.ToList();

            ViewBag.OperationsDates = Filters.DtaOperationValue;

            IQueryable<Finance> checkConsult = _context.Finance.Include(x => x.Transaction).Include(x => x.Category);

            if (filters.HasCategory)
            {
                checkConsult = checkConsult.Where(x => x.CategoryId == filters.CategoryId);
            }

            if(filters.HasTransaction)
            {
                checkConsult = checkConsult.Where(x => x.TransactionId == filters.TransactionId);
            }

            if(filters.HasOperationDate)
            {
                var today = DateTime.Today;

                if(filters.IsPast)
                {
                    checkConsult = checkConsult.Where(x => x.OperationDate < today);
                }
                else if(filters.IsFuture)
                {
                    checkConsult = checkConsult.Where(x => x.OperationDate > today);
                }
                else if(filters.IsPresent)
                {
                    checkConsult = checkConsult.Where(x => x.OperationDate == today);
                }
            }

            var finances = checkConsult.OrderBy(d => d.OperationDate).ToList();

            return View(finances);
        }

        public IActionResult CreateTransaction()
        {
            ViewBag.Categories = _context.Category.ToList();

            ViewBag.Transactions = _context.Transaction.ToList();

            return View();
        }

        public IActionResult RemoveTransaction(int id)
        {
            var transaction = _context.Finance.Find(id);

            if(transaction != null)
            {
                _context.Finance.Remove(transaction);
                _context.SaveChanges();
            }

            return RedirectToAction("Index");
        }

        public IActionResult CreateCategory()
        {
            var category = new Category { CategoryId = "category" };

            return View(category);
        }

        public IActionResult FinalTotalValue()
        {
            var results = from g in _context.Finance
                          .Include(x => x.Category)
                          .Include(x => x.Transaction)
                          .ToList()
                          group g by new { g.CategoryId, g.TransactionId } into total
                          select new
                          {
                              CategoryName = total.First().Category.Name,
                              TransactionName = total.First().Transaction.TransactionType,
                              OperationDate = total.First().OperationDate,
                              Total = total.Sum(c => c.Value)
                          };

            var earnings = _context.Finance.Include(x => x.Category)
                                            .Include(x => x.Transaction)
                                            .Where(x => x.TransactionId == "incomes")
                                            .Sum(x => x.Value);

            var expenses = _context.Finance.Include(x => x.Category)
                                            .Include(x => x.Transaction)
                                            .Where(x => x.TransactionId == "expenses")
                                            .Sum(x => x.Value);

            var differences = earnings - expenses;

            List<FinanceRegisters> financeRegisters = new List<FinanceRegisters>();

            foreach (var result in results)
            {
                var register = new FinanceRegisters()
                {
                    CategoryName = result.CategoryName,
                    TransationName = result.TransactionName,
                    OperationDate = result.OperationDate.ToString("dd/MM/yyyy"),
                    CategoryAmount = result.Total.ToString("F"),
                    Earnings = earnings.ToString("F"),
                    Expenses = expenses.ToString("F"),
                    Diference = differences.ToString("F")
                };

                financeRegisters.Add(register);
            }

            return View(financeRegisters);
        }

        [HttpPost]
        public IActionResult Filter(string[] filter)
        {
            string id = string.Join("-", filter);
            return RedirectToAction("Index", new { ID = id });
        }

        [HttpPost]
        public IActionResult CreateTransaction(Finance finance)
        {
            if(ModelState.IsValid)
            {
                _context.Finance.Add(finance);
                _context.SaveChanges();
                return RedirectToAction("Index");
            }
            else
            {
                ViewBag.Categories = _context.Category.ToList();

                ViewBag.Transactions = _context.Transaction.ToList();
                return View(finance);
            }
        }

        [HttpPost]
        public IActionResult CreateCategory(Category category)
        {
            if(ModelState.IsValid)
            {
                var categoryDB = new Category
                {
                    CategoryId = category.Name.ToLower(),
                    Name = category.Name,
                };

                _context.Category.Add(categoryDB);

                _context.SaveChanges();

                return RedirectToAction("Index");
            }
            else
            {
                return View(category);
            }
        }
    }
}
