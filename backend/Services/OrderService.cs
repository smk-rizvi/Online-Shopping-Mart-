using Microsoft.EntityFrameworkCore;
using ShoppingMartAPI.Data;
using ShoppingMartAPI.Models;
using ShoppingMartAPI.Models.DTOs;

namespace ShoppingMartAPI.Services
{
    public class OrderService : IOrderService
    {
        private readonly ShoppingMartDbContext _context;
        private readonly ILogger<OrderService> _logger;

        public OrderService(ShoppingMartDbContext context, ILogger<OrderService> logger)
        {
            _context = context;
            _logger = logger;
        }

        public async Task<Order?> CreateOrderAsync(int userId, OrderCreateDto orderDto)
        {
            try
            {
                if (!orderDto.Items.Any())
                {
                    _logger.LogWarning("User {UserId} attempted to create order with no items", userId);
                    return null;
                }

                // Calculate order total
                decimal orderTotal = orderDto.Items.Sum(item => item.Price * item.Quantity);

                // Create the order
                var order = new Order
                {
                    UserId = userId,
                    OrderTotal = orderTotal,
                    Status = "Pending",
                    ShippingAddress = $"{orderDto.FullName}, {orderDto.ShippingAddress}",
                    Timestamp = DateTime.UtcNow
                };

                _context.Orders.Add(order);
                await _context.SaveChangesAsync();

                // Create order items
                foreach (var item in orderDto.Items)
                {
                    var orderItem = new OrderItem
                    {
                        OrderId = order.Id,
                        ProductId = item.ProductId,
                        Quantity = item.Quantity,
                        Price = item.Price,
                        CreatedAt = DateTime.UtcNow
                    };

                    _context.OrderItems.Add(orderItem);

                    // Update product stock
                    var product = await _context.Products.FindAsync(item.ProductId);
                    if (product != null)
                    {
                        product.Stock -= item.Quantity;
                    }
                }

                await _context.SaveChangesAsync();

                _logger.LogInformation("Order {OrderId} created successfully for user {UserId}", order.Id, userId);

                return order;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creating order for user {UserId}", userId);
                throw;
            }
        }

        public async Task<IEnumerable<OrderDto>> GetUserOrdersAsync(int userId)
        {
            var orders = await _context.Orders
                .Include(o => o.OrderItems)
                    .ThenInclude(oi => oi.Product)
                .Where(o => o.UserId == userId)
                .OrderByDescending(o => o.Timestamp)
                .ToListAsync();

            return orders.Select(o => new OrderDto
            {
                Id = o.Id,
                UserId = o.UserId,
                OrderTotal = o.OrderTotal,
                Status = o.Status,
                ShippingAddress = o.ShippingAddress,
                Timestamp = o.Timestamp,
                OrderItems = o.OrderItems.Select(oi => new OrderItemDto
                {
                    Id = oi.Id,
                    ProductId = oi.ProductId,
                    ProductName = oi.Product.Name,
                    Quantity = oi.Quantity,
                    Price = oi.Price,
                    Total = oi.Price * oi.Quantity
                }).ToList()
            });
        }

        public async Task<OrderDto?> GetOrderByIdAsync(int orderId, int userId)
        {
            var order = await _context.Orders
                .Include(o => o.OrderItems)
                    .ThenInclude(oi => oi.Product)
                .FirstOrDefaultAsync(o => o.Id == orderId && o.UserId == userId);

            if (order == null)
                return null;

            return new OrderDto
            {
                Id = order.Id,
                UserId = order.UserId,
                OrderTotal = order.OrderTotal,
                Status = order.Status,
                ShippingAddress = order.ShippingAddress,
                Timestamp = order.Timestamp,
                OrderItems = order.OrderItems.Select(oi => new OrderItemDto
                {
                    Id = oi.Id,
                    ProductId = oi.ProductId,
                    ProductName = oi.Product.Name,
                    Quantity = oi.Quantity,
                    Price = oi.Price,
                    Total = oi.Price * oi.Quantity
                }).ToList()
            };
        }
    }
}
