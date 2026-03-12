using Microsoft.AspNetCore.Mvc.Rendering;

namespace Text_To_Image.Interface

{
    public interface IDropdownService
    {
        List<SelectListItem> GetFontOptions();
        List<SelectListItem> GetFontSizeOptions();
        List<SelectListItem> GetColorOptions();
        List<SelectListItem> GetAlignmentOptions();
        List<SelectListItem> GetPositionOptions();
    }
}