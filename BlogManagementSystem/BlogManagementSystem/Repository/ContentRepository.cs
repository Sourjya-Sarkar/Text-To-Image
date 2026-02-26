using Blog_Management_System.Repository.Interfaces;
using BlogManagementSystem.Data;
using BlogManagementSystem.Models;
using Microsoft.EntityFrameworkCore;

namespace Blog_Management_System.Repository
{
    public class ContentRepository : IContentRepository
    {
        private readonly BlogManagementDbContext _context;
        public ContentRepository(BlogManagementDbContext context)
        {
            _context = context;
        }
        #region "Get Repository"
        public async Task<IEnumerable<Content>> GetContentAll(CancellationToken cancellationToken)
        {
            return await _context.content.Include(c => c.Author).ToListAsync(cancellationToken);
        }
        public IQueryable<Content> GetAllAuthor()
        {
            return _context.content.Include(c => c.Author);
        }
        public async Task<Content> GetContentById(Guid Id, CancellationToken cancellationToken)
        {
            return await _context.content.Include(c => c.Author).FirstOrDefaultAsync(e => e.Id == Id, cancellationToken);
        }

        public async Task<Content> GetContentByName(string Name, CancellationToken cancellationToken)
        {
            return await _context.content.Include(c => c.Author).FirstOrDefaultAsync(e => e.Name == Name, cancellationToken);
        }
        #endregion

        #region "Add Repository"
        public async Task AddContent(Content content, CancellationToken cancellationToken)
        {
            await _context.AddAsync(content, cancellationToken);
        }
        #endregion

        #region "Update Repository"
        public void UpdateContent(Content content)
        {
            _context.content.Update(content);
        }
        #endregion

        #region "Delete Repository"
        public void DeleteContent(Content content)
        {
            _context.content.Remove(content);
        }
        #endregion


        #region "Save Changes Repository"
        public async Task<bool> SaveChangesAsync(CancellationToken cancellationToken)
        {
            return await _context.SaveChangesAsync(cancellationToken) > 0;
        }
        #endregion
    }
}
