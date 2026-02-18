using Microsoft.AspNetCore.Identity;

namespace BlogManagementSystem.Models
{
    public class User : IdentityUser<Guid>
    {

        private string _fullName = string.Empty;

        public string FullName
        {
            get => _fullName;
            set
            {
                _fullName = value;
            }
        }

        public DateTime JoinedDate { get; set; } = DateTime.UtcNow;

    }
}
