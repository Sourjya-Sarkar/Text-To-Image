using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.Drawing.Text;
using Text_To_Image.Interface;
using Text_To_Image.Models;

namespace Text_To_Image.Services
{
    public class GeneratedImageService : IGeneratedImageService
    {
        //int count = 0;
        public string GeneratedImage(ImageViewModel model)
        {
            byte[] bytes = null;
            //count++;
            using (Graphics screenGraphics = Graphics.FromHwnd(IntPtr.Zero))
            using (Font font = new Font(model.Font, model.Size))
            {
                SizeF size = screenGraphics.MeasureString(model.Text, font);

                int width = (int)Math.Max(600, Math.Ceiling(size.Width));
                int height = (int)Math.Max(300, Math.Ceiling(size.Height));

                using (var stream = new MemoryStream())
                {
                    using (Bitmap bitmap = new Bitmap(width, height, PixelFormat.Format32bppArgb))
                    {
                        using (Graphics graphics = Graphics.FromImage(bitmap))
                        {
                            graphics.Clear(Color.White);
                            graphics.SmoothingMode = SmoothingMode.AntiAlias;
                            graphics.TextRenderingHint = TextRenderingHint.AntiAlias;

                            RectangleF rect = new RectangleF(0, 0, width, height);

                            using (StringFormat format = new StringFormat())
                            {
                                format.Alignment = GetAlignment(model.Alignment);
                                format.LineAlignment = GetPosition(model.Position);

                                graphics.DrawString(model.Text, font,
                                    new SolidBrush(Color.FromName(model.Color)), rect, format);
                            }

                            bitmap.Save(stream, ImageFormat.Png);

                        }
                    }
                    bytes = stream.ToArray();
                }
            }

            return $"data:image/png;base64,{Convert.ToBase64String(bytes)}";
        }
        private StringAlignment GetAlignment(string align)
        {
            switch (align)
            {
                case "Left":
                    return StringAlignment.Near;

                case "Right":
                    return StringAlignment.Far;

                default:
                    return StringAlignment.Center;
            }
        }
        private StringAlignment GetPosition(string pos)
        {
            switch (pos)
            {
                case "Top":
                    return StringAlignment.Near;

                case "Bottom":
                    return StringAlignment.Far;

                default:
                    return StringAlignment.Center;
            }
        }
    }
}
