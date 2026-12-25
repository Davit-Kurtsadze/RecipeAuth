namespace RecipeAuth.Models
{
    /// <summary>მომხმარებელმა დალაიქა რეცეპტი (ერთი მომხმარებელი - ერთი ლაიქი რეცეპტზე).</summary>
    public class RecipeLike
    {
        public int RecipeId { get; set; }
        public Recipe? Recipe { get; set; }

        public int UserId { get; set; }
        public User? User { get; set; }
    }

    /// <summary>მომხმარებელმა შეინახა (Bookmark) რეცეპტი.</summary>
    public class RecipeBookmark
    {
        public int RecipeId { get; set; }
        public Recipe? Recipe { get; set; }

        public int UserId { get; set; }
        public User? User { get; set; }
    }
}
