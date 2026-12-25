using Microsoft.EntityFrameworkCore;
using RecipeAuth.Models;

namespace RecipeAuth.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<User> Users => Set<User>();
        public DbSet<Recipe> Recipes => Set<Recipe>();
        public DbSet<RecipeLike> RecipeLikes => Set<RecipeLike>();
        public DbSet<RecipeBookmark> RecipeBookmarks => Set<RecipeBookmark>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // Email უნიკალური უნდა იყოს
            modelBuilder.Entity<User>()
                .HasIndex(u => u.Email)
                .IsUnique();

            modelBuilder.Entity<Recipe>(e =>
            {
                e.HasOne(r => r.User)
                    .WithMany(u => u.Recipes)
                    .HasForeignKey(r => r.UserId)
                    .OnDelete(DeleteBehavior.Cascade);
            });

            // ერთ მომხმარებელს ერთი ლაიქი შეუძლია
            modelBuilder.Entity<RecipeLike>(e =>
            {
                e.HasKey(x => new { x.RecipeId, x.UserId });

                e.HasOne(x => x.Recipe)
                    .WithMany(r => r.Likes)
                    .HasForeignKey(x => x.RecipeId)
                    .OnDelete(DeleteBehavior.Cascade);

                // SQL Server-ში მრავალჯერადი cascade გზების თავიდან ასაცილებლად
                e.HasOne(x => x.User)
                    .WithMany()
                    .HasForeignKey(x => x.UserId)
                    .OnDelete(DeleteBehavior.Restrict);
            });

            modelBuilder.Entity<RecipeBookmark>(e =>
            {
                e.HasKey(x => new { x.RecipeId, x.UserId });

                e.HasOne(x => x.Recipe)
                    .WithMany(r => r.Bookmarks)
                    .HasForeignKey(x => x.RecipeId)
                    .OnDelete(DeleteBehavior.Cascade);

                e.HasOne(x => x.User)
                    .WithMany()
                    .HasForeignKey(x => x.UserId)
                    .OnDelete(DeleteBehavior.Restrict);
            });
        }
    }
}
