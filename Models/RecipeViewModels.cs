using System.ComponentModel.DataAnnotations;

namespace RecipeAuth.Models
{
    /// <summary>რეცეპტის დამატების / რედაქტირების ფორმა.</summary>
    public class RecipeFormViewModel
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "რეცეპტის სახელი სავალდებულოა")]
        [StringLength(200, MinimumLength = 3, ErrorMessage = "სახელი უნდა იყოს 3-დან 200 სიმბოლომდე")]
        [Display(Name = "Recipe Name")]
        public string Title { get; set; } = string.Empty;

        [Required(ErrorMessage = "ინგრედიენტები სავალდებულოა")]
        [StringLength(2000, MinimumLength = 3, ErrorMessage = "ინგრედიენტები უნდა იყოს 3-დან 2000 სიმბოლომდე")]
        [Display(Name = "Ingredients")]
        public string Ingredients { get; set; } = string.Empty;

        [Required(ErrorMessage = "აღწერა სავალდებულოა")]
        [StringLength(4000, MinimumLength = 10, ErrorMessage = "აღწერა უნდა იყოს 10-დან 4000 სიმბოლომდე")]
        [Display(Name = "Description")]
        public string Description { get; set; } = string.Empty;

        [StringLength(500, ErrorMessage = "ბმული ძალიან გრძელია")]
        [RegularExpression(@"^https?://\S+$", ErrorMessage = "ბმული უნდა იწყებოდეს http:// ან https://")]
        [Display(Name = "Video Link")]
        public string? VideoLink { get; set; }

        [Display(Name = "Photo")]
        public IFormFile? Photo { get; set; }

        // რედაქტირებისას არსებული ფოტო
        public string? ExistingImagePath { get; set; }
    }

    public class RecipeCardViewModel
    {
        public int Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public string AuthorName { get; set; } = string.Empty;
        public string Ingredients { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public string? ImagePath { get; set; }
        public int LikeCount { get; set; }
        public int BookmarkCount { get; set; }
        public bool LikedByMe { get; set; }
        public bool BookmarkedByMe { get; set; }
        public bool IsOwner { get; set; }
    }

    public class RecipeDetailsViewModel
    {
        public int Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public string Ingredients { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public string? VideoLink { get; set; }
        public string? ImagePath { get; set; }
        public string AuthorName { get; set; } = string.Empty;
        public int AuthorRecipeCount { get; set; }
        public int LikeCount { get; set; }
        public int BookmarkCount { get; set; }
        public bool LikedByMe { get; set; }
        public bool BookmarkedByMe { get; set; }
        public bool IsOwner { get; set; }
    }

    public class PagedResult<T>
    {
        public List<T> Items { get; set; } = new();
        public int Page { get; set; }
        public int TotalPages { get; set; }
        public int TotalCount { get; set; }
    }

    public class SearchViewModel
    {
        public string? Q { get; set; }
        public PagedResult<RecipeCardViewModel> Results { get; set; } = new();
    }

    public class MyRecipesViewModel
    {
        // mine | liked | bookmarked
        public string Tab { get; set; } = "mine";
        public PagedResult<RecipeCardViewModel> Results { get; set; } = new();
    }
}
