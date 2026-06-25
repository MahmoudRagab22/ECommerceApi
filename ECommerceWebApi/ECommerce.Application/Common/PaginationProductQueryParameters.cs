namespace ECommerce.Application.Common
{
    public class PaginationProductQueryParameters
    {
        private const int MaxPageSize = 50;
        private const int MinimumPageNumber = 1;

        private int _pageNumber = 1;

        private int _pageSize = 10;

        public int PageSize
        {
            get => _pageSize;
            set => _pageSize = value <= 0 ? 10 : value > MaxPageSize ? MaxPageSize : value;
        }

        public int PageNumber
        {
            get => _pageNumber;
            set => _pageNumber = value < MinimumPageNumber ? MinimumPageNumber : value;
        }

    }
}
