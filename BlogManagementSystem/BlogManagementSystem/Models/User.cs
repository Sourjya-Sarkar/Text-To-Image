using Microsoft.AspNetCore.Identity;
using System.ComponentModel.DataAnnotations.Schema;

namespace BlogManagementSystem.Models
{
    public class User : IdentityUser<Guid>
    {

        public string FullName { get; set; }
        public DateTime JoinedDate { get; set; } = DateTime.UtcNow;
        public virtual ICollection<Content> Blogs { get; set; } = new List<Content>();
        public virtual Role Role { get; set; }

        [ForeignKey("RoleId")]
        public Guid RoleId { get; set; }
    }
}
