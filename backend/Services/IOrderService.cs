using ShoppingMartAPI.Models;
using ShoppingMartAPI.Models.DTOs;

namespace ShoppingMartAPI.Services
{
    public interface IOrderService
    {
        Task<Order?> CreateOrderAsync(int userId, OrderCreateDto orderDto);
        Task<IEnumerable<OrderDto>> GetUserOrdersAsync(int userId);
        Task<OrderDto?> GetOrderByIdAsync(int orderId, int userId);
    }
}
