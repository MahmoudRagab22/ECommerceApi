using ECommerce.Application.Enums;

namespace ECommerce.Application.Common
{
    public class PaginationFilteringSortingProductQueryParameters : PaginationProductQueryParameters
    {
        //Filtering
        public ProductFilterOn? FilterOn { get; set; }
        public string? FilterQuery { get; set; }

        //Sorting
        public ProductSortBy? SortBy { get; set; }
        public SortDirection Direction { get; set; } = SortDirection.Asc;
    }
}
