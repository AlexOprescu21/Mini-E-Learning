using Mini_E_Learning.Data;
using Mini_E_Learning.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Authorization;
using Microsoft.Extensions.Diagnostics.HealthChecks;

namespace Mini_E_Learning.Controllers
{
    [Authorize(Roles = "Admin")]
    public class CategoriesController : Controller
    {
        private readonly ApplicationDbContext _db;
        private readonly UserManager<IdentityUser> _userManager;
        private readonly RoleManager<IdentityRole> _roleManager;
        public CategoriesController(
        ApplicationDbContext context,
        UserManager<IdentityUser> userManager,
        RoleManager<IdentityRole> roleManager
        )
        {
            _db = context;
            _userManager = userManager;
            _roleManager = roleManager;
        }

        public async Task<IActionResult> Index()
        {
            if (TempData.ContainsKey("message"))
            {
                ViewBag.Message = TempData["message"];
            }

            var categories = await _db.Categories
                               .OrderBy(c => c.Name)
                               .ToListAsync();

            ViewBag.Categories = categories;
            return View();
        }

        [HttpGet]
        public async Task<IActionResult> New()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> New(Category cat)
        {
            if (await _db.Categories.AnyAsync(c => c.Id != cat.Id && c.Name.ToLower() == cat.Name.Trim().ToLower()))
            {
                ModelState.AddModelError("Name", "Exista deja o categorie cu acest nume!");
            }

            if (ModelState.IsValid)
            {
                _db.Categories.Add(cat);
                await _db.SaveChangesAsync();
                TempData["message"] = "Categoria a fost adaugata!";
                return RedirectToAction("Index");
            }
            else
            {
                return View(cat);
            }
        }

        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            Category? cat = await _db.Categories.FindAsync(id);

            if (cat is null)
            {
                return NotFound();
            }
            else
            {
                return View(cat);
            }
        }

        [HttpPost]
        public async Task<IActionResult> Edit(int id, Category NewCategory)
        {
            Category? cat = await _db.Categories.FindAsync(id);

            if (await _db.Categories.AnyAsync(c => c.Id != cat.Id && c.Name.ToLower() == cat.Name.Trim().ToLower()))
            {
                ModelState.AddModelError("Name", "Exista deja o categorie cu acest nume!");
            }

            if (cat is null)
            {
                return NotFound();
            }
            if (ModelState.IsValid)
            {
                cat.Name = NewCategory.Name;
                await _db.SaveChangesAsync();
                TempData["message"] = "Categoria a fost modificata!";
                return RedirectToAction("Index");
            }
            else
            {
                return View(NewCategory);
            }
        }

        [HttpPost]
        public async Task<IActionResult> Delete(int id)
        {
            Category? cat = await _db.Categories.FindAsync(id);

            if(cat is null)
            {
                return NotFound();
            }

            _db.Categories.Remove(cat);
            await _db.SaveChangesAsync();
            TempData["message"] = "Categoria a fost stearsa";
            return RedirectToAction("Index");
        }

    }
}
