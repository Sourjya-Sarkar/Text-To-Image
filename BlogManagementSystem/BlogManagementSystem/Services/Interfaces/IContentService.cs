using BlogManagementSystem.Models;

namespace Blog_Management_System.Services.Interfaces
{
    public interface IContentService
    {
        public Task<IEnumerable<Content>> GetContentAsync(CancellationToken cancellationToken);
        public Task<Content> GetContentDetailsAsync(Guid Id, CancellationToken cancellationToken);
        public Task<(List<Content> Items, int TotalCount)> GetPagedContentAsync(int pageNumber, int pageSize, CancellationToken cancellation);
        public Task CreateContentAsync(Content content, Guid currentUserId, CancellationToken cancellationToken);
        public Task UpdateContentAsync(Content content, CancellationToken cancellationToken);
        public Task DeleteContentAsync(Guid Id, CancellationToken cancellationToken);

    }
}
