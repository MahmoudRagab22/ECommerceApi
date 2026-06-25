using ECommerce.Application.Enums;

namespace ECommerce.Application.DTOs.Product
{
    public sealed class ProductQueryRequest
    {
        public int PageNumber { get; set; } = 1;
        public int PageSize { get; set; } = 10;
        public ProductFilterOn? FilterOn { get; set; }
        public string? FilterQuery { get; set; }
        public ProductSortBy? SortBy { get; set; }
        public SortDirection Direction { get; set; } = SortDirection.Asc;
    }
}
