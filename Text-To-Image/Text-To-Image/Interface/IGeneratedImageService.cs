using Text_To_Image.Models;

namespace Text_To_Image.Interface
{
    public interface IGeneratedImageService
    {
        string GeneratedImage(ImageViewModel model);
    }
}
