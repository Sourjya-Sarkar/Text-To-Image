using Microsoft.AspNetCore.Mvc.Rendering;
using System.Drawing.Text;
using Text_To_Image.Interface;

namespace Text_To_Image.Services
{
    public class DropdownService : IDropdownService
    {
        public List<SelectListItem> GetFontOptions()
        {
            using (var installedFonts = new InstalledFontCollection())
            {
                return installedFonts.Families
                    .Select(f => new SelectListItem { Text = f.Name, Value = f.Name })
                    .ToList();
            }

        }
        public List<SelectListItem> GetFontSizeOptions()
        {
            return Enumerable.Range(5, 32)
        .Select(i =>
        {
            int size = (i * 2);
            return new SelectListItem
            {
                Text = $"{size} px",
                Value = size.ToString()
            };
        })
        .ToList();
            //var list = new List<SelectListItem>();

            //for (int i = 10; i <= 72; i += 2)
            //{
            //    list.Add(new SelectListItem
            //    {
            //        Text = $"{i} px",
            //        Value = i.ToString()
            //    });
            //}

            //return list;

        }
        public List<SelectListItem> GetColorOptions()
        {
            return new List<SelectListItem>
            {
                new SelectListItem { Text = "Black", Value = "Black" },
                new SelectListItem { Text = "Red", Value = "Red" },
                new SelectListItem { Text = "Blue", Value = "Blue" },
                new SelectListItem { Text = "Green", Value = "Green" },
            };
        }
        public List<SelectListItem> GetAlignmentOptions()
        {
            return new List<SelectListItem>
            {
                new SelectListItem { Text = "Left", Value = "Left" },
                new SelectListItem { Text = "Center", Value = "Center" },
                new SelectListItem { Text = "Right", Value = "Right" }
            };
        }
        public List<SelectListItem> GetPositionOptions()
        {
            return new List<SelectListItem>
            {
                new SelectListItem { Text = "Top", Value = "Top" },
                new SelectListItem { Text = "Middle", Value = "Middle" },
                new SelectListItem { Text = "Bottom", Value = "Bottom" }
            };
        }
    }
}