using RecipeAuth.Helpers;
using RecipeAuth.Models;

namespace RecipeAuth.Data
{
    /// <summary>
    /// Home გვერდის შევსება
    /// </summary>
    public static class DbSeeder
    {
        public static void Seed(AppDbContext db)
        {
            if (db.Recipes.Any())
                return;

            var chef = db.Users.FirstOrDefault(u => u.Email == "demo@recipe.local");
            if (chef == null)
            {
                chef = new User
                {
                    Name = "Demo Chef",
                    Email = "demo@recipe.local",
                    PasswordHash = PasswordHelper.Hash(Guid.NewGuid().ToString("N"))
                };
                db.Users.Add(chef);
                db.SaveChanges();
            }

            var now = DateTime.UtcNow;

            db.Recipes.AddRange(
                new Recipe
                {
                    Title = "Garden Salad with Mushrooms",
                    Ingredients = "Butter lettuce, cherry tomatoes, sautéed mushrooms, grilled beef strips, fresh chervil, chia seeds, balsamic glaze",
                    Description = "A light and fresh salad that comes together in 15 minutes. Sauté the mushrooms with a little garlic, " +
                                  "grill the beef strips until golden, then toss everything with the lettuce and tomatoes. " +
                                  "Finish with chia seeds, fresh herbs and a drizzle of balsamic glaze.",
                    VideoLink = "https://www.youtube.com/results?search_query=healthy+garden+salad+recipe",
                    ImagePath = "/images/recipes/garden-salad.jpg",
                    UserId = chef.Id,
                    CreatedAt = now
                },
                new Recipe
                {
                    Title = "Quinoa Power Bowl",
                    Ingredients = "Quinoa, kale, roasted chickpeas, avocado, snap peas, nectarine, red onion, pistachios",
                    Description = "A filling, protein-rich bowl. Cook the quinoa and massage the kale with a little olive oil and lemon. " +
                                  "Roast the chickpeas with paprika until crunchy, then arrange everything in a bowl and top with " +
                                  "sliced avocado, red onion and crushed pistachios.",
                    VideoLink = "https://www.youtube.com/results?search_query=quinoa+power+bowl+recipe",
                    ImagePath = "/images/recipes/quinoa-bowl.jpg",
                    UserId = chef.Id,
                    CreatedAt = now.AddMinutes(-1)
                },
                new Recipe
                {
                    Title = "Sweet Potato & Lentil Salad",
                    Ingredients = "Baby spinach, radicchio, cooked lentils, roasted sweet potato, avocado, red onion, parsley, pomegranate seeds",
                    Description = "Roast cubed sweet potato at 200°C for about 25 minutes. Toss the warm sweet potato with the lentils, " +
                                  "spinach and radicchio, then top with sliced avocado, red onion, parsley and pomegranate seeds. " +
                                  "Dress with olive oil and lemon juice.",
                    ImagePath = "/images/recipes/lentil-avocado-salad.jpg",
                    UserId = chef.Id,
                    CreatedAt = now.AddMinutes(-2)
                });

            db.SaveChanges();
        }
    }
}
