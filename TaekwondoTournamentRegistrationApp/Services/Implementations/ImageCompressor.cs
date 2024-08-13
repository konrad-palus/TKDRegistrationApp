using SixLabors.ImageSharp;
using SixLabors.ImageSharp.Formats;
using SixLabors.ImageSharp.Formats.Gif;
using SixLabors.ImageSharp.Formats.Jpeg;
using SixLabors.ImageSharp.Formats.Png;
using SixLabors.ImageSharp.Processing;
using System.Text.RegularExpressions;

namespace TaekwondoTournamentRegistrationApp.Services.Implementations
{
    public static class ImageCompressor
    {
        public static IImageEncoder GetEncoder(string extension)
        {
            IImageEncoder encoder = null;

            extension = extension.Replace(".", "");

            var isSupported = Regex.IsMatch(extension, "gif|png|jpe?g", RegexOptions.IgnoreCase);

            if (isSupported)
            {
                switch (extension)
                {
                    case "png":
                        encoder = new PngEncoder();
                        break;
                    case "jpg":
                    case "jpeg":
                        encoder = new JpegEncoder();
                        break;
                    case "gif":
                        encoder = new GifEncoder();
                        break;
                }
                return encoder;
            }
            return null;
        }

        public static void CompressAndSaveImage(Stream inputStream, string outputPath, string extension)
        {
            const int maxWidth = 600;

            using var image = Image.Load(inputStream);

            if (image.Width > maxWidth)
            {
                var divisor = image.Width / maxWidth;
                var height = Convert.ToInt32(Math.Round((decimal)(image.Height / divisor)));
                image.Mutate(x => x.Resize((int)maxWidth, height));
            }

            var encoder = GetEncoder(extension);

            if (encoder != null)
            {
                using var output = new MemoryStream();

                image.Save(output, encoder);
                output.Position = 0;

                using var fileStream = new FileStream(outputPath, FileMode.Create);

                output.CopyTo(fileStream);
            }
        }
    }
}