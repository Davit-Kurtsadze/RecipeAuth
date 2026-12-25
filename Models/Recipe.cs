using System.ComponentModel.DataAnnotations;

namespace RecipeAuth.Models
{
    public class Recipe
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [StringLength(200)]
        public string Title { get; set; } = string.Empty;

        [Required]
        [StringLength(2000)]
        public string Ingredients { get; set; } = string.Empty;

        [Required]
        [StringLength(4000)]
        public string Description { get; set; } = string.Empty;

        [StringLength(500)]
        public string? VideoLink { get; set; }

        // მაგ: /images/recipes/quinoa-bowl.jpg ან /uploads/xxxx.jpg
        [StringLength(300)]
        public string? ImagePath { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        // ავტორი
        public int UserId { get; set; }
        public User? User { get; set; }

        public ICollection<RecipeLike> Likes { get; set; } = new List<RecipeLike>();
        public ICollection<RecipeBookmark> Bookmarks { get; set; } = new List<RecipeBookmark>();
    }
}
