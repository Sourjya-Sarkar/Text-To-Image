using System.ComponentModel.DataAnnotations;

namespace BlogManagementSystem.DTO
{
    public class EditUserDto
    {
        public Guid Id { get; set; }
        public string Username { get; set; }
        public string Email { get; set; }
        public string FullName { get; set; }

        [MaxLength(10)]
        public string PhoneNumber { get; set; }
    }
}