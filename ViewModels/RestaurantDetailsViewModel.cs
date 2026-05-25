using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Threading.Tasks;
using JollibeeApp.Models;
using JollibeeApp.Services;
using CommunityToolkit.Mvvm.Input;
using CommunityToolkit.Mvvm.ComponentModel;
using Microsoft.Maui.Controls;
using JollibeeApp.Views;

namespace JollibeeApp.ViewModels
{
    [QueryProperty(nameof(RestaurantId), "RestaurantId")]
    public partial class RestaurantDetailsViewModel : BaseViewModel
    {
        private readonly IRestaurantService _restaurantService;
        private readonly ICartService _cartService;
        private readonly INavigationService _navigationService;

        [ObservableProperty]
        private string _restaurantId = string.Empty;

        [ObservableProperty]
        private Restaurant? _restaurant;

        [ObservableProperty]
        private string _selectedCategory = "All";

        [ObservableProperty]
        private int _cartCount;

        [ObservableProperty]
        private double _cartTotal;

        [ObservableProperty]
        private bool _isCartVisible;

        public ObservableCollection<FoodItem> MenuItems { get; } = new();
        public ObservableCollection<CategoryItem> Categories { get; } = new();

        public RestaurantDetailsViewModel(
            IRestaurantService restaurantService,
            ICartService cartService,
            INavigationService navigationService)
        {
            _restaurantService = restaurantService;
            _cartService = cartService;
            _navigationService = navigationService;

            Title = "Menu";

            // Populate category chips
            string[] rawCats = { "All", "Chicken", "Burgers", "Fries", "Drinks", "Desserts", "Rice meals" };
            foreach (var cat in rawCats)
            {
                Categories.Add(new CategoryItem { Name = cat, IsSelected = cat == "All" });
            }

            _cartService.CartChanged += OnCartChanged;
        }

        partial void OnRestaurantIdChanged(string value)
        {
            if (!string.IsNullOrEmpty(value))
            {
                MainThread.BeginInvokeOnMainThread(async () => await LoadRestaurantDetailsAsync(value));
            }
        }

        public void Initialize()
        {
            UpdateCartState();
        }

        private async Task LoadRestaurantDetailsAsync(string id)
        {
            if (IsBusy) return;
            IsBusy = true;
            ErrorMessage = string.Empty;

            try
            {
                var rest = await _restaurantService.GetRestaurantByIdAsync(id);
                if (rest != null)
                {
                    Restaurant = rest;
                    Title = rest.Name;
                    FilterMenu();
                }
                else
                {
                    ErrorMessage = "Branch details not found.";
                }
            }
            catch (Exception ex)
            {
                ErrorMessage = "Error loading branch: " + ex.Message;
            }
            finally
            {
                IsBusy = false;
            }
        }

        [RelayCommand]
        private void SelectCategory(CategoryItem category)
        {
            if (category == null) return;

            foreach (var cat in Categories)
            {
                cat.IsSelected = cat.Name == category.Name;
            }

            SelectedCategory = category.Name;
            FilterMenu();
        }

        [RelayCommand]
        private void AddToCart(FoodItem food)
        {
            if (food == null) return;
            _cartService.AddToCart(food);
        }

        [RelayCommand]
        private async Task GoToCartAsync()
        {
            await _navigationService.NavigateToAsync(nameof(CartPage));
        }

        [RelayCommand]
        private async Task GoBackAsync()
        {
            await _navigationService.GoBackAsync();
        }

        private void FilterMenu()
        {
            MenuItems.Clear();
            if (Restaurant == null) return;

            var filtered = Restaurant.Menu.AsEnumerable();
            if (SelectedCategory != "All")
            {
                filtered = filtered.Where(f => f.Category.Equals(SelectedCategory, StringComparison.OrdinalIgnoreCase));
            }

            foreach (var item in filtered)
            {
                MenuItems.Add(item);
            }
        }

        private void OnCartChanged(object? sender, EventArgs e)
        {
            UpdateCartState();
        }

        private void UpdateCartState()
        {
            CartCount = _cartService.Items.Sum(i => i.Quantity);
            CartTotal = _cartService.TotalPrice;
            IsCartVisible = CartCount > 0;
        }

        public void Cleanup()
        {
            _cartService.CartChanged -= OnCartChanged;
        }
    }
}
