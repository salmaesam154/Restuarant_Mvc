using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using RestaurantManagement.Context;
using RestaurantManagement.Models;
using System.Security.Claims;

namespace RestaurantManagement.Controllers
{
    [Authorize]
    public class OrderController : Controller
    {
        private readonly RestaurantContext _context;
        private readonly UserManager<AppUser> _userManager;

        public OrderController(RestaurantContext context, UserManager<AppUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }
        //order in admin dashboard
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> AdminIndex()
        {
            {
                var orders = await _context.Order
                    .Include(o => o.OrderItems)
                    .ThenInclude(oi => oi.Item)
                    .Include(o => o.Customer)
                    .OrderByDescending(o => o.OrderDate)
                    .ToListAsync();

                return View(orders);
            }
        }


        // ==========================================
        public async Task<IActionResult> Index()
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null) return Unauthorized();

            var orders = await _context.Order
                .Include(o => o.OrderItems)
                .ThenInclude(oi => oi.Item)
                .Where(o => o.CustomerId == user.Id)
                .OrderByDescending(o => o.OrderDate)
                .ToListAsync();

            return View(orders);
        }

        // ========================================
        [HttpGet]
        public async Task<IActionResult> Create()
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null)
                return Unauthorized();

            var cart = await _context.Carts
                .Include(c => c.MenuItem)
                .Where(c => c.UserId == user.Id)
                .ToListAsync();


            if (!cart.Any())
                return RedirectToAction("Index", "Cart");

            ///
            var now = DateTime.Now;

            decimal originalSubtotal = cart.Sum(c => c.MenuItem.Price * c.Quantity);

            decimal happyHourDiscount = 0;
            if (now.Hour >= 15 && now.Hour < 17)
                happyHourDiscount = originalSubtotal * 0.20m;

            decimal bulkDiscount = 0;
            if (originalSubtotal > 100)
                bulkDiscount = originalSubtotal * 0.10m;

            decimal discountAmount = Math.Max(happyHourDiscount, bulkDiscount);

            decimal subtotalAfterDiscount = originalSubtotal - discountAmount;

            decimal tax = subtotalAfterDiscount * 0.085m;

            decimal total = subtotalAfterDiscount + tax;

            ViewBag.DiscountAmount = discountAmount;
            ViewBag.Subtotal = subtotalAfterDiscount; 
            ViewBag.Tax = tax;
            ViewBag.Total = total;




            //
            //ViewBag.Subtotal = cart.Sum(c => c.MenuItem.Price * c.Quantity);
            //ViewBag.Tax = ViewBag.Subtotal * 0.085m;
            //ViewBag.Total = ViewBag.Subtotal + ViewBag.Tax - ViewBag.DiscountAmount;

            return View(cart);
        }


        [HttpPost]
        public async Task<IActionResult> Confirm(string orderType, string? deliveryAddress)
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null) return Unauthorized();

            var cart = await _context.Carts
                .Include(c => c.MenuItem)
                .Where(c => c.UserId == user.Id)
                .ToListAsync();

            if (!cart.Any())
                return RedirectToAction("Index", "Cart");

            var unavailableItems = cart.Where(c => c.MenuItem == null || !c.MenuItem.IsAvailable).ToList();
            if (unavailableItems.Any())
            {
                ModelState.AddModelError("", "Some items in your cart are unavailable and cannot be ordered.");
                return View("Create", cart);
            }

            if (orderType == "Delivery" && string.IsNullOrWhiteSpace(deliveryAddress))
            {
                ModelState.AddModelError("DeliveryAddress", "Delivery address is required for delivery orders.");
                return RedirectToAction("Create");

            }

            var now = DateTime.Now;
            decimal originalSubtotal = cart.Sum(c => c.MenuItem.Price * c.Quantity);

            decimal happyHourDiscount = (now.Hour >= 15 && now.Hour < 17) ? originalSubtotal * 0.20m : 0;
            decimal bulkDiscount = (originalSubtotal > 100) ? originalSubtotal * 0.10m : 0;

            decimal discountAmount = Math.Max(happyHourDiscount, bulkDiscount);
            decimal subtotalAfterDiscount = originalSubtotal - discountAmount;
            decimal tax = subtotalAfterDiscount * 0.085m;
            decimal total = subtotalAfterDiscount + tax;
            DateTime? estimatedDeliveryTime = null;
            if (orderType == "Delivery")
            {
                int maxPrepTime = cart.Max(c => c.MenuItem.PreparationTime);
                estimatedDeliveryTime = DateTime.Now.AddMinutes(maxPrepTime + 30);
            }

            var order = new Order
            {
                CustomerId = user.Id,
                CustomerEmail = user.Email,
                CustomerPhone = user.PhoneNumber,
                TotalPrice = total,
                OrderDate = DateTime.Now,
                Status = "Preparing",
                OrderType = orderType,
                DeliveryAddress = orderType == "Delivery" ? deliveryAddress : null,
                    EstimatedDeliveryTime = estimatedDeliveryTime 

            };

            _context.Order.Add(order);
            await _context.SaveChangesAsync();

            foreach (var item in cart)
            {
                _context.orderItems.Add(new OrderItem
                {
                    OrderId = order.Id,
                    ItemId = item.MenuItemId,
                    Quantity = item.Quantity,
                    UnitPrice = item.MenuItem.Price
                });

                var today = DateTime.Today;
                var stat = await _context.DailyItemStats
                    .FirstOrDefaultAsync(s => s.MenuItemId == item.MenuItemId && s.Date == today);

                if (stat == null)
                {
                    stat = new DailyItemStats
                    {
                        MenuItemId = item.MenuItemId,
                        Date = today,
                        OrderCount = item.Quantity
                    };
                    _context.DailyItemStats.Add(stat);
                }
                else
                {
                    stat.OrderCount += item.Quantity;
                    _context.DailyItemStats.Update(stat);
                }




            }

            _context.Carts.RemoveRange(cart);

            await _context.SaveChangesAsync();

          

            return RedirectToAction("Details", new { id = order.Id });
        }




        public async Task<IActionResult> Details(int id)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (userId == null)
                return RedirectToAction("Login", "Account");

            var order = await _context.Order
                .Include(o => o.OrderItems)
                .ThenInclude(oi => oi.Item)
                .FirstOrDefaultAsync(o => o.Id == id && o.CustomerId == userId);

            if (order == null)
                return NotFound();

            var now = DateTime.Now;

  
            if (order.Status == "Preparing" && order.EstimatedDeliveryTime <= now)
            {
                if (order.OrderType == "Delivery")
                    order.Status = "Out for Delivery"; 
                else
                    order.Status = "Ready";

                _context.Update(order);
                await _context.SaveChangesAsync();
            }

            if (order.OrderType == "Delivery" && order.Status == "Out for Delivery" && order.EstimatedDeliveryTime <= now)
            {
                order.Status = "Delivered";
                _context.Update(order);
                await _context.SaveChangesAsync();
            }

            return View(order);
        }

        

        // =========================================
        [HttpPost]
        public async Task<IActionResult> Cancel(int id)
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null) return Unauthorized();

            var order = await _context.Order
                .FirstOrDefaultAsync(o => o.Id == id && o.CustomerId == user.Id);

            if (order == null) return NotFound();

            if (order.Status == "Ready" || order.Status == "Delivered")
                return BadRequest("Cannot cancel Ready or Delivered orders.");

            order.Status = "Canceled";
            await _context.SaveChangesAsync();

            return RedirectToAction("Index");
        }

        // ==========================================
        [HttpPost]
        [Authorize(Roles = "Admin")]

        public async Task<IActionResult> UpdateStatus(int id, string status)
        {
            var order = await _context.Order.FindAsync(id);
            if (order == null) return NotFound();

            order.Status = status;
            _context.Update(order);
            await _context.SaveChangesAsync();

            ViewBag.Message = $"Order #{order.Id} status updated to {status}.";
            return RedirectToAction("AdminIndex");
        }
        [HttpGet]
        public async Task<IActionResult> GetStatus(int id)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var order = await _context.Order
                .FirstOrDefaultAsync(o => o.Id == id && o.CustomerId == userId);

            if (order == null) return NotFound();

            return Json(new { status = order.Status });
        }

    }
}
