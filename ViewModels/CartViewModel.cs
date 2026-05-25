using System;
using System.Collections.ObjectModel;
using System.Linq;
using System.Threading.Tasks;
using JollibeeApp.Models;
using JollibeeApp.Services;
using JollibeeApp.Views;
using CommunityToolkit.Mvvm.Input;
using CommunityToolkit.Mvvm.ComponentModel;
using Microsoft.Maui.Controls;

namespace JollibeeApp.ViewModels
{
    public partial class CartViewModel : BaseViewModel
    {
        private readonly ICartService _cartService;
        private readonly INavigationService _navigationService;

        [ObservableProperty]
        private double _totalPrice;

        [ObservableProperty]
        private double _deliveryFee;

        [ObservableProperty]
        private double _grandTotal;

        [ObservableProperty]
        private bool _isEmpty;

        public ObservableCollection<CartItem> CartItems => _cartService.Items;

        public CartViewModel(ICartService cartService, INavigationService navigationService)
        {
            _cartService = cartService;
            _navigationService = navigationService;

            Title = "My Cart";

            _cartService.CartChanged += OnCartChanged;
            UpdateTotals();
        }

        private void OnCartChanged(object? sender, EventArgs e)
        {
            UpdateTotals();
        }

        private void UpdateTotals()
        {
            TotalPrice = _cartService.TotalPrice;
            DeliveryFee = _cartService.DeliveryFee;
            GrandTotal = _cartService.GrandTotal;
            IsEmpty = _cartService.Items.Count == 0;
        }

        [RelayCommand]
        private void IncreaseQuantity(CartItem item)
        {
            if (item == null) return;
            _cartService.UpdateQuantity(item, 1);
        }

        [RelayCommand]
        private void DecreaseQuantity(CartItem item)
        {
            if (item == null) return;
            _cartService.UpdateQuantity(item, -1);
        }

        [RelayCommand]
        private void RemoveItem(CartItem item)
        {
            if (item == null) return;
            _cartService.RemoveFromCart(item);
        }

        [RelayCommand]
        private void ClearCart()
        {
            _cartService.ClearCart();
        }

        [RelayCommand]
        private async Task CheckoutAsync()
        {
            if (IsEmpty) return;
            await _navigationService.NavigateToAsync(nameof(CheckoutPage));
        }

        [RelayCommand]
        private async Task GoBackAsync()
        {
            await _navigationService.GoBackAsync();
        }

        public void Cleanup()
        {
            _cartService.CartChanged -= OnCartChanged;
        }
    }
}
