using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using RestaurantManagement.Context;
using RestaurantManagement.Models;
using RestaurantManagement.ViewModels;
using System.Runtime.Intrinsics.Arm;

namespace RestaurantManagement.Controllers
{
    public class CategoryController : Controller
    {
        private readonly RestaurantContext Context;
        public CategoryController(RestaurantContext context)
        {
            Context = context;
        }
        //Display All catogries
        public async Task <IActionResult> Index()
        {
            var cats= await Context.catogries.ToListAsync();
            return View(cats);
        }
        //go to form to create cat
        public IActionResult Create()
        {
            return View();
            
        }
        [HttpPost]

        public async Task<IActionResult> Create(Catogry catogry)
        {
            if (!ModelState.IsValid)
            {
              return  RedirectToAction("Create");// دي هتودينا الفورم تاني وكمان هيظهر معاها اي ايرور  عشان الموديل استيت
            }
            if(await Context.catogries.AnyAsync(c=>c.Name==catogry.Name))
            {
                ModelState.AddModelError("Name", "Catogry name is already exist ");
                return View(catogry);

            }
            //كده خلاص نضيفه عشان اتاكدنا ان مفيش اخطاء

            var Cat = new Catogry()
            {
                Name = catogry.Name,
                Description=catogry.Description,

            };
            //add in memory
            await Context.AddAsync(Cat);
            //save in database
            await Context.SaveChangesAsync();
            TempData["SuccessMessage"] = "Catogry created successfully!";
            return RedirectToAction("Index");



        }
        public async Task <IActionResult> Update(int id)
        {
            
            var updatedcat =await Context.catogries.FindAsync(id);
            if(updatedcat==null)
            {
                return NotFound();
            }

            
            return View(updatedcat);


        }
        [HttpPost]
        public async Task<IActionResult> Update(Catogry cat,int? id)
        {
            if (!ModelState.IsValid)
            {
                return View(cat);
            }
            var Updatedcat=Context.catogries.Find(id);
            if (Updatedcat == null)
            {
                return NotFound();

            }
            if (await Context.catogries.AnyAsync(c => c.Name == cat.Name && c.Id != id))
            {
                ModelState.AddModelError("Name", "Category name already exists");
                return View(cat);
            }
            Updatedcat.Name = cat.Name;
            Updatedcat.Description = cat.Description;
            Context.Update(Updatedcat);
            await Context.SaveChangesAsync();

            TempData["SuccessMessage"] = "Category updated successfully";
            return RedirectToAction("Index");
        }
        public async Task<IActionResult> Delete(int id)
        {
            var DelCat = await Context.catogries.FindAsync(id);
            if (DelCat == null)
            {
                return NotFound();
            }

            Context.catogries.Remove(DelCat);
            Context.SaveChanges();
            return RedirectToAction("Index");



        }


    }
}
