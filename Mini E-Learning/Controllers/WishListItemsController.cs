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
    public class WishListItemsController : Controller
    {
        private readonly ApplicationDbContext _db;
        private readonly UserManager<IdentityUser> _userManager;
        private readonly RoleManager<IdentityRole> _roleManager;
        public WishListItemsController(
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
        [Authorize(Roles = "Student")]
        public async Task<IActionResult> New(int courseId)
        {
            var userId = _userManager.GetUserId(User);

            if (User.Identity?.IsAuthenticated != true)
            {
                TempData["ErrorMessage"] = "Pentru a continua, autentifica-te sau creeaza un cont";
                return RedirectToPage("/Account/login", new { area = "Identity", returnUrl = Url.Action("Show", "Courses", new { id = courseId }) });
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
            bool inWishList = await _db.WishListItems.AnyAsync(w => w.CourseId == courseId && w.UserId == userId);

            if (isEnrolled)
            {
                TempData["message"] = "Esti deja inscris";
                TempData["messageType"] = "alert-danger";
                return RedirectToAction("Show", "Courses", new { id = courseId });
            }

            if (inWishList)
            {
                TempData["message"] = "Cursul e deja in Wishlist";
                TempData["messageType"] = "alert-danger";
                return RedirectToAction("Show", "Courses", new { id = courseId });
            }

            _db.WishListItems.Add(new WishListItem
            {
                UserId = userId,
                CourseId = courseId,
                Date = DateTime.Now
            });

            await _db.SaveChangesAsync();

            TempData["message"] = "Cursul a fost adaugat in Wishlist";
            TempData["messageType"] = "alert-success";

            return RedirectToAction("Show", "Courses", new { id = courseId });
        }

        [HttpPost]
        public async Task<IActionResult> Delete(int courseId)
        {
            var userId = _userManager.GetUserId(User);

            var item = await _db.WishListItems.FindAsync(userId, courseId);

            if(item is null)
            {
                return NotFound();
            }

            _db.WishListItems.Remove(item);

            await _db.SaveChangesAsync();

            return RedirectToAction("Index", "Enrollments");
        }
    }
}
