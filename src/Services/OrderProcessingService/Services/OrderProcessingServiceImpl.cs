using MutualFundOrderManagement.Common.Models;
using MutualFundOrderManagement.Common.Infrastructure;
using System.Collections.Concurrent;

namespace OrderProcessingService.Services
{
    /// <summary>
    /// Order processing service implementing bulk head pattern
    /// Isolated from other services to prevent cascading failures
    /// </summary>
    public interface IOrderProcessingService
    {
        Task<Order> CreateOrderAsync(CreateOrderRequest request);
        Task<Order> GetOrderAsync(Guid orderId);
        Task<IEnumerable<Order>> GetOrdersAsync(string clientId);
        Task<Order> UpdateOrderStatusAsync(Guid orderId, OrderStatus status, string? reason = null);
        Task<bool> CancelOrderAsync(Guid orderId);
    }

    public class OrderProcessingServiceImpl : IOrderProcessingService
    {
        private readonly BulkHeadExecutor _bulkHeadExecutor;
        private readonly CircuitBreaker _circuitBreaker;
        private readonly ConcurrentDictionary<Guid, Order> _orders;
        private readonly ILogger<OrderProcessingServiceImpl> _logger;

        public OrderProcessingServiceImpl(ILogger<OrderProcessingServiceImpl> logger)
        {
            _logger = logger;
            _bulkHeadExecutor = new BulkHeadExecutor(
                MutualFundOrderManagement.Common.Constants.OrderProcessingServiceName,
                MutualFundOrderManagement.Common.Constants.BulkHeadSettings.OrderProcessingMaxConcurrency);
            _circuitBreaker = new CircuitBreaker(failureThreshold: 5, timeout: TimeSpan.FromMinutes(1));
            _orders = new ConcurrentDictionary<Guid, Order>();
        }

        public async Task<Order> CreateOrderAsync(CreateOrderRequest request)
        {
            return await _bulkHeadExecutor.ExecuteAsync(async () =>
            {
                return await _circuitBreaker.ExecuteAsync(async () =>
                {
                    _logger.LogInformation("Creating order for client {ClientId}", request.ClientId);

                    var order = new Order
                    {
                        Id = Guid.NewGuid(),
                        ClientId = request.ClientId,
                        FundSymbol = request.FundSymbol,
                        OrderType = request.OrderType,
                        Amount = request.Amount,
                        Shares = request.Shares,
                        Status = OrderStatus.Pending,
                        CreatedAt = DateTime.UtcNow,
                        CreatedBy = request.CreatedBy
                    };

                    // Simulate order validation
                    await Task.Delay(100);

                    if (await ValidateOrderAsync(order))
                    {
                        order.Status = OrderStatus.Validated;
                        _orders.TryAdd(order.Id, order);
                        
                        _logger.LogInformation("Order {OrderId} validated successfully", order.Id);
                        return order;
                    }
                    else
                    {
                        order.Status = OrderStatus.Rejected;
                        order.RejectReason = "Order validation failed";
                        _orders.TryAdd(order.Id, order);
                        
                        _logger.LogWarning("Order {OrderId} rejected during validation", order.Id);
                        return order;
                    }
                });
            });
        }

        public async Task<Order> GetOrderAsync(Guid orderId)
        {
            return await _bulkHeadExecutor.ExecuteAsync(async () =>
            {
                await Task.Delay(10); // Simulate database lookup
                
                if (_orders.TryGetValue(orderId, out var order))
                {
                    return order;
                }
                
                throw new KeyNotFoundException($"Order {orderId} not found");
            });
        }

        public async Task<IEnumerable<Order>> GetOrdersAsync(string clientId)
        {
            return await _bulkHeadExecutor.ExecuteAsync(async () =>
            {
                await Task.Delay(50); // Simulate database query
                
                return _orders.Values.Where(o => o.ClientId == clientId).ToList();
            });
        }

        public async Task<Order> UpdateOrderStatusAsync(Guid orderId, OrderStatus status, string? reason = null)
        {
            return await _bulkHeadExecutor.ExecuteAsync(async () =>
            {
                if (_orders.TryGetValue(orderId, out var order))
                {
                    order.Status = status;
                    if (status == OrderStatus.Rejected && !string.IsNullOrEmpty(reason))
                    {
                        order.RejectReason = reason;
                    }
                    if (status == OrderStatus.Executed)
                    {
                        order.ExecutedAt = DateTime.UtcNow;
                    }
                    
                    _logger.LogInformation("Order {OrderId} status updated to {Status}", orderId, status);
                    await Task.Delay(20); // Simulate database update
                    
                    return order;
                }
                
                throw new KeyNotFoundException($"Order {orderId} not found");
            });
        }

        public async Task<bool> CancelOrderAsync(Guid orderId)
        {
            return await _bulkHeadExecutor.ExecuteAsync(async () =>
            {
                if (_orders.TryGetValue(orderId, out var order))
                {
                    if (order.Status == OrderStatus.Pending || order.Status == OrderStatus.Validated)
                    {
                        order.Status = OrderStatus.Cancelled;
                        _logger.LogInformation("Order {OrderId} cancelled", orderId);
                        await Task.Delay(20); // Simulate database update
                        return true;
                    }
                    
                    _logger.LogWarning("Cannot cancel order {OrderId} with status {Status}", orderId, order.Status);
                    return false;
                }
                
                throw new KeyNotFoundException($"Order {orderId} not found");
            });
        }

        private async Task<bool> ValidateOrderAsync(Order order)
        {
            // Simulate complex validation logic
            await Task.Delay(50);
            
            // Basic validation rules
            if (order.Amount <= 0 && (order.Shares == null || order.Shares <= 0))
                return false;
            
            if (string.IsNullOrEmpty(order.ClientId) || string.IsNullOrEmpty(order.FundSymbol))
                return false;
            
            // Additional business rules can be added here
            return true;
        }
    }

    public class CreateOrderRequest
    {
        public string ClientId { get; set; } = string.Empty;
        public string FundSymbol { get; set; } = string.Empty;
        public OrderType OrderType { get; set; }
        public decimal Amount { get; set; }
        public decimal? Shares { get; set; }
        public string CreatedBy { get; set; } = string.Empty;
    }
}