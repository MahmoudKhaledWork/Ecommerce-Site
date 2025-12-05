using Ecommerce.DAL.Entities;

namespace Ecommerce.BLL.Interfaces
{
    public interface IOrderService
    {
        Task<Order?> GetOrderByIdAsync(int orderId);
        Task<IReadOnlyList<Order>> GetOrdersForUserAsync(int? customerId);
        Task<Order?> GetOrderByIdForUserAsync(int userId, int orderId);
        public Task<Order> CreateOrderAsync(int CustomerId, List<OrderItem> orderItems);
    }
}
