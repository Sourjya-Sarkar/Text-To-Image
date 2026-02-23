using Blog_Management_System.Repository.Interfaces;
using Blog_Management_System.Services.Interfaces;
using BlogManagementSystem.Models;
using Ganss.Xss;
using Microsoft.EntityFrameworkCore;

namespace Blog_Management_System.Services
{
    public class ContentService : IContentService
    {
        private readonly IContentRepository _contentRepository;
        private readonly IHtmlSanitizer _htmlSanitizer;
        public ContentService(IContentRepository contentRepository, IHtmlSanitizer htmlSanitizer)
        {
            _contentRepository = contentRepository;
            _htmlSanitizer = htmlSanitizer;
        }
        #region "Services"
        public async Task<IEnumerable<Content>> GetContentAsync(CancellationToken cancellationToken)
        {
            return await _contentRepository.GetContentAll(cancellationToken);
        }
        public async Task<Content> GetContentDetailsAsync(Guid Id, CancellationToken cancellationToken)
        {
            return await _contentRepository.GetContentById(Id, cancellationToken);
        }
        public async Task<(List<Content> Items, int TotalCount)> GetPagedContentAsync(int pageNumber, int pageSize,
            CancellationToken cancellationtoken)
        {
            var query = _contentRepository.GetAllQuery();

            int totalCount = await query.CountAsync();
            var items = await query
                .OrderByDescending(c => c.Id)
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync(cancellationtoken);

            return (items, totalCount);
        }
        public async Task CreateContentAsync(Content content, Guid currentUserId, CancellationToken cancellationToken)
        {
            _htmlSanitizer.AllowedTags.Add("html");
            _htmlSanitizer.AllowedTags.Add("head");
            _htmlSanitizer.AllowedTags.Add("title");
            _htmlSanitizer.AllowedTags.Add("body");
            _htmlSanitizer.AllowedTags.Add("style");
            _htmlSanitizer.AllowedTags.Add("link");
            _htmlSanitizer.AllowedTags.Add("meta");
            _htmlSanitizer.AllowedTags.Add("svg");
            _htmlSanitizer.AllowedTags.Add("use");
            _htmlSanitizer.AllowedTags.Add("img");

            _htmlSanitizer.AllowedAttributes.Add("class");
            _htmlSanitizer.AllowedAttributes.Add("id");
            _htmlSanitizer.AllowedAttributes.Add("rel");
            _htmlSanitizer.AllowedAttributes.Add("href");
            _htmlSanitizer.AllowedAttributes.Add("src");
            _htmlSanitizer.AllowedAttributes.Add("defer");
            _htmlSanitizer.AllowedAttributes.Add("async");
            _htmlSanitizer.AllowedAttributes.Add("property");
            _htmlSanitizer.AllowedAttributes.Add("content");
            _htmlSanitizer.AllowedAttributes.Add("charset");


            //content.Header = _htmlSanitizer.Sanitize(content.Header);
            content.Body = _htmlSanitizer.Sanitize(content.Body);

            if (content.Id == Guid.Empty)
            {
                content.Id = Guid.NewGuid();
            }

            content.AuthorId = currentUserId;

            if (!string.IsNullOrWhiteSpace(content.Name))
            {
                content.Name = content.Name.Trim().Replace(" ", "-").ToLower();
            }
            await _contentRepository.AddContent(content, cancellationToken);
            await _contentRepository.SaveChangesAsync(cancellationToken);
        }
        public async Task UpdateContentAsync(Content content, CancellationToken cancellationToken)
        {
            _htmlSanitizer.AllowedTags.Add("html");
            _htmlSanitizer.AllowedTags.Add("head");
            _htmlSanitizer.AllowedTags.Add("title");
            _htmlSanitizer.AllowedTags.Add("body");
            _htmlSanitizer.AllowedTags.Add("style");
            _htmlSanitizer.AllowedTags.Add("link");
            _htmlSanitizer.AllowedTags.Add("meta");
            _htmlSanitizer.AllowedTags.Add("svg");
            _htmlSanitizer.AllowedTags.Add("use");
            _htmlSanitizer.AllowedTags.Add("img");

            _htmlSanitizer.AllowedAttributes.Add("class");
            _htmlSanitizer.AllowedAttributes.Add("id");
            _htmlSanitizer.AllowedAttributes.Add("rel");
            _htmlSanitizer.AllowedAttributes.Add("href");
            _htmlSanitizer.AllowedAttributes.Add("src");
            _htmlSanitizer.AllowedAttributes.Add("defer");
            _htmlSanitizer.AllowedAttributes.Add("async");
            _htmlSanitizer.AllowedAttributes.Add("property");
            _htmlSanitizer.AllowedAttributes.Add("content");
            _htmlSanitizer.AllowedAttributes.Add("charset");

            // content.Header = _htmlSanitizer.Sanitize(content.Header);
            content.Body = _htmlSanitizer.Sanitize(content.Body);

            if (!string.IsNullOrWhiteSpace(content.Name))
            {
                content.Name = content.Name.Trim().Replace(" ", "-").ToLower();
            }
            _contentRepository.UpdateContent(content);
            await _contentRepository.SaveChangesAsync(cancellationToken);
        }
        public async Task DeleteContentAsync(Guid Id, CancellationToken cancellationToken)
        {
            var project = await _contentRepository.GetContentById(Id, cancellationToken);
            if (project != null)
            {
                _contentRepository.DeleteContent(project);
                await _contentRepository.SaveChangesAsync(cancellationToken);
            }
        }
        #endregion
    }
}
