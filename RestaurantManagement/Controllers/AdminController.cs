using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using RestaurantManagement.Context;
using RestaurantManagement.ViewModels;

namespace RestaurantManagement.Controllers
{

    [Authorize(Roles = "Admin")]
    public class AdminController : Controller
    {
        private readonly RestaurantContext context;
        public AdminController(RestaurantContext _context)
        {
            context =_context;
            
        }
        public IActionResult Index()
        {
            var totalCatogries = context.catogries.Count();
            var totalItems = context.Items.Count();
            var totalOrders = context.Order.Count();


            ViewBag.TotalCatogries = totalCatogries;
            ViewBag.TotalItems = totalItems;
            ViewBag.TotalOrders = totalOrders;


            return View();


        }
        public IActionResult DailyStats()
        {
            var today = DateTime.Today;

            var stats = context.DailyItemStats
                .Include(s => s.MenuItem) 
                .Where(s => s.Date.Date == today)
                .OrderByDescending(s => s.OrderCount)
                .Select(s => new DailyItemStatsVM
                {
                    ItemName = s.MenuItem.Name,
                    DailyOrderCount = s.OrderCount,
                    Date = s.Date
                })
                .ToList();

            return View(stats);
        }

    }
}
