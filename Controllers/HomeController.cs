using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using invomanApp.Data;
using invomanApp.Models;

namespace invomanApp.Controllers
{
    public class HomeController : Controller
    {
        private readonly InventoryDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;

        public HomeController(InventoryDbContext context, UserManager<ApplicationUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        public async Task<IActionResult> Index()
        {
            if (User.Identity?.IsAuthenticated == true)
            {
                var user = await _userManager.GetUserAsync(User);
                if (user == null)
                    return RedirectToAction("Login", "Account");

                var roles = await _userManager.GetRolesAsync(user);

                // Get dashboard statistics
                var stats = new DashboardViewModel
                {
                    TotalProducts = await _context.Products.CountAsync(),
                    TotalSuppliers = await _context.Suppliers.CountAsync(),
                    TotalTransactions = await _context.StockTransactions.CountAsync(),
                    CurrentUser = user,
                    UserRoles = roles.ToList()
                };

                return View("Dashboard", stats);
            }

            return View();
        }
    }

    public class DashboardViewModel
    {
        public int TotalProducts { get; set; }
        public int TotalSuppliers { get; set; }
        public int TotalTransactions { get; set; }
        public ApplicationUser? CurrentUser { get; set; }
        public List<string> UserRoles { get; set; } = new();
    }
}
