using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Mini_E_Learning.Data;
using Mini_E_Learning.Models;

namespace Mini_E_Learning.Controllers
{
    public class EnrollmentsController : Controller
    {
        private readonly ApplicationDbContext _db;
        private readonly UserManager<IdentityUser> _userManager;
        private readonly RoleManager<IdentityRole> _roleManager;
        public EnrollmentsController(
        ApplicationDbContext context,
        UserManager<IdentityUser> userManager,
        RoleManager<IdentityRole> roleManager
        )
        {
            _db = context;
            _userManager = userManager;
            _roleManager = roleManager;
        }

        [HttpPost]
        public async Task<IActionResult> New(int courseId)
        {
            var userId = _userManager.GetUserId(User);

            if(User.Identity?.IsAuthenticated != true)
            {
                TempData["ErrorMessage"] = "Pentru a continua, autentifica-te sau creeaza un cont";
                return RedirectToPage("/Account/Login", new { area = "Identity", returnUrl = Url.Action("Show", "Courses", new { id = courseId }) });
            }

            if (!User.IsInRole("Student"))
            {
                return Forbid();
            }

            var course = await _db.Courses.FindAsync(courseId);

            if (course is null || course.Status != "Aprobat") 
            {
                return NotFound();
            }

            bool isEnrolled = await _db.Enrollments.AnyAsync(e => e.CourseId == courseId && e.UserId == userId);

            if(isEnrolled)
            {
                TempData["message"] = "Esti deja inscris";
                TempData["messageType"] = "alert-danger";
                return RedirectToAction("Show", "Courses", new { id = courseId });
            }

            if(course.Available_Seats <= 0)
            {
                TempData["message"] = "Nu mai sunt locuri la curs";
                TempData["messageType"] = "alert-danger";
                return RedirectToAction("Show", "Courses", new { id = courseId });
            }

            _db.Enrollments.Add(new Enrollment
            {
                UserId = userId,
                CourseId = courseId,
                DateEnrollment = DateTime.Now
            });

            course.Available_Seats--;

            var wishItem = await _db.WishListItems.FindAsync(userId, courseId);

            if(wishItem != null)
            {
                _db.WishListItems.Remove(wishItem);
            }

            await _db.SaveChangesAsync();

            TempData["message"] = "Te-ai inscris cu succes!";
            TempData["messageType"] = "alert-success";

            return RedirectToAction("Show", "Courses", new { id = courseId });
        }

        [HttpGet]
        [Authorize(Roles = "Student")]
        public async Task<IActionResult> Index()
        {
            var userId = _userManager.GetUserId(User);

            var enrollments = await _db.Enrollments
                            .Where(e => e.UserId == userId)
                            .Include(e => e.Course)
                            .ThenInclude(c => c.Category)
                            .Include(e => e.Course)
                            .ThenInclude(c => c.Instructor)
                            .Include(e => e.Course)
                            .ThenInclude(c => c.Reviews)
                            .OrderByDescending(e => e.DateEnrollment)
                            .ToListAsync();

            var wishlistItems = await _db.WishListItems
                                .Where(e => e.UserId == userId)
                                .Include(e => e.Course)
                                .ThenInclude(c => c.Category)
                                .Include(e => e.Course)
                                .ThenInclude(c => c.Instructor)
                                .Include(e => e.Course)
                                .ThenInclude(c => c.Reviews)
                                .OrderByDescending(e => e.Date)
                                .ToListAsync();

            ViewBag.wishlistItems = wishlistItems;

            return View(enrollments);
        }
    }
}
