using System;
using System.Threading.Tasks;
using JollibeeApp.Services;
using JollibeeApp.Views;
using CommunityToolkit.Mvvm.Input;
using CommunityToolkit.Mvvm.ComponentModel;
using Microsoft.Maui.Controls;
using Firebase.Auth;

namespace JollibeeApp.ViewModels
{
    public partial class CheckoutViewModel : BaseViewModel
    {
        private readonly IOrderService _orderService;
        private readonly IFirebaseAuthService _authService;
        private readonly ICartService _cartService;
        private readonly INavigationService _navigationService;

        [ObservableProperty]
        private string _customerName = string.Empty;

        [ObservableProperty]
        private string _customerPhone = string.Empty;

        [ObservableProperty]
        private string _deliveryAddress = string.Empty;

        [ObservableProperty]
        private double _totalPrice;

        [ObservableProperty]
        private double _deliveryFee;

        [ObservableProperty]
        private double _grandTotal;

        public CheckoutViewModel(
            IOrderService orderService,
            IFirebaseAuthService authService,
            ICartService cartService,
            INavigationService navigationService)
        {
            _orderService = orderService;
            _authService = authService;
            _cartService = cartService;
            _navigationService = navigationService;

            Title = "Checkout";

            TotalPrice = _cartService.TotalPrice;
            DeliveryFee = _cartService.DeliveryFee;
            GrandTotal = _cartService.GrandTotal;
            CustomerName = _authService.CurrentUser?.Name ?? string.Empty;
        }

        [RelayCommand]
        private async Task PlaceOrderAsync()
        {
            if (IsBusy) return;

            ErrorMessage = string.Empty;

            if (string.IsNullOrWhiteSpace(CustomerName) || 
                string.IsNullOrWhiteSpace(CustomerPhone) || 
                string.IsNullOrWhiteSpace(DeliveryAddress))
            {
                ErrorMessage = "Please complete all delivery fields.";
                return;
            }

            IsBusy = true;

            try
            {
                var order = await _orderService.CheckoutAsync(CustomerName, CustomerPhone, DeliveryAddress);
                if (order != null)
                {
                    // Navigate to OrderTrackingPage with the order ID parameter
                    await Shell.Current.GoToAsync($"{nameof(OrderTrackingPage)}?OrderId={order.Id}");
                }
            }
            catch (FirebaseAuthException)
            {
                ErrorMessage = "Your session has expired. Please log in again and try your order.";
            }
            catch (Exception ex)
            {
                var msg = ex.Message.ToLowerInvariant();
                if (msg.Contains("permission denied"))
                    ErrorMessage = "Something went wrong while placing your order. Please try again in a moment.";
                else if (msg.Contains("not authenticated"))
                    ErrorMessage = "Please log in before placing an order.";
                else if (msg.Contains("cart is empty"))
                    ErrorMessage = "Your cart is empty. Add items before checking out.";
                else
                    ErrorMessage = "We couldn't complete your order right now. Please try again in a moment.";
            }
            finally
            {
                IsBusy = false;
            }
        }

        [RelayCommand]
        private async Task GoBackAsync()
        {
            await _navigationService.GoBackAsync();
        }
    }
}
