using Blog_Management_System.Repository.Interfaces;
using Blog_Management_System.Services.Interfaces;
using BlogManagementSystem.Helpers;
using BlogManagementSystem.Models;
using BlogManagementSystem.Views.ViewModel;
using Microsoft.EntityFrameworkCore;

namespace Blog_Management_System.Services
{
    public class ContentService : IContentService
    {
        private readonly IContentRepository _contentRepository;
        private readonly Sanitizer _sanitizer;
        public ContentService(IContentRepository contentRepository, Sanitizer sanitizer)
        {
            _contentRepository = contentRepository;
            _sanitizer = sanitizer;
        }
        #region "Services"
        public async Task<IEnumerable<ContentViewModel>> GetContentAsync(CancellationToken cancellationToken)
        {
            var list = await _contentRepository.GetContentAll(cancellationToken);
            return list.Select(c => new ContentViewModel
            {
                Id = c.Id,
                Name = c.Name,
                Header = c.Header,
                Body = c.Body,
                Footer = c.Footer
            });
        }
        public async Task<ContentViewModel> GetContentDetailsAsync(Guid Id, CancellationToken cancellationToken)
        {
            var content = await _contentRepository.GetContentById(Id, cancellationToken);
            if (content == null)
                return null;

            return new ContentViewModel
            {
                Id = content.Id,
                Name = content.Name,
                Header = content.Header,
                Body = content.Body,
                Footer = content.Footer
            };
        }
        public async Task<(List<ContentViewModel> Items, int TotalCount, int ActualPage)> GetPagedContentAsync(int pageNumber, int pageSize,
            CancellationToken cancellationtoken)
        {
            var query = _contentRepository.GetAllAuthor();

            int totalCount = await query.CountAsync();
            int actualPage = pageNumber;
            if (pageNumber > totalCount || pageNumber < 1)
            {
                actualPage = 1;
            }
            var items = await query
                .OrderByDescending(c => c.Id)
                .Skip((actualPage - 1) * pageSize)
                .Take(pageSize)
                .Select(c => new ContentViewModel
                {
                    Id = c.Id,
                    Name = c.Name,
                    Header = c.Header,
                    Body = c.Body,
                    Footer = c.Footer
                })
                .ToListAsync(cancellationtoken);

            return (items, totalCount, actualPage);
        }
        public async Task CreateContentAsync(ContentViewModel contentViewModel, Guid currentUserId, CancellationToken cancellationToken)
        {
            var content = new Content
            {
                Id = Guid.NewGuid(),
                AuthorId = currentUserId,
                Header = contentViewModel.Header,
                Body = _sanitizer.Sanitize(contentViewModel.Body),
                Footer = contentViewModel.Footer,
                Name = contentViewModel.Name
            };
            if (!string.IsNullOrWhiteSpace(content.Name))
            {
                content.Name = content.Name.Trim().Replace(" ", "-").ToLower();
            }
            else
            {
                content.Name = "untitled-post";
            }
            await _contentRepository.AddContent(content, cancellationToken);
            await _contentRepository.SaveChangesAsync(cancellationToken);
        }
        public async Task UpdateContentAsync(ContentViewModel contentViewModel, CancellationToken cancellationToken)
        {
            var existingContent = await _contentRepository.GetContentById(contentViewModel.Id.Value, cancellationToken);

            if (existingContent == null)
            {
                throw new Exception("Content not found");
            }
            existingContent.Header = contentViewModel.Header;
            existingContent.Body = _sanitizer.Sanitize(contentViewModel.Body);
            existingContent.Footer = contentViewModel.Footer;
            if (!string.IsNullOrWhiteSpace(contentViewModel.Name))
            {
                existingContent.Name = contentViewModel.Name.Trim().Replace(" ", "-").ToLower();
            }
            _contentRepository.UpdateContent(existingContent);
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
