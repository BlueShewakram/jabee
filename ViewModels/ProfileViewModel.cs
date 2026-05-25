using System;
using System.Threading.Tasks;
using JollibeeApp.Models;
using JollibeeApp.Services;
using JollibeeApp.Views;
using JollibeeApp.Firebase;
using CommunityToolkit.Mvvm.Input;
using CommunityToolkit.Mvvm.ComponentModel;
using Microsoft.Maui.Controls;

namespace JollibeeApp.ViewModels
{
    public partial class ProfileViewModel : BaseViewModel
    {
        private readonly IFirebaseAuthService _authService;
        private readonly IOrderService _orderService;

        [ObservableProperty]
        private User? _user;

        [ObservableProperty]
        private string _roleText = "Customer";

        [ObservableProperty]
        private string _sessionModeText = "Local Mock Mode";

        [ObservableProperty]
        private int _totalOrdersCount;

        public ProfileViewModel(IFirebaseAuthService authService, IOrderService orderService)
        {
            _authService = authService;
            _orderService = orderService;
            Title = "Profile";
        }

        public async Task InitializeAsync()
        {
            User = _authService.CurrentUser;
            
            if (User != null)
            {
                RoleText = User.Role.Equals(Constants.AppConstants.RoleRider, StringComparison.OrdinalIgnoreCase) 
                    ? "Registered Delivery Rider" 
                    : "Customer Partner";

                try
                {
                    var orders = await _orderService.GetOrderHistoryAsync(User.Uid, User.Role);
                    TotalOrdersCount = orders.Count;
                }
                catch
                {
                    TotalOrdersCount = 0;
                }
            }

            if (!FirebaseConfig.IsConfigured)
            {
                SessionModeText = "Firebase Config Missing";
            }
            else
            {
                SessionModeText = _authService.IsInMemoryMode ? "Offline Local Mock Mode" : "Realtime Firebase Cloud Mode";
            }
        }

        [RelayCommand]
        private async Task LogoutAsync()
        {
            bool confirm = await Shell.Current.DisplayAlert("Sign Out", "Are you sure you want to logout?", "Yes", "Cancel");
            if (!confirm) return;

            _authService.Logout();
            await Shell.Current.GoToAsync($"///{nameof(LoginPage)}");
        }

        [RelayCommand]
        private async Task GoBackAsync()
        {
            await Shell.Current.GoToAsync("..");
        }
    }
}
