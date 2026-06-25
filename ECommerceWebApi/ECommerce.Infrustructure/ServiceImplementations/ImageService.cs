using Microsoft.AspNetCore.Hosting;
using ECommerce.Application.DTOs;

namespace ECommerce.Infrustructure.ServiceImplementations
{
    public class ImageService : IImageService
    {
        private readonly IWebHostEnvironment _env;
        public ImageService(IWebHostEnvironment env)
        {
            _env = env;
        }

        public async Task<string?> UploadProductImageAsync(FileUploadDto file, string[] allowedExtensions)
        {
            var ext = Path.GetExtension(file.FileName).ToLower();

            if (!allowedExtensions.Contains(ext))
                throw new BadRequestException("Invalid file extension");

            var folder = Path.Combine(_env.WebRootPath, "images", "products"); 

            Directory.CreateDirectory(folder);

            var fileName = $"{Guid.NewGuid()}{ext}";

            var path = Path.Combine(folder, fileName);

            using var fileStream = new FileStream(path, FileMode.Create);

            await file.Content.CopyToAsync(fileStream);

            return $"/images/products/{fileName}";

        }
        public void DeleteFile(string fileNameWithExtension)
        {
            var path = Path.Combine(
             _env.WebRootPath,
             "images/products",
             fileNameWithExtension);

            if (File.Exists(path))
                File.Delete(path);
        }

        
    }
}
