namespace ECommerce.Application.DTOs
{
    public class FileUploadDto
    {
        public Stream Content { get; set; } = default!;
        public string FileName { get; set; } = string.Empty;
    }
}
