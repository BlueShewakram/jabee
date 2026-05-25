using System;
using System.Collections.ObjectModel;
using System.Threading.Tasks;
using JollibeeApp.Models;
using JollibeeApp.Services;
using CommunityToolkit.Mvvm.Input;
using CommunityToolkit.Mvvm.ComponentModel;
using Microsoft.Maui.Controls;
using JollibeeApp.Views;

namespace JollibeeApp.ViewModels
{
    public partial class OrderHistoryViewModel : BaseViewModel
    {
        private readonly IOrderService _orderService;
        private readonly IFirebaseAuthService _authService;

        public ObservableCollection<Order> Orders { get; } = new();

        public OrderHistoryViewModel(IOrderService orderService, IFirebaseAuthService authService)
        {
            _orderService = orderService;
            _authService = authService;
            Title = "Order History";
        }

        public async Task LoadOrdersAsync()
        {
            if (IsBusy) return;
            IsBusy = true;
            ErrorMessage = string.Empty;

            try
            {
                Orders.Clear();
                var user = _authService.CurrentUser;
                if (user != null)
                {
                    var list = await _orderService.GetOrderHistoryAsync(user.Uid, user.Role);
                    foreach (var order in list)
                    {
                        Orders.Add(order);
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorMessage = "Failed to load history: " + ex.Message;
            }
            finally
            {
                IsBusy = false;
            }
        }

        [RelayCommand]
        private async Task RefreshOrdersAsync()
        {
            await LoadOrdersAsync();
        }

        [RelayCommand]
        private async Task GoToTrackingAsync(Order order)
        {
            if (order == null) return;
            await Shell.Current.GoToAsync($"{nameof(OrderTrackingPage)}?OrderId={order.Id}");
        }

        [RelayCommand]
        private async Task GoBackAsync()
        {
            await Shell.Current.GoToAsync("..");
        }
    }
}
