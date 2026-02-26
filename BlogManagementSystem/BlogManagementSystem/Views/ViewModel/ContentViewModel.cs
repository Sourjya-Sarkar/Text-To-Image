namespace BlogManagementSystem.Views.ViewModel
{
    using System.ComponentModel.DataAnnotations;
    public class ContentViewModel
    {
        public Guid? Id { get; set; }

        [Required(ErrorMessage = "Please provide a name for this content")]
        [StringLength(100, ErrorMessage = "Name cannot exceed 100 characters")]
        [Display(Name = "Content Title")]
        public string Name { get; set; }

        [Required(ErrorMessage = "The Header section is required")]
        [Display(Name = "Header HTML")]
        public string Header { get; set; }

        [Required(ErrorMessage = "The Body section is required")]
        [Display(Name = "Body Content")]
        public string Body { get; set; }

        [Display(Name = "Footer HTML (Optional)")]
        public string? Footer { get; set; }
    }
}