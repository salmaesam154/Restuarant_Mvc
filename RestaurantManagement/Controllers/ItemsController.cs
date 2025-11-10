using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using RestaurantManagement.Context;
using RestaurantManagement.Models;
using RestaurantManagement.ViewModels;

namespace RestaurantManagement.Controllers
{
    public class ItemsController : Controller
    {
        private readonly RestaurantContext _context;
        public ItemsController(RestaurantContext context)
        {
            _context = context;
        }

        public async Task <IActionResult> Index()
        {
            var AllItems = await _context.Items
            .AsNoTracking()
           .Include(i => i.Catogry)
           .Select(i => new ItemsVM
            {
           id = i.Id,
           Name = i.Name,
           Description = i.Description,
           Price = i.Price,
           CatogryId = i.CatogryId,
           ImageUrl = i.ImagePath,
           IsAvailable = i.IsAvailable,
           CategoryName = i.Catogry.Name 

           })
           .ToListAsync();
            return View(AllItems);
        }
        [HttpGet]

        public async Task <IActionResult> Create()
        {
            var cats=await _context.catogries.ToListAsync();
            ItemsVM itemsVM = new ItemsVM()
            {
                Categories =new SelectList(cats, "Id", "Name")
            };
            return View(itemsVM);

        }
        [HttpPost]
        public async Task<IActionResult> Create(ItemsVM itemsVM)
        {
            if(!ModelState.IsValid)
            {
                var cats = await _context.catogries.ToListAsync();
                itemsVM.Categories = new SelectList(cats, "Id", "Name");
                return View(itemsVM);
            }
            if (await _context.Items.AnyAsync(i => i.Name == itemsVM.Name))
            {
                ModelState.AddModelError("Name", "Item name is exist");
                var cats = await _context.catogries.ToListAsync();
                itemsVM.Categories = new SelectList(cats, "Id", "Name");
                return View(itemsVM);
            }
            //for Uploading image
            string imagePath = "no-image.png"; 
            if (itemsVM.ImageFile != null && itemsVM.ImageFile.Length > 0)
            {
                string uploadDir = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/uploads");
                if (!Directory.Exists(uploadDir))
                    Directory.CreateDirectory(uploadDir);

                string uniqueName = Guid.NewGuid().ToString() + Path.GetExtension(itemsVM.ImageFile.FileName);
                string filePath = Path.Combine(uploadDir, uniqueName);

                using (var stream = new FileStream(filePath, FileMode.Create))
                {
                    await itemsVM.ImageFile.CopyToAsync(stream);
                }

                imagePath = uniqueName;
            }

            var NewItem = new MenuItem()
            {
                Name = itemsVM.Name,
                Description = itemsVM.Description,
                Price = itemsVM.Price,
                CatogryId = itemsVM.CatogryId,
                  ImagePath = imagePath,
                IsAvailable = itemsVM.IsAvailable,




            };
            await _context.Items.AddAsync(NewItem);
            await _context.SaveChangesAsync();
            TempData["SuccessMessage"] = "Item created successfully!";
            return RedirectToAction("Index");

        }
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)

            {
                return NotFound();
            }

            var Item = await _context.Items.FindAsync(id);
            if (Item == null)
            {
                return NotFound();
            }
            var cats = await _context.catogries.ToListAsync();

            var viewModel = new ItemsVM
            {
                Name = Item.Name,
                Description = Item.Description,
                Price = Item.Price,
                //Quantity = Item.Quantity,
                CatogryId = Item.CatogryId,
                ImageUrl=Item.ImagePath,
                Categories= new SelectList(cats,"Id","Name")


            };

            return View(viewModel);
        }
        [HttpPost]
        public async Task<IActionResult> Edit(int? id,ItemsVM itemsVM)
        {
            if (!ModelState.IsValid)
            {
                var cats = await _context.catogries.ToListAsync();
                itemsVM.Categories = new SelectList(cats, "Id", "Name");
                return View(itemsVM);
            }
            var Item = await _context.Items.FindAsync(id);
            if (Item == null)
            {
                return NotFound();
            }
            if (await _context.Items.AnyAsync(i => i.Name == itemsVM.Name && i.Id!=id))
            {
                ModelState.AddModelError("Name", "Item name is exist");
                var cats = await _context.catogries.ToListAsync();
                itemsVM.Categories = new SelectList(cats, "Id", "Name");
                return View(itemsVM);
            }
            if (itemsVM.ImageFile!=null && itemsVM.ImageFile.Length>0)
            {
                string uploadDir = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/uploads");
                if (!Directory.Exists(uploadDir))
                    Directory.CreateDirectory(uploadDir);

                string uniqueName = Guid.NewGuid().ToString() + Path.GetExtension(itemsVM.ImageFile.FileName);
                string filePath = Path.Combine(uploadDir, uniqueName);

                using (var stream = new FileStream(filePath, FileMode.Create))
                {
                    await itemsVM.ImageFile.CopyToAsync(stream);
                }

                Item.ImagePath = uniqueName;
            }
            var catss = await _context.catogries.ToListAsync();
            Item.Name = itemsVM.Name;
            Item.Price = itemsVM.Price;
            Item.Description = itemsVM.Description;
            Item.CatogryId = itemsVM.CatogryId;


            _context.Update(Item);

            await _context.SaveChangesAsync();
            TempData["SucessMessage"] = "Item Updated succeessfully";
            return RedirectToAction("index");
        }

        public async Task<IActionResult> Delete(int id)
        {
            var DelItem=await _context.Items.FindAsync(id);
            if (DelItem == null) 
            {
                return NotFound();            
            }
          
                 _context.Items.Remove(DelItem);
                _context.SaveChanges();
            return RedirectToAction("Index");



        }

    }


    }



