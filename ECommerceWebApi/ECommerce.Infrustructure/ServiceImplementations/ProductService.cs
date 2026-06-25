using AutoMapper;
using Microsoft.Extensions.Logging;
using ECommerce.Application.DTOs.Product;
using ECommerce.Application.DTOs;
using ECommerce.Application.Common;

namespace ECommerce.Infrustructure.ServiceImplementations
{
    public class ProductService : IProductService
    {
        private readonly IMapper _mapper;
        private readonly IUnitOfWork _unitOfWork;
        private readonly IImageService _imageService;
        private readonly ILogger<ProductService> _logger;


        public ProductService(IMapper mapper, IUnitOfWork unitOfWork, IImageService imageService, ILogger<ProductService> logger)
        {
            _mapper = mapper;
            _unitOfWork = unitOfWork;
            _imageService = imageService;
            _logger = logger;
        }

        public async Task<IEnumerable<ProductDto>> GetAllAsync()
        { 
            var products = await _unitOfWork.Products.GetAllAsync();

            return _mapper.Map<IEnumerable<ProductDto>>(products);
        }

        public async Task<IEnumerable<ProductDto>> GetAllWithCategoryAsync(PaginationFilteringSortingProductQueryParameters query)
        {
            _logger.LogInformation("Fetching Products - Page: {Page}, Size: {Size}", query.PageNumber, query.PageSize);

            var products = await _unitOfWork.Products.GetAllWithCategoryAsync(query);

            return _mapper.Map<IEnumerable<ProductDto>>(products);
        }

        public async Task<ProductDto> GetByIdAsync(Guid id)
        {

            var matchingProduct = await _unitOfWork.Products.GetByIdAsync(id)
                ?? throw new NotFoundException("Product", id);

            return _mapper.Map<ProductDto>(matchingProduct);
        }

        public async Task<ProductDto> GetByIdWithCategoryAsync(Guid id)
        {
            _logger.LogInformation("Retrieving product with Id: {ProductId}", id);

            var matchingProduct = await _unitOfWork.Products.GetByIdWithCategoryAsync(id)
                ?? throw new NotFoundException("Product", id);

            return _mapper.Map<ProductDto>(matchingProduct);
        }

        public async Task<ProductDto> AddAsync(CreateProductDto createProductDto, FileUploadDto? imageFile)
        {
            _logger.LogInformation("Creating product: {ProductName}", createProductDto.Name);

            // 🔥 check إن الـ category موجودة
            var category = await _unitOfWork.Categories.GetByIdAsync(createProductDto.CategoryId)
                ?? throw new NotFoundException("Category", createProductDto.CategoryId);

            var product = _mapper.Map<Product>(createProductDto);

            if (imageFile != null)
            {
                product.Image = await _imageService.UploadProductImageAsync(
                    imageFile,
                    new[] { ".jpg", ".png", ".jpeg" });
            }

            await _unitOfWork.Products.AddAsync(product);
            await _unitOfWork.SaveAsync();

            _logger.LogInformation("Product created successfully with Id: {ProductId}", product.Id);

            return _mapper.Map<ProductDto>(product);
        }

        public async Task<ProductDto> UpdateAsync(Guid id, UpdateProductDto updateProductDto, FileUploadDto? imageFile)
        {
            _logger.LogInformation("Updating product with Id: {ProductId}", id);

            var existingProduct = await _unitOfWork.Products.GetByIdAsync(id)
                ?? throw new NotFoundException("Product", id);

            if (imageFile != null)
            {
                if (!string.IsNullOrEmpty(existingProduct.Image))
                {
                    var oldFileName = Path.GetFileName(existingProduct.Image);
                    try
                    {
                        _imageService.DeleteFile(oldFileName);
                    }
                    catch(Exception ex)
                    {
                        _logger.LogWarning(ex, "Failed To Delete Old Image.");
                    }
                }

                existingProduct.Image = await _imageService.UploadProductImageAsync(
                    imageFile,
                    new[] { ".jpg", ".png", ".jpeg" });
            }

            _mapper.Map(updateProductDto, existingProduct);

            await _unitOfWork.SaveAsync();

            _logger.LogInformation("Product updated successfully with Id: {ProductId}", id);

            return _mapper.Map<ProductDto>(existingProduct);

        }

        public async Task DeleteAsync(Guid id)
        {
            _logger.LogInformation("Deleting product with Id: {ProductId}", id);

            var product = await _unitOfWork.Products.GetByIdAsync(id)
                ?? throw new NotFoundException("Product", id);

            // 🔥 لو already deleted
            if (product.IsDeleted)
                return;

            // 🔥 delete image safely
            if (!string.IsNullOrEmpty(product.Image))
            {
                var fileName = Path.GetFileName(product.Image);

                try
                {
                    _imageService.DeleteFile(fileName);
                }
                catch (Exception ex)
                {
                    _logger.LogWarning(ex, "Failed to delete image for product {ProductId}", id);
                }
            }

            // 🔥 soft delete
            product.IsDeleted = true;

            await _unitOfWork.SaveAsync();

            _logger.LogInformation("Product soft deleted successfully with Id: {ProductId}", id);
        }


    }
}
