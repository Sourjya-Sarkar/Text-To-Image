using System.ComponentModel.DataAnnotations;

namespace BlogManagementSystem.Models
{

    public class Content
    {
        public Guid Id { get; set; } = Guid.NewGuid();
        [Required]
        public string Name { get; set; }
        [Required]
        public string Header { get; set; }
        [Required]
        public string Body { get; set; }
        public string? Footer { get; set; }
        [Required]
        public Guid AuthorId { get; set; }
        public virtual User Author { get; set; }

    }
}
