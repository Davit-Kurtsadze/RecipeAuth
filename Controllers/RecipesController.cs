using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using RecipeAuth.Data;
using RecipeAuth.Helpers;
using RecipeAuth.Models;

namespace RecipeAuth.Controllers
{
    [Authorize]
    public class RecipesController : Controller
    {
        private static readonly string[] AllowedExtensions = { ".jpg", ".jpeg", ".png", ".webp" };
        private const long MaxPhotoBytes = 5 * 1024 * 1024; // 5 MB

        private readonly AppDbContext _db;
        private readonly IWebHostEnvironment _env;

        public RecipesController(AppDbContext db, IWebHostEnvironment env)
        {
            _db = db;
            _env = env;
        }

        // ---------- DETAILS ----------

        [HttpGet]
        public async Task<IActionResult> Details(int id)
        {
            var userId = User.GetUserId();

            var model = await _db.Recipes
                .AsNoTracking()
                .Where(r => r.Id == id)
                .Select(r => new RecipeDetailsViewModel
                {
                    Id = r.Id,
                    Title = r.Title,
                    Ingredients = r.Ingredients,
                    Description = r.Description,
                    VideoLink = r.VideoLink,
                    ImagePath = r.ImagePath,
                    AuthorName = r.User!.Name,
                    AuthorRecipeCount = r.User!.Recipes.Count,
                    LikeCount = r.Likes.Count,
                    BookmarkCount = r.Bookmarks.Count,
                    LikedByMe = r.Likes.Any(l => l.UserId == userId),
                    BookmarkedByMe = r.Bookmarks.Any(b => b.UserId == userId),
                    IsOwner = r.UserId == userId
                })
                .FirstOrDefaultAsync();

            if (model == null)
                return NotFound();

            return View(model);
        }

        // ---------- CREATE (Add Menu) ----------

        [HttpGet]
        public IActionResult Create()
        {
            return View(new RecipeFormViewModel());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(RecipeFormViewModel model)
        {
            ValidatePhoto(model.Photo);

            if (!ModelState.IsValid)
                return View(model);

            var recipe = new Recipe
            {
                Title = model.Title.Trim(),
                Ingredients = model.Ingredients.Trim(),
                Description = model.Description.Trim(),
                VideoLink = string.IsNullOrWhiteSpace(model.VideoLink) ? null : model.VideoLink.Trim(),
                UserId = User.GetUserId()
            };

            if (model.Photo is { Length: > 0 })
                recipe.ImagePath = await SavePhotoAsync(model.Photo);

            _db.Recipes.Add(recipe);
            await _db.SaveChangesAsync();

            return RedirectToAction(nameof(Details), new { id = recipe.Id });
        }

        // ---------- EDIT (მხოლოდ საკუთარი რეცეპტი) ----------

        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            var userId = User.GetUserId();
            var recipe = await _db.Recipes.AsNoTracking().FirstOrDefaultAsync(r => r.Id == id);

            if (recipe == null || recipe.UserId != userId)
                return NotFound();

            return View(new RecipeFormViewModel
            {
                Id = recipe.Id,
                Title = recipe.Title,
                Ingredients = recipe.Ingredients,
                Description = recipe.Description,
                VideoLink = recipe.VideoLink,
                ExistingImagePath = recipe.ImagePath
            });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(RecipeFormViewModel model)
        {
            var userId = User.GetUserId();
            var recipe = await _db.Recipes.FirstOrDefaultAsync(r => r.Id == model.Id);

            if (recipe == null || recipe.UserId != userId)
                return NotFound();

            ValidatePhoto(model.Photo);

            if (!ModelState.IsValid)
            {
                model.ExistingImagePath = recipe.ImagePath;
                return View(model);
            }

            recipe.Title = model.Title.Trim();
            recipe.Ingredients = model.Ingredients.Trim();
            recipe.Description = model.Description.Trim();
            recipe.VideoLink = string.IsNullOrWhiteSpace(model.VideoLink) ? null : model.VideoLink.Trim();

            if (model.Photo is { Length: > 0 })
            {
                var oldPath = recipe.ImagePath;
                recipe.ImagePath = await SavePhotoAsync(model.Photo);
                DeleteUploadedFile(oldPath);
            }

            await _db.SaveChangesAsync();

            return RedirectToAction(nameof(Details), new { id = recipe.Id });
        }

        // ---------- DELETE (მხოლოდ საკუთარი რეცეპტი) ----------

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            var userId = User.GetUserId();
            var recipe = await _db.Recipes.FirstOrDefaultAsync(r => r.Id == id);

            if (recipe == null || recipe.UserId != userId)
                return NotFound();

            var imagePath = recipe.ImagePath;

            _db.Recipes.Remove(recipe);
            await _db.SaveChangesAsync();

            DeleteUploadedFile(imagePath);

            return RedirectToAction(nameof(MyRecipes));
        }

        // ---------- SEARCH (Search Menu) ----------

        [HttpGet]
        public async Task<IActionResult> Search(string? q, int page = 1)
        {
            var query = _db.Recipes.AsNoTracking().AsQueryable();

            if (!string.IsNullOrWhiteSpace(q))
            {
                q = q.Trim();
                query = query.Where(r =>
                    r.Title.Contains(q) ||
                    r.Ingredients.Contains(q) ||
                    r.User!.Name.Contains(q));
            }

            var model = new SearchViewModel
            {
                Q = q,
                Results = await query.ToPagedAsync(User.GetUserId(), page)
            };

            return View(model);
        }

        // ---------- YOUR RECIPES ----------

        [HttpGet]
        public async Task<IActionResult> MyRecipes(string? tab, int page = 1)
        {
            var userId = User.GetUserId();

            tab = tab switch
            {
                "liked" => "liked",
                "bookmarked" => "bookmarked",
                _ => "mine"
            };

            var query = _db.Recipes.AsNoTracking().AsQueryable();

            query = tab switch
            {
                "liked" => query.Where(r => r.Likes.Any(l => l.UserId == userId)),
                "bookmarked" => query.Where(r => r.Bookmarks.Any(b => b.UserId == userId)),
                _ => query.Where(r => r.UserId == userId)
            };

            var model = new MyRecipesViewModel
            {
                Tab = tab,
                Results = await query.ToPagedAsync(userId, page)
            };

            return View(model);
        }

        // ---------- LIKE / BOOKMARK ----------

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ToggleLike(int id, string? returnUrl)
        {
            var userId = User.GetUserId();

            if (!await _db.Recipes.AnyAsync(r => r.Id == id))
                return NotFound();

            var like = await _db.RecipeLikes.FindAsync(id, userId);

            if (like == null)
                _db.RecipeLikes.Add(new RecipeLike { RecipeId = id, UserId = userId });
            else
                _db.RecipeLikes.Remove(like);

            await TrySaveAsync();

            return RedirectBack(returnUrl, id);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ToggleBookmark(int id, string? returnUrl)
        {
            var userId = User.GetUserId();

            if (!await _db.Recipes.AnyAsync(r => r.Id == id))
                return NotFound();

            var bookmark = await _db.RecipeBookmarks.FindAsync(id, userId);

            if (bookmark == null)
                _db.RecipeBookmarks.Add(new RecipeBookmark { RecipeId = id, UserId = userId });
            else
                _db.RecipeBookmarks.Remove(bookmark);

            await TrySaveAsync();

            return RedirectBack(returnUrl, id);
        }

        // ---------- HELPERS ----------

        // ორმაგი დაჭერისას მეორე ჩანაწერი დუბლირებული გასაღებით ვერ ჩაიწერება, ამას ვიგნორებთ
        private async Task TrySaveAsync()
        {
            try
            {
                await _db.SaveChangesAsync();
            }
            catch (DbUpdateException)
            {
            }
        }

        private IActionResult RedirectBack(string? returnUrl, int recipeId)
        {
            if (!string.IsNullOrEmpty(returnUrl) && Url.IsLocalUrl(returnUrl))
                return LocalRedirect(returnUrl);

            return RedirectToAction(nameof(Details), new { id = recipeId });
        }

        private void ValidatePhoto(IFormFile? photo)
        {
            if (photo == null || photo.Length == 0)
                return;

            var extension = Path.GetExtension(photo.FileName).ToLowerInvariant();

            if (!AllowedExtensions.Contains(extension))
            {
                ModelState.AddModelError(nameof(RecipeFormViewModel.Photo),
                    "ფოტო უნდა იყოს JPG, PNG ან WEBP ფორმატის");
            }
            else if (photo.Length > MaxPhotoBytes)
            {
                ModelState.AddModelError(nameof(RecipeFormViewModel.Photo),
                    "ფოტოს ზომა არ უნდა აღემატებოდეს 5 MB-ს");
            }
        }

        private async Task<string> SavePhotoAsync(IFormFile photo)
        {
            var extension = Path.GetExtension(photo.FileName).ToLowerInvariant();
            var fileName = $"{Guid.NewGuid():N}{extension}";

            var folder = Path.Combine(_env.WebRootPath, "uploads");
            Directory.CreateDirectory(folder);

            await using var stream = System.IO.File.Create(Path.Combine(folder, fileName));
            await photo.CopyToAsync(stream);

            return "/uploads/" + fileName;
        }

        // ვშლით მხოლოდ ატვირთულ ფოტოებს (/uploads/...), სანიმუშო სურათებს არა
        private void DeleteUploadedFile(string? imagePath)
        {
            if (string.IsNullOrEmpty(imagePath) || !imagePath.StartsWith("/uploads/"))
                return;

            var fullPath = Path.Combine(_env.WebRootPath, "uploads", Path.GetFileName(imagePath));

            if (System.IO.File.Exists(fullPath))
                System.IO.File.Delete(fullPath);
        }
    }
}
