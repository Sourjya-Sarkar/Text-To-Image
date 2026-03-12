using System.ComponentModel.DataAnnotations;

namespace Text_To_Image.Models
{
    public class ImageViewModel
    {
        [Required(ErrorMessage = "Please enter some text.")]
        [StringLength(100, ErrorMessage = "Text is too long.")]
        public string Text { get; set; }
        [Required]
        public string Font { get; set; }
        [Range(10, 72, ErrorMessage = "Font size must be between 10 and 72")]
        public int Size { get; set; }
        public string Color { get; set; }
        public string Alignment { get; set; }
        public string Position { get; set; }
        public string? GeneratedImage { get; set; }
    }
}