using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using RestaurantManagement.Context;
using RestaurantManagement.ViewModels;
using System;
using System.Threading.Tasks;

namespace RestaurantManagement.Controllers
{
    public class MenueController : Controller
    {
        private readonly RestaurantContext _context;

        public MenueController(RestaurantContext context)
        {
            _context = context;
        }
        public async Task<IActionResult> Index(int? categoryId, string searchTerm)
        {
               ViewBag.Categories = await _context.catogries
              .Include(c => c.MenuItems)
              .Where(c => c.MenuItems.Any(i => i.IsAvailable))
              .Select(c => new CategoryVM
                          {
                              Id = c.Id,
                              Name = c.Name
                          })
                            .ToListAsync();



            // Items
            var itemsQuery = _context.Items.AsQueryable();

            if (categoryId.HasValue)
            {
                itemsQuery = itemsQuery.Where(i => i.CatogryId == categoryId.Value);
            }

            if (!string.IsNullOrEmpty(searchTerm))
            {
                var lowerSearch = searchTerm.ToLower();
                itemsQuery = itemsQuery.Where(i => i.Name.ToLower().Contains(lowerSearch));
            }

            var items = itemsQuery.Select(i => new ItemsVM
            {
                id = i.Id,
                Name = i.Name,
                Description = i.Description,
                ImageUrl = i.ImagePath,
                Price = i.Price,
                CatogryId = i.CatogryId,
                PreparationTime = i.PreparationTime
                
            }).ToList();

            return View(items);

        }

    }
}
