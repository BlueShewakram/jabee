using System;
using System.Threading.Tasks;
using JollibeeApp.Services;
using Microsoft.Maui.Controls;

namespace JollibeeApp.Views
{
    public partial class SplashScreenPage : ContentPage
    {
        private readonly IFirebaseAuthService _authService;

        public SplashScreenPage(IFirebaseAuthService authService)
        {
            InitializeComponent();
            _authService = authService;
        }

        protected override async void OnAppearing()
        {
            base.OnAppearing();
            await StartStartupSequence();
        }

        private async Task StartStartupSequence()
        {
            try
            {
                // Restore session from preferences
                bool isLoggedIn = await _authService.InitializeSessionAsync();

                // Stay on splash screen for 2.5 seconds to show brand animation
                await Task.Delay(2500);

                if (isLoggedIn && _authService.CurrentUser != null)
                {
                    var user = _authService.CurrentUser;
                    if (user.Role.Equals(Constants.AppConstants.RoleRider, StringComparison.OrdinalIgnoreCase))
                    {
                        await Shell.Current.GoToAsync($"///{nameof(RiderDashboardPage)}");
                    }
                    else
                    {
                        await Shell.Current.GoToAsync($"///{nameof(HomePage)}");
                    }
                }
                else
                {
                    await Shell.Current.GoToAsync($"///{nameof(LoginPage)}");
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Startup Sequence Error: {ex.Message}");
                // Fallback to login on any error
                await Shell.Current.GoToAsync($"///{nameof(LoginPage)}");
            }
        }
    }
}
