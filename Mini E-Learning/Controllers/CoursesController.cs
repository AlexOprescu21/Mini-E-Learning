using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Mini_E_Learning.Data;
using Mini_E_Learning.Models;

namespace Mini_E_Learning.Controllers;

public class CoursesController : Controller
{
    private readonly ApplicationDbContext db;

    private readonly UserManager<IdentityUser> _userManager;

    private readonly RoleManager<IdentityRole> _roleManager;

    private readonly IWebHostEnvironment _env;
    public CoursesController(
    ApplicationDbContext context,   
    UserManager<IdentityUser> userManager,
    RoleManager<IdentityRole> roleManager, 
    IWebHostEnvironment env
    )
    {
        db= context;
        _userManager= userManager;
        _roleManager= roleManager;
        _env = env;
    }
    [HttpGet]
    public async Task<IActionResult> Index()
    {
        var currentUserId = _userManager.GetUserId(User);
        var isAdmin = User.IsInRole("Admin");
        List<Course> courses;
        if (isAdmin) { 
            courses = await db.Courses
                 .Include(c => c.Category)
                 .Include(c => c.Instructor)
                 .Include(c => c.Reviews)
                 .OrderBy(c => c.Title)
                 .ToListAsync();
         }
        else
        {
            courses = await db.Courses
                 .Include(c => c.Category)
                 .Include(c => c.Instructor)
                 .Include(c => c.Reviews)
                 .Where(c => c.Status == "Aprobat")
                 .OrderBy(c => c.Title)
                 .ToListAsync();
        }
        ViewBag.Courses = courses;
        if(TempData.ContainsKey("message"))
        {
            ViewBag.Message = TempData["message"];
            ViewBag.Alert = TempData["messageType"];
        }
        ViewBag.UserCurent = _userManager.GetUserId(User);
        return View();
    }
    [HttpGet]
    public async Task<IActionResult> Show(int id)
    {
        var currentUserId = _userManager.GetUserId(User);
        Course? cs = await db.Courses
                            .Include(c => c.Category)
                            .Include(c => c.Instructor)
                            .Include(c => c.Reviews)
                                .ThenInclude(c => c.User) 
                            .Where(c => c.Id == id)
                            .FirstOrDefaultAsync();
        if (cs is null)
        {
            return NotFound();
        }
        if (cs.Status != "Aprobat" && cs.InstructorId != currentUserId && !User.IsInRole("Admin"))
        {
            return Forbid();
        }
        if (TempData.ContainsKey("message"))
        {
            ViewBag.Message = TempData["message"];
            ViewBag.Alert = TempData["messageType"];
        }

        ViewBag.UserCurent = _userManager.GetUserId(User);
        ViewBag.isEnrolled = await db.Enrollments.AnyAsync(e => e.UserId == currentUserId && e.CourseId == id);
        ViewBag.inWishList = await db.WishListItems.AnyAsync(w => w.UserId == currentUserId && w.CourseId == id);

        return View(cs);
    }
    [HttpGet]
    [Authorize(Roles = "Instructor,Admin")]
    public async Task<IActionResult> New()
    {
        Course cs = new Course();

        cs.Categ = await GetAllCategories();

        return View(cs);
    }

    [HttpPost]
    [Authorize(Roles = "Instructor,Admin")]
    public async Task<IActionResult> New(Course cs, IFormFile? Image_Url)
    {
        cs.InstructorId = _userManager.GetUserId(User);
        cs.Status = "In asteptare";

        if (Image_Url != null && Image_Url.Length > 0)
        {
            var allowedExtensions = new[] { ".jpeg", ".jpg", ".png", ".gif", ".mp4", ".mov" };
            var fileExtension = Path.GetExtension(Image_Url.FileName).ToLowerInvariant();

            if (!allowedExtensions.Contains(fileExtension))
            {
                ModelState.AddModelError("Image_Url", "Fisierul trebuie sa fie o imagine (jpg, jpeg, png, gif) sau un video (mp4, mov).");
                cs.Categ = await GetAllCategories();
                return View(cs);
            }

            if (Image_Url.Length > 10 * 1024 * 1024)
            {
                ModelState.AddModelError("Image_Url", "Fisierul nu poate depasi 10 MB.");
                cs.Categ = await GetAllCategories();
                return View(cs);
            }

            var fileName = Guid.NewGuid().ToString() + fileExtension;
            var storagePath = Path.Combine(_env.WebRootPath, "images", fileName);
            var databaseFileName = "/images/" + fileName;

            Directory.CreateDirectory(Path.Combine(_env.WebRootPath, "images"));

            using (var fileStream = new FileStream(storagePath, FileMode.Create))
            {
                await Image_Url.CopyToAsync(fileStream);
            }

            ModelState.Remove(nameof(cs.Image_Url));
            cs.Image_Url = databaseFileName;
        }

        if (TryValidateModel(cs))
        {
            db.Courses.Add(cs);
            await db.SaveChangesAsync();
            TempData["message"] = "Cursul a fost adăugat";
            TempData["messageType"] = "alert-success";
            return RedirectToAction("MyCourses", "Courses");
        }
        else
        {
            cs.Categ = await GetAllCategories();
            return View(cs);
        }
    }
    [NonAction]
    public async Task<IEnumerable<SelectListItem>> GetAllCategories()
    {
        var selectList = new List<SelectListItem>();

        var categories = await (from cat in db.Categories
                                orderby cat.Name
                                select cat).ToListAsync();

        foreach (var category in categories)
        {
            selectList.Add(new SelectListItem
            {
                Value = category.Id.ToString(),
                Text = category.Name
            });
        }

        return selectList;
    }
    [HttpGet]
    [Authorize(Roles ="Instructor,Admin")]
    public async Task<IActionResult> Edit(int id)
    {
        Course? cs= await db.Courses
                            .Include(c => c.Category)
                            .FirstOrDefaultAsync(c => c.Id == id);

        if (cs is null)
        {
            return NotFound();
        }
        if(cs.InstructorId == _userManager.GetUserId(User) || User.IsInRole("Admin"))
            {
            cs.Categ = await GetAllCategories();

            return View(cs);
            }
        else
        {
            TempData["message"] = "Nu aveti dreptul de a modifica un curs care nu va apartine";
            TempData["messageType"] = "alert-danger";
            return RedirectToAction("Index"); 
        }
    }
    [HttpPost]
    public async Task<IActionResult> Edit(int id, Course requestCourse)
    {
        Course? cs = await db.Courses.FindAsync(id);

        if (cs is null)
        {
            return NotFound();
        }
        if (cs.InstructorId != _userManager.GetUserId(User) && !User.IsInRole("Admin"))
        {
            TempData["message"] = "Nu aveti dreptul de a modifica un curs care nu va apartine";
            TempData["messageType"] = "alert-danger";
            return RedirectToAction("Index");
        }
            if (ModelState.IsValid)
        {
            cs.Title = requestCourse.Title;
            cs.Description = requestCourse.Description;
            cs.Available_Seats = requestCourse.Available_Seats;
            cs.Level = requestCourse.Level;
            cs.Status = "In Asteptare";
            cs.CategoryId = requestCourse.CategoryId;

            await db.SaveChangesAsync();
            TempData["message"] = "Cursul a fost modificat";
            TempData["messageType"] = "alert-success";
            return RedirectToAction("MyCourses");
        }
        else
        {
            requestCourse.Categ = await GetAllCategories();
            return View(requestCourse);
        }
    }
    [HttpPost]
    [Authorize(Roles ="Instructor,Admin")]
    public async Task<IActionResult> Delete(int id)
    {
        Course? cs = await db.Courses.FindAsync(id);

        if (cs is null)
        {
            return NotFound();
        }
        if (cs.InstructorId == _userManager.GetUserId(User))
        {
            db.Courses.Remove(cs);
            await db.SaveChangesAsync();
            TempData["message"] = "Cursul a fost șters";
            return RedirectToAction("MyCourses");
        }
        else if (User.IsInRole("Admin"))
        {
            db.Courses.Remove(cs);
            await db.SaveChangesAsync();
            TempData["message"] = "Cursul a fost șters";
            return RedirectToAction("Index");
        }
        else
        {
            TempData["message"] = "Nu aveti dreptul de a sterge un curs care nu va apartine";
            TempData["messageType"] = "alert-danger";
            return RedirectToAction("NyCourses");
        }
    }

    [HttpGet]
    [Authorize(Roles ="Admin")]
    public async Task<IActionResult> PendingCourses()
    {
        var pendingCourses = await db.Courses
            .Include(c => c.Category)
            .Include(c => c.Reviews)
            .Include(c => c.Instructor)
            .Where(c => c.Status == "In Asteptare")
            .OrderBy(c => c.Title)
            .ToListAsync();
       if(TempData.ContainsKey("message"))
        {
            ViewBag.Message=TempData["message"];
            ViewBag.Alert = TempData["messageType"];
        }
        ViewBag.UserCurent = _userManager.GetUserId(User);
        return View(pendingCourses);
    }

    [HttpPost]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Approve(int id , string? AdminFeed_Back)
    {
        Course? cs = await db.Courses.FindAsync(id);
        if( cs is null)
        {
            return NotFound();
        }
        cs.Status = "Aprobat";
        cs.AdminFeed_Back = AdminFeed_Back ?? string.Empty;
        await db.SaveChangesAsync();
        TempData["message"] = "Cursul a fost aprobat!";
        TempData["messageType"] = "alert-success";
        return RedirectToAction("PendingCourses");
    }

    [HttpPost]
    [Authorize(Roles ="Admin")]
    public async Task<IActionResult> Reject(int id, string? AdminFeed_Back)
    {
        Course? cs = await db.Courses.FindAsync(id);
        if (cs is null)
        {
            return NotFound();
        }
        cs.Status = "Respins";
        cs.AdminFeed_Back = AdminFeed_Back ?? string.Empty;
        await db.SaveChangesAsync();
        TempData["message"] = "Cursul a fost respins!";
        TempData["messageType"] = "alert-danger";
        return RedirectToAction("PendingCourses");
    }
    [HttpGet]
    [Authorize(Roles = "Instructor,Admin")]
    public async Task<IActionResult> MyCourses()
    {
        var currentUserId = _userManager.GetUserId(User);

        var myCourses = await db.Courses
            .Include(c => c.Category)
            .Include(c => c.Instructor)
            .Include(c => c.Reviews)
            .Where(c => c.InstructorId == currentUserId)
            .OrderBy(c => c.Title)
            .ToListAsync();

        if (TempData.ContainsKey("message"))
        {
            ViewBag.Message = TempData["message"];
            ViewBag.Alert = TempData["messageType"];
        }

        ViewBag.UserCurent = currentUserId;
        return View(myCourses);
    }
}
