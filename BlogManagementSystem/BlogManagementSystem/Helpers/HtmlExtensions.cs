using Ganss.Xss;
using System.Net;

namespace BlogManagementSystem.Helpers
{
    public static class HtmlExtensions
    {
        public static string ToSummary(this string html, int length = 150)
        {
            if (string.IsNullOrWhiteSpace(html))
                return string.Empty;

            var sanitizedString = new HtmlSanitizer();
            sanitizedString.AllowedTags.Clear();
            sanitizedString.AllowedAttributes.Clear();

            var cleanText = sanitizedString.Sanitize(html);

            var decodedText = WebUtility.HtmlDecode(cleanText).Trim();

            if (decodedText.Length <= length)
                return decodedText;

            return decodedText.Substring(0, length) + "...";
        }
    }
}