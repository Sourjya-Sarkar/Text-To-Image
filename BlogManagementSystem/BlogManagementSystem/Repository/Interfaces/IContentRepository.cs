using BlogManagementSystem.Models;

namespace Blog_Management_System.Repository.Interfaces
{
    public interface IContentRepository
    {
        Task<IEnumerable<Content>> GetContentAll(CancellationToken cancellationToken);
        Task<Content> GetContentById(Guid Id, CancellationToken cancellationToken);
        Task<Content> GetContentByName(string Name, CancellationToken cancellationToken);
        IQueryable<Content> GetAllAuthor();
        Task AddContent(Content content, CancellationToken cancellationToken);
        void UpdateContent(Content content);
        void DeleteContent(Content content);
        Task<bool> SaveChangesAsync(CancellationToken cancellationToken);

    }
}
