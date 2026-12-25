using System.Security.Claims;

namespace RecipeAuth.Helpers
{
    public static class ClaimsExtensions
    {
        /// <summary>შესული მომხმარებლის Id (0, თუ ვერ მოიძებნა).</summary>
        public static int GetUserId(this ClaimsPrincipal user)
        {
            var value = user.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            return int.TryParse(value, out var id) ? id : 0;
        }
    }

    public static class TextHelper
    {
        public static string Truncate(string? text, int max)
        {
            if (string.IsNullOrWhiteSpace(text)) return string.Empty;
            var single = text.Replace("\r", " ").Replace("\n", " ").Trim();
            return single.Length <= max ? single : single.Substring(0, max).TrimEnd() + "…";
        }

        /// <summary>ბმულს ვაჩვენებთ მხოლოდ თუ http/https-ია.</summary>
        public static bool IsSafeWebLink(string? url)
        {
            return Uri.TryCreate(url, UriKind.Absolute, out var uri)
                   && (uri.Scheme == Uri.UriSchemeHttp || uri.Scheme == Uri.UriSchemeHttps);
        }
    }
}
