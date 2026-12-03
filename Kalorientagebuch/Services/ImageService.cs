using Kalorientagebuch.Interfaces;
using Microsoft.AspNetCore.Mvc.ModelBinding.Binders;
using SixLabors.ImageSharp;
using SixLabors.ImageSharp.Formats.Jpeg;
using SixLabors.ImageSharp.PixelFormats;
using SixLabors.ImageSharp.Processing;

namespace Kalorientagebuch.Services
{
    public class ImageService : IImageService
    {

        const int maxDimension = 800;

        public byte[] ResizeUserPicture(IFormFile pictureFile)
        {
            var image = Image.Load(pictureFile.OpenReadStream());

            image.Mutate(x =>
            {
                x.AutoOrient();
                if (image.Width > maxDimension || image.Height > maxDimension)
                {
                    x.Resize(new ResizeOptions
                    {
                        Size = new Size(maxDimension, maxDimension),
                        Mode = ResizeMode.Max // behält das Seitenverhältnis bei
                    });
                }
            });

            image.Metadata.ExifProfile = null; // entfernt z. B. GPS-Daten aus Handyfotos

            using var outputStream = new MemoryStream();
            image.SaveAsJpeg(outputStream, new JpegEncoder { Quality = 80 });
            return outputStream.ToArray();
        }
    }
}
