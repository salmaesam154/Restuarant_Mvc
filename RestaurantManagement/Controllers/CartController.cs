using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using RestaurantManagement.Context;
using RestaurantManagement.Helpers;
using RestaurantManagement.Models;
using System.Security.Claims;

namespace RestaurantManagement.Controllers
{
    [Authorize]
    public class CartController : Controller
    {
        private readonly RestaurantContext _context;

        public CartController(RestaurantContext context)
        {
            _context = context;
        }

        // ==================== =====================
        public async Task<IActionResult> Index()
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (userId == null)
            {
                return RedirectToAction("Login", "Account");
            }

            var cartItems = await _context.Carts
                .Include(m => m.MenuItem)
                .Where(c => c.UserId == userId)
                .ToListAsync();

            ViewBag.CartCount = cartItems.Sum(c => c.Quantity);

            return View(cartItems);
        }

        // =========================================
        public async Task<IActionResult> AddToCart(int id)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            if (userId == null)
            {
                TempData["ErrorMessage"] = "You need to log in first!";
                return RedirectToAction("Login", "Account");
            }

            

            var existingItem = await _context.Carts
                .FirstOrDefaultAsync(c => c.UserId == userId && c.MenuItemId == id);

            var menuItem = await _context.Items.FindAsync(id);

            if (menuItem == null || !menuItem.IsAvailable)
            {
                TempData["ErrorMessage"] = "This item is currently unavailable.";
                return RedirectToAction("Index", "Menue");
            }

            if (existingItem != null)
            {
                existingItem.Quantity++;
            }
            else
            {
                var newItem = new Cart
                {
                    UserId = userId,
                    MenuItemId = id,
                    Quantity = 1,
                    AddedAt = DateTime.Now
                };
                _context.Carts.Add(newItem);
            }

            await _context.SaveChangesAsync();
            //**

            var cartCount = await _context.Carts
                .Where(c => c.UserId == userId)
                .SumAsync(c => c.Quantity);
            ViewBag.CartCount = cartCount;

            TempData["SuccessMessage"] = "Item has been added to your cart successfully!";

            return RedirectToAction("Index", "Menue");
        }

        // ==========================================
        public async Task<IActionResult> Remove(int id)
        {
            var cartItem = await _context.Carts.FindAsync(id);
            if (cartItem != null)
            {
                _context.Carts.Remove(cartItem);
                await _context.SaveChangesAsync();
            }
            return RedirectToAction("Index");
        }

        // ========================================
        public async Task<IActionResult> Clear()
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var items = _context.Carts.Where(c => c.UserId == userId);
            _context.Carts.RemoveRange(items);
            await _context.SaveChangesAsync();

            return RedirectToAction("Index");
        }

        // ==========================================
        public async Task<IActionResult> IncreaseQuantity(int id)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (userId == null)
                return RedirectToAction("Login", "Account");

            var cartItem = await _context.Carts
                .FirstOrDefaultAsync(c => c.Id == id && c.UserId == userId);

            if (cartItem != null)
            {
                cartItem.Quantity++;
                await _context.SaveChangesAsync();
            }

            return RedirectToAction("Index");
        }

        // ==========================================
        public async Task<IActionResult> DecreaseQuantity(int id)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (userId == null)
                return RedirectToAction("Login", "Account");

            var cartItem = await _context.Carts
                .FirstOrDefaultAsync(c => c.Id == id && c.UserId == userId);

            if (cartItem != null)
            {
                if (cartItem.Quantity > 1)
                    cartItem.Quantity--;
                else
                    _context.Carts.Remove(cartItem);

                await _context.SaveChangesAsync();
            }

            return RedirectToAction("Index");
        }
    }
}
