using Mini_E_Learning.Data;
using Mini_E_Learning.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Authorization;

namespace Mini_E_Learning.Controllers
{
    [Authorize]
    public class InstructorRequestsController : Controller
    {
        private readonly ApplicationDbContext _db;
        private readonly UserManager<IdentityUser> _userManager;
        private readonly RoleManager<IdentityRole> _roleManager;
        public InstructorRequestsController(
        ApplicationDbContext context,
        UserManager<IdentityUser> userManager,
        RoleManager<IdentityRole> roleManager
        )
        {
            _db = context;
            _userManager = userManager;
            _roleManager = roleManager;
        }

        [Authorize(Roles = "Student")]
        [HttpGet]
        public async Task<IActionResult> MyRequest()
        {
            var userId = _userManager.GetUserId(User);
            var user = await _userManager.FindByIdAsync(userId!);

            if (user is null)
            {
                return NotFound();
            }
            if (await _userManager.IsInRoleAsync(user, "Instructor"))
            {
                return RedirectToAction("Index", "Home");
            }

            var requests = await _db.Instructor_Requests
                .Where(r => r.UserId == userId)
                .OrderByDescending(r => r.Date)
                .ToListAsync();

            ViewBag.pendingRequest = requests.Any(r => r.Status == "In asteptare");
            ViewBag.requests = requests;

            if (TempData.ContainsKey("message"))
            {
                ViewBag.Message = TempData["message"];
            }

            return View(new Instructor_Request());
        }

        [HttpPost]
        [Authorize(Roles = "Student")]
        public async Task<IActionResult> New(Instructor_Request request)
        {
            var userId = _userManager.GetUserId(User);

            bool pendingRequest = await _db.Instructor_Requests
                .AnyAsync(r => r.UserId == userId && r.Status == "In asteptare");

            if (pendingRequest)
            {
                return RedirectToAction("MyRequest");
            }
            if (ModelState.IsValid)
            {
                request.UserId = userId;
                request.Status = "In asteptare";
                request.Date = DateTime.Now;

                _db.Instructor_Requests.Add(request);
                await _db.SaveChangesAsync();

                TempData["message"] = "Cererea ta pentru rolul de instructor a fost trimisa!";
                return RedirectToAction("MyRequest");
            }
            else
            {
                var requests = await _db.Instructor_Requests
                    .Where(r => r.UserId == userId)
                    .OrderByDescending(r => r.Date)
                    .ToListAsync();

                ViewBag.pendingRequest = false;
                ViewBag.requests = requests;

                return View("MyRequest", request);
            }
        }
        [HttpGet]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Index()
        {
            var requests = await _db.Instructor_Requests
                .Include(r => r.User)
                .OrderBy(r => r.Status == "In asteptare" ? 0 : 1)
                .ThenByDescending(r => r.Date)
                .ToListAsync();

            return View(requests);
        }
        [HttpPost]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Approve(int id)
        {
            var request = await _db.Instructor_Requests.FindAsync(id);
            if (request is null)
            {
                return NotFound();
            }

            if (request.Status == "In asteptare")
            {
                var user = await _userManager.FindByIdAsync(request.UserId);
                if(user != null)
                {
                    request.Status = "Aprobata";
                    await _userManager.AddToRoleAsync(user, "Instructor");
                    await _db.SaveChangesAsync();
                }
            }
            return RedirectToAction("Index");
        }

        [HttpPost]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Reject(int id)
        {
            var request = await _db.Instructor_Requests.FindAsync(id);

            if (request is null)
            {
                return NotFound();
            }

            if (request.Status == "In asteptare")
            {
                var user = await _userManager.FindByIdAsync(request.UserId);
                if(user is not null)
                {
                    request.Status = "Respinsa";
                    await _db.SaveChangesAsync();
                }
            }
            return RedirectToAction("Index");
        }
    }
}
