using Ecommerce.BLL.Interfaces;
using Ecommerce.DAL.Entities;
using Ecommerce.DAL.Interfaces;
using Ecommerce.DAL.Specification.OrderSpec;

public class OrderService : IOrderService
{
    private readonly IUnitOfWork _unitOfWork;

    public OrderService(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    // CREATE ORDER ----------------------------------------------------
    public async Task<Order> CreateOrderAsync(int customerId, List<OrderItem> orderItems)
    {
        if (orderItems == null || !orderItems.Any())
            throw new ArgumentException("Order must contain at least one order item.");

        var order = new Order
        {
            AppUserId = customerId,
            OrderDate = DateTime.UtcNow,
            OrderItems = orderItems,
            TotalPrice = orderItems.Sum(i => i.UnitPrice * i.Quantity)
        };

        await _unitOfWork.Repository<Order>().AddAsync(order);
        await _unitOfWork.CompleteAsync();

        return order;
    }

    // GET ORDER BY ID -------------------------------------------------
    public async Task<Order?> GetOrderByIdAsync(int orderId)
    {
        var spec = new OrderSpecification(orderId);
        return await _unitOfWork.Repository<Order>().GetEntityWithSpecAsync(spec);
    }

    // GET ALL ORDERS FOR USER -----------------------------------------
    public async Task<IReadOnlyList<Order>> GetOrdersForUserAsync(int? customerId)
    {
        var spec = new OrderSpecification(customerId);
        return await _unitOfWork.Repository<Order>().GetAllWithSpecAsync(spec);
    }

    // GET ORDER FOR USER (ID + USER ID) -------------------------------
    public async Task<Order?> GetOrderByIdForUserAsync(int userId, int orderId)
    {
        var spec = new OrderSpecification(orderId, userId);
        return await _unitOfWork.Repository<Order>().GetEntityWithSpecAsync(spec);
    }
}
