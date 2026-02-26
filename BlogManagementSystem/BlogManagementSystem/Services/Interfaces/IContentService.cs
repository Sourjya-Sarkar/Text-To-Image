using BlogManagementSystem.Views.ViewModel;

namespace Blog_Management_System.Services.Interfaces
{
    public interface IContentService
    {
        Task<IEnumerable<ContentViewModel>> GetContentAsync(CancellationToken cancellationToken);
        Task<ContentViewModel> GetContentDetailsAsync(Guid Id, CancellationToken cancellationToken);
        Task<(List<ContentViewModel> Items, int TotalCount, int ActualPage)> GetPagedContentAsync(int pageNumber, int pageSize, CancellationToken cancellation);
        Task CreateContentAsync(ContentViewModel contentViewModel, Guid currentUserId, CancellationToken cancellationToken);
        Task UpdateContentAsync(ContentViewModel contentViewModel, CancellationToken cancellationToken);
        Task DeleteContentAsync(Guid Id, CancellationToken cancellationToken);

    }
}
