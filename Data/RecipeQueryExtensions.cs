using Microsoft.EntityFrameworkCore;
using RecipeAuth.Models;

namespace RecipeAuth.Data
{
    public static class RecipeQueryExtensions
    {
        public const int PageSize = 3;

        public static IQueryable<RecipeCardViewModel> ToCards(this IQueryable<Recipe> query, int userId)
        {
            return query.Select(r => new RecipeCardViewModel
            {
                Id = r.Id,
                Title = r.Title,
                AuthorName = r.User!.Name,
                Ingredients = r.Ingredients,
                Description = r.Description,
                ImagePath = r.ImagePath,
                LikeCount = r.Likes.Count,
                BookmarkCount = r.Bookmarks.Count,
                LikedByMe = r.Likes.Any(l => l.UserId == userId),
                BookmarkedByMe = r.Bookmarks.Any(b => b.UserId == userId),
                IsOwner = r.UserId == userId
            });
        }

        public static async Task<PagedResult<RecipeCardViewModel>> ToPagedAsync(
            this IQueryable<Recipe> query, int userId, int page)
        {
            var total = await query.CountAsync();
            var totalPages = Math.Max(1, (int)Math.Ceiling(total / (double)PageSize));
            page = Math.Clamp(page, 1, totalPages);

            var items = await query
                .OrderByDescending(r => r.CreatedAt)
                .ThenByDescending(r => r.Id)
                .Skip((page - 1) * PageSize)
                .Take(PageSize)
                .ToCards(userId)
                .ToListAsync();

            return new PagedResult<RecipeCardViewModel>
            {
                Items = items,
                Page = page,
                TotalPages = totalPages,
                TotalCount = total
            };
        }
    }
}
