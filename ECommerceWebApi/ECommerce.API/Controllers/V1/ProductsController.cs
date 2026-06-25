using Asp.Versioning;
using ECommerce.Application.Common;
using ECommerce.Application.DTOs.Product;

namespace ECommerce.Api.Controllers.V1
{
    [ApiController]
    [ApiVersion("1.0")]
    [ApiExplorerSettings(GroupName = "v1")]
    public class ProductsController : VersionControllerBase
    {
        private readonly IProductService _productService;
        public ProductsController(IProductService productService)
        {
            _productService = productService;
        }

        [MapToApiVersion("1.0")]
        [HttpGet]
        public async Task<IActionResult> GetAllAsync([FromQuery] ProductQueryRequest request)
        {
            var query = new PaginationFilteringSortingProductQueryParameters
            {
                PageNumber = request.PageNumber,
                PageSize = request.PageSize,
                FilterOn = request.FilterOn,
                FilterQuery = request.FilterQuery,
                SortBy = request.SortBy,
                Direction = request.Direction
            };

            var products = await _productService.GetAllWithCategoryAsync(query);

            return Ok(products);
        }

        [MapToApiVersion("1.0")]
        [HttpGet("{id:guid}",Name ="GetProductById")]
        public async Task<IActionResult> GetByIdAsync(Guid id)
        {
            var product = await _productService.GetByIdWithCategoryAsync(id);

            return Ok(product);
        }

        [MapToApiVersion("1.0")]
        [Authorize(Roles = "Admin")]
        [HttpPost]
        public async Task<IActionResult> CreateAsync([FromForm] CreateProductDto request)
        {

            FileUploadDto? fileDto = request.Image is null
                ? null
                : new FileUploadDto
                {
                    FileName = request.Image.FileName,
                    Content = request.Image.OpenReadStream()
                };

            var createdProduct = await _productService.AddAsync(request, fileDto);

            return CreatedAtRoute("GetProductById", new { id = createdProduct.Id }, createdProduct);
        }

        [MapToApiVersion("1.0")]
        [Authorize(Roles = "Admin")]
        [HttpPut("{id:guid}")]
        public async Task<IActionResult> UpdateAsync(Guid id, [FromForm] UpdateProductDto request)
        {

            FileUploadDto? fileDto = request.Image is null
                ? null
                : new FileUploadDto
                {
                    FileName = request.Image.FileName,
                    Content = request.Image.OpenReadStream()
                };

            await _productService.UpdateAsync(id, request, fileDto);

            return NoContent();

        }

        [MapToApiVersion("1.0")]
        [Authorize(Roles = "Admin")]
        [HttpDelete("{id:guid}")]
        public async Task<IActionResult> DeleteAsync(Guid id)
        {

            await _productService.DeleteAsync(id);

            return NoContent();

        }
    }
}
