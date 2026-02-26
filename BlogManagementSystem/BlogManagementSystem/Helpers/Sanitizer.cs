using Ganss.Xss;

namespace BlogManagementSystem.Helpers
{
    public class Sanitizer
    {
        private readonly IHtmlSanitizer _htmlSanitizer;
        public Sanitizer(IHtmlSanitizer htmlSanitizer)
        {
            _htmlSanitizer = htmlSanitizer;
            ConfigureSanitizer();
        }
        private void ConfigureSanitizer()
        {

            var tags = new[] { "style", "link", "meta", "svg", "use", "img", "table", "tr", "td", "th", "tbody", "thead" };
            foreach (var tag in tags) _htmlSanitizer.AllowedTags.Add(tag);

            var attrs = new[] { "class", "id", "rel", "href", "src", "defer", "async", "property", "content", "charset", "style" };
            foreach (var attr in attrs) _htmlSanitizer.AllowedAttributes.Add(attr);

            _htmlSanitizer.AllowedCssProperties.Add("border");
            _htmlSanitizer.AllowedCssProperties.Add("width");
            _htmlSanitizer.AllowedCssProperties.Add("background-color");
        }
        public string Sanitize(string? html)
        {
            if (string.IsNullOrWhiteSpace(html))
                return string.Empty;

            return _htmlSanitizer.Sanitize(html);
        }
    }

}


