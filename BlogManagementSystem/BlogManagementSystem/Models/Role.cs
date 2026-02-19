using Microsoft.AspNetCore.Identity;

namespace BlogManagementSystem.Models
{
    public class Role : IdentityRole<Guid>
    {
        public virtual ICollection<User> Users { get; set; }
    }
}
