using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using RecipeAuth.Data;
using RecipeAuth.Helpers;

namespace RecipeAuth.Controllers
{
    [Authorize]
    public class HomeController : Controller
    {
        private readonly AppDbContext _db;

        public HomeController(AppDbContext db)
        {
            _db = db;
        }

        // რეცეპტების სია (3 რეცეპტი გვერდზე)
        public async Task<IActionResult> Index(int page = 1)
        {
            var model = await _db.Recipes
                .AsNoTracking()
                .ToPagedAsync(User.GetUserId(), page);

            return View(model);
        }

        [AllowAnonymous]
        public IActionResult Error()
        {
            return Content("დაფიქსირდა შეცდომა.");
        }
    }
}
