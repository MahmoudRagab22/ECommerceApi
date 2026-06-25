using Microsoft.EntityFrameworkCore.Storage;

namespace ECommerce.Application.RepositoryInterfaces
{
    public interface IUnitOfWork
    {
        ICategoryRepository Categories { get; }
        IProductRepository Products { get; }

        ICartRepository Carts { get; }
        ICartItemRepository CartItems { get; }

        IOrderRepository Orders { get; }
        IOrderItemRepository OrderItems { get; }

        IPaymentRepository Payments { get; }
        IShipmentRepository Shipments { get; }

        Task<int> SaveAsync();
        Task<IDbContextTransaction> BeginTransactionAsync();

    }
}
