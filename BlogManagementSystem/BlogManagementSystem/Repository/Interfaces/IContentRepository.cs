using BlogManagementSystem.Models;

namespace Blog_Management_System.Repository.Interfaces
{
    public interface IContentRepository
    {
        public Task<IEnumerable<Content>> GetContentAll(CancellationToken cancellationToken);
        public Task<Content> GetContentById(Guid Id, CancellationToken cancellationToken);
        public Task<Content> GetContentByName(string Name, CancellationToken cancellationToken);
        public IQueryable<Content> GetAllQuery();
        public Task AddContent(Content content, CancellationToken cancellationToken);
        public void UpdateContent(Content content);
        public void DeleteContent(Content content);
        public Task<bool> SaveChangesAsync(CancellationToken cancellationToken);

    }
}
