using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using Microsoft.EntityFrameworkCore;
using invomanApp.Data;
using Microsoft.AspNetCore.Mvc.Rendering;
using invomanApp.Models;

namespace invomanApp.Controllers
{
    [Authorize(Roles = "Admin,Manager,Staff")]
    public class StockController : Controller
    {
        private readonly InventoryDbContext _context;

        public StockController(InventoryDbContext context)
        {
            _context = context;
        }

        // GET: Stock
        public async Task<IActionResult> Index()
        {
            var transactions = await _context.StockTransactions
                .Include(st => st.Product)
                .OrderByDescending(st => st.TransactionDate)
                .ToListAsync();
            return View(transactions);
        }

        // GET: Stock/Create
        public async Task<IActionResult> Create()
        {
            ViewBag.ProductSelectList = new SelectList(
                await _context.Products.ToListAsync(), "ProductId", "Name");
            ViewBag.TransactionTypes = new SelectList(new[] { "In", "Out" });
            return View();
        }

        // POST: Stock/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("ProductId,TransactionType,Quantity,Notes")] StockTransaction transaction)
        {
            if (ModelState.IsValid)
            {
                var product = await _context.Products.FindAsync(transaction.ProductId);
                if (product == null)
                {
                    ModelState.AddModelError("", "Product not found");
                    ViewBag.ProductSelectList = new SelectList(
                        await _context.Products.ToListAsync(), "ProductId", "Name");
                    ViewBag.TransactionTypes = new SelectList(new[] { "In", "Out" });
                    return View(transaction);
                }

                // Update product quantity
                if (transaction.TransactionType.ToLower() == "in")
                {
                    product.Quantity += transaction.Quantity;
                }
                else if (transaction.TransactionType.ToLower() == "out")
                {
                    if (product.Quantity < transaction.Quantity)
                    {
                        ModelState.AddModelError("", "Insufficient stock");
                        ViewBag.ProductSelectList = new SelectList(
                            await _context.Products.ToListAsync(), "ProductId", "Name");
                        ViewBag.TransactionTypes = new SelectList(new[] { "In", "Out" });
                        return View(transaction);
                    }
                    product.Quantity -= transaction.Quantity;
                }

                _context.Add(transaction);
                _context.Update(product);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            ViewBag.ProductSelectList = new SelectList(
                await _context.Products.ToListAsync(), "ProductId", "Name", transaction.ProductId);
            ViewBag.TransactionTypes = new SelectList(new[] { "In", "Out" });
            return View(transaction);
        }

        // GET: Stock/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var transaction = await _context.StockTransactions
                .Include(st => st.Product)
                .FirstOrDefaultAsync(m => m.TransactionId == id);
            if (transaction == null)
            {
                return NotFound();
            }

            return View(transaction);
        }
    }
}
