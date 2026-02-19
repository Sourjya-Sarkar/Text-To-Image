using Microsoft.AspNetCore.Identity;

namespace BlogManagementSystem.Models
{
    public class User : IdentityUser<Guid>
    {

        public string FullName { get; set; }
        public DateTime JoinedDate { get; set; } = DateTime.UtcNow;
        public virtual ICollection<Content> Blogs { get; set; } = new List<Content>();

    }
}
