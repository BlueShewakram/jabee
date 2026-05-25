using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Threading.Tasks;
using JollibeeApp.Models;
using JollibeeApp.Services;
using JollibeeApp.Views;
using CommunityToolkit.Mvvm.Input;
using CommunityToolkit.Mvvm.ComponentModel;
using Microsoft.Maui.Controls;

namespace JollibeeApp.ViewModels
{
    public partial class RiderDashboardViewModel : BaseViewModel
    {
        private readonly IOrderService _orderService;
        private readonly IFirebaseAuthService _authService;
        private readonly INavigationService _navigationService;

        [ObservableProperty]
        private string _riderName = "Rider Bee";

        [ObservableProperty]
        private bool _hasAvailableOrders;

        [ObservableProperty]
        private Order? _activeOrder;

        [ObservableProperty]
        private bool _hasActiveOrder;

        public ObservableCollection<Order> AvailableOrders { get; } = new();

        public RiderDashboardViewModel(
            IOrderService orderService,
            IFirebaseAuthService authService,
            INavigationService navigationService)
        {
            _orderService = orderService;
            _authService = authService;
            _navigationService = navigationService;
            Title = "Rider Dashboard";
        }

        public void Initialize()
        {
            RiderName = _authService.CurrentUser?.Name ?? "Rider Bee";
            _orderService.ListenToAvailableOrders(OnAvailableOrdersUpdated);
            
            // Check for active orders assigned to this rider
            MainThread.BeginInvokeOnMainThread(async () => await CheckActiveOrderAsync());
        }

        private async Task CheckActiveOrderAsync()
        {
            var rider = _authService.CurrentUser;
            if (rider == null) return;

            try
            {
                var orders = await _orderService.GetOrderHistoryAsync(rider.Uid, "rider");
                var active = orders.FirstOrDefault(o => o.Status != DeliveryStatus.Delivered);
                
                ActiveOrder = active;
                HasActiveOrder = active != null;
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error checking active order: {ex.Message}");
                ActiveOrder = null;
                HasActiveOrder = false;
            }
        }

        private void OnAvailableOrdersUpdated(List<Order> orders)
        {
            MainThread.BeginInvokeOnMainThread(() =>
            {
                var orderIds = new HashSet<string>(orders.Select(o => o.Id));
                for (int i = AvailableOrders.Count - 1; i >= 0; i--)
                {
                    if (!orderIds.Contains(AvailableOrders[i].Id))
                        AvailableOrders.RemoveAt(i);
                }
                foreach (var ord in orders)
                {
                    var existing = AvailableOrders.FirstOrDefault(o => o.Id == ord.Id);
                    if (existing != null)
                    {
                        var index = AvailableOrders.IndexOf(existing);
                        AvailableOrders[index] = ord;
                    }
                    else
                    {
                        AvailableOrders.Add(ord);
                    }
                }
                HasAvailableOrders = AvailableOrders.Count > 0;
            });
        }

        [RelayCommand]
        private async Task AcceptOrderAsync(Order order)
        {
            if (order == null || IsBusy) return;

            if (HasActiveOrder)
            {
                await Shell.Current.DisplayAlert("Active Order In Progress", "Please complete your current delivery before accepting another one.", "OK");
                return;
            }

            IsBusy = true;
            ErrorMessage = string.Empty;

            try
            {
                var rider = _authService.CurrentUser;
                if (rider == null) throw new Exception("Rider session not active.");

                bool success = await _orderService.AcceptOrderAsync(order.Id, rider.Uid, rider.Name);
                if (success)
                {
                    Cleanup();
                    // Go to ActiveDeliveryPage with Order ID parameter
                    await Shell.Current.GoToAsync($"{nameof(ActiveDeliveryPage)}?OrderId={order.Id}");
                }
                else
                {
                    ErrorMessage = "This order is no longer waiting or has been taken by another rider.";
                }
            }
            catch (Exception ex)
            {
                ErrorMessage = "Failed to accept order: " + ex.Message;
            }
            finally
            {
                IsBusy = false;
            }
        }

        [RelayCommand]
        private async Task GoToActiveDeliveryAsync()
        {
            if (ActiveOrder == null) return;
            Cleanup();
            await Shell.Current.GoToAsync($"{nameof(ActiveDeliveryPage)}?OrderId={ActiveOrder.Id}");
        }

        [RelayCommand]
        private async Task GoToProfileAsync()
        {
            await _navigationService.NavigateToAsync(nameof(RiderProfilePage));
        }

        [RelayCommand]
        private async Task LogoutAsync()
        {
            bool confirm = await Shell.Current.DisplayAlert("Sign Out", "Are you sure you want to sign out?", "Sign Out", "Cancel");
            if (!confirm) return;

            Cleanup();
            _authService.Logout();
            await Shell.Current.GoToAsync($"///{nameof(LoginPage)}");
        }

        public void Cleanup()
        {
            _orderService.StopListeningToAvailableOrders();
        }
    }
}
