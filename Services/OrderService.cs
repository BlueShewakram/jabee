using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using JollibeeApp.Models;

namespace JollibeeApp.Services
{
    public interface IOrderService
    {
        Task<Order> CheckoutAsync(string name, string phone, string address);
        void StartTrackingOrder(string orderId, Action<Order> onOrderUpdated);
        void StopTrackingOrder(string orderId);
        Task UpdateStatusAsync(string orderId, string status);
        void ListenToAvailableOrders(Action<List<Order>> onOrdersUpdated);
        void StopListeningToAvailableOrders();
        Task<bool> AcceptOrderAsync(string orderId, string riderId, string riderName);
        Task<List<Order>> GetOrderHistoryAsync(string userId, string role);
    }

    public class OrderService : IOrderService
    {
        private readonly IFirebaseDatabaseService _dbService;
        private readonly IFirebaseAuthService _authService;
        private readonly ICartService _cartService;

        public OrderService(IFirebaseDatabaseService dbService, IFirebaseAuthService authService, ICartService cartService)
        {
            _dbService = dbService;
            _authService = authService;
            _cartService = cartService;
        }

        public async Task<Order> CheckoutAsync(string name, string phone, string address)
        {
            var currentUser = _authService.CurrentUser;
            if (currentUser == null) throw new Exception("User not authenticated.");

            if (_cartService.Items.Count == 0) throw new Exception("Cart is empty.");

            var order = new Order
            {
                Id = $"order_{Guid.NewGuid().ToString("N").Substring(0, 8)}",
                CustomerId = currentUser.Uid,
                CustomerName = name,
                CustomerPhone = phone,
                DeliveryAddress = address,
                Items = _cartService.Items.ToList(),
                TotalPrice = _cartService.TotalPrice,
                DeliveryFee = _cartService.DeliveryFee,
                Status = DeliveryStatus.Waiting,
                CreatedAt = DateTime.UtcNow.ToString("o")
            };

            await _dbService.PlaceOrderAsync(order);
            _cartService.ClearCart();
            return order;
        }

        public void StartTrackingOrder(string orderId, Action<Order> onOrderUpdated)
        {
            _dbService.ListenToOrder(orderId, onOrderUpdated);
        }

        public void StopTrackingOrder(string orderId)
        {
            _dbService.StopListeningToOrder(orderId);
        }

        public async Task UpdateStatusAsync(string orderId, string status)
        {
            await _dbService.UpdateOrderStatusAsync(orderId, status);
        }

        public void ListenToAvailableOrders(Action<List<Order>> onOrdersUpdated)
        {
            _dbService.ListenToAvailableOrders(onOrdersUpdated);
        }

        public void StopListeningToAvailableOrders()
        {
            _dbService.StopListeningToAvailableOrders();
        }

        public async Task<bool> AcceptOrderAsync(string orderId, string riderId, string riderName)
        {
            return await _dbService.AcceptOrderAsync(orderId, riderId, riderName);
        }

        public async Task<List<Order>> GetOrderHistoryAsync(string userId, string role)
        {
            return await _dbService.GetOrderHistoryAsync(userId, role);
        }
    }
}
