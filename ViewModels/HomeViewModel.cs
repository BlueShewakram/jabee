using System;
using System.Collections.Generic;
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
    public class CategoryItem : ObservableObject
    {
        public string Name { get; set; } = string.Empty;
        
        private string _displayName = string.Empty;
        public string DisplayName
        {
            get => string.IsNullOrEmpty(_displayName) ? Name : _displayName;
            set => SetProperty(ref _displayName, value);
        }
        
        private bool _isSelected;
        public bool IsSelected
        {
            get => _isSelected;
            set => SetProperty(ref _isSelected, value);
        }
    }

    public partial class HomeViewModel : BaseViewModel
    {
        private readonly IRestaurantService _restaurantService;
        private readonly IFirebaseAuthService _authService;
        private readonly ICartService _cartService;
        private readonly INavigationService _navigationService;

        private List<Restaurant> _allRestaurants = new();

        [ObservableProperty]
        private string _userName = "Jolly Friend";

        [ObservableProperty]
        private string _searchQuery = string.Empty;

        [ObservableProperty]
        private string _selectedCategory = "All";

        [ObservableProperty]
        private Restaurant? _selectedBranch;

        [ObservableProperty]
        private int _cartCount;

        [ObservableProperty]
        private double _cartTotal;

        [ObservableProperty]
        private bool _isCartVisible;

        public ObservableCollection<Restaurant> Branches { get; } = new();
        public ObservableCollection<FoodItem> MenuItems { get; } = new();
        public ObservableCollection<CategoryItem> Categories { get; } = new();

        public HomeViewModel(
            IRestaurantService restaurantService,
            IFirebaseAuthService authService,
            ICartService cartService,
            INavigationService navigationService)
        {
            _restaurantService = restaurantService;
            _authService = authService;
            _cartService = cartService;
            _navigationService = navigationService;

            Title = "Home";
            
            // Populate category chips with visually appealing emojis
            var categoriesInfo = new[]
            {
                new { Name = "All", DisplayName = "All" },
                new { Name = "Chicken", DisplayName = "Chickenjoy 🍗" },
                new { Name = "Burgers", DisplayName = "Yumburgers 🍔" },
                new { Name = "Fries", DisplayName = "Sides & Fries 🍟" },
                new { Name = "Drinks", DisplayName = "Drinks 🥤" },
                new { Name = "Desserts", DisplayName = "Desserts 🍰" },
                new { Name = "Rice meals", DisplayName = "Rice Meals 🍛" }
            };

            foreach (var cat in categoriesInfo)
            {
                Categories.Add(new CategoryItem { Name = cat.Name, DisplayName = cat.DisplayName, IsSelected = cat.Name == "All" });
            }

            _cartService.CartChanged += OnCartChanged;
        }

        public async Task InitializeAsync()
        {
            UserName = _authService.CurrentUser?.Name ?? "Jolly Friend";
            UpdateCartState();
            await LoadRestaurantsAsync();
        }

        [RelayCommand]
        private async Task LoadRestaurantsAsync()
        {
            if (IsBusy) return;
            IsBusy = true;
            ErrorMessage = string.Empty;

            try
            {
                var list = await _restaurantService.GetRestaurantsAsync();
                _allRestaurants = list;

                Branches.Clear();
                foreach (var branch in _allRestaurants)
                {
                    Branches.Add(branch);
                }

                if (SelectedBranch == null && _allRestaurants.Count > 0)
                {
                    SelectedBranch = _allRestaurants.FirstOrDefault();
                }
                else
                {
                    FilterMenu();
                }
            }
            catch (Exception ex)
            {
                ErrorMessage = "Failed to load branches: " + ex.Message;
            }
            finally
            {
                IsBusy = false;
            }
        }

        partial void OnSelectedBranchChanged(Restaurant? value)
        {
            FilterMenu();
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
        private void Search()
        {
            FilterMenu();
        }

        [RelayCommand]
        private void AddToCart(FoodItem food)
        {
            if (food == null) return;
            _cartService.AddToCart(food);
        }

        [RelayCommand]
        private async Task GoToDetailsAsync(Restaurant restaurant)
        {
            if (restaurant == null) return;
            
            var parameters = new Dictionary<string, object>
            {
                { "RestaurantId", restaurant.Id }
            };
            await _navigationService.NavigateToAsync(nameof(RestaurantDetailsPage), parameters);
        }

        [RelayCommand]
        private async Task GoToCartAsync()
        {
            await _navigationService.NavigateToAsync(nameof(CartPage));
        }

        [RelayCommand]
        private async Task GoToHistoryAsync()
        {
            await _navigationService.NavigateToAsync(nameof(OrderHistoryPage));
        }

        [RelayCommand]
        private async Task GoToProfileAsync()
        {
            await _navigationService.NavigateToAsync(nameof(ProfilePage));
        }

        private void FilterMenu()
        {
            MenuItems.Clear();
            if (SelectedBranch == null) return;

            var filtered = SelectedBranch.Menu.AsEnumerable();

            if (!string.IsNullOrWhiteSpace(SearchQuery))
            {
                filtered = filtered.Where(f => f.Name.Contains(SearchQuery, StringComparison.OrdinalIgnoreCase) || 
                                              f.Description.Contains(SearchQuery, StringComparison.OrdinalIgnoreCase));
            }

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
