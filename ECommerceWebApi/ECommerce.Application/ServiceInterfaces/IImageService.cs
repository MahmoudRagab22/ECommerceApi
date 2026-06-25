using ECommerce.Application.DTOs;

namespace ECommerce.Application.ServiceInterfaces
{
    public interface IImageService
    {
        Task<string?> UploadProductImageAsync(FileUploadDto file, string[] allowedExtensions);
        void DeleteFile(string fileNameWithExtension);
    }
}
