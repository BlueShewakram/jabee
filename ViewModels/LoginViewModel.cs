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
    public partial class LoginViewModel : BaseViewModel
    {
        private readonly IFirebaseAuthService _authService;
        private readonly INavigationService _navigationService;

        [ObservableProperty]
        private string _email = string.Empty;

        [ObservableProperty]
        private string _password = string.Empty;

        public LoginViewModel(IFirebaseAuthService authService, INavigationService navigationService)
        {
            _authService = authService;
            _navigationService = navigationService;
            Title = "Login";
        }

        [RelayCommand]
        private async Task LoginAsync()
        {
            if (IsBusy) return;

            ErrorMessage = string.Empty;
            IsBusy = true;

            try
            {
                if (string.IsNullOrWhiteSpace(Email) || string.IsNullOrWhiteSpace(Password))
                {
                    ErrorMessage = "Please fill out all fields.";
                    return;
                }

                var user = await _authService.LoginAsync(Email, Password);
                if (user != null)
                {
                    if (user.Role.Equals(Constants.AppConstants.RoleRider, StringComparison.OrdinalIgnoreCase))
                    {
                        await Shell.Current.GoToAsync($"///{nameof(RiderDashboardPage)}");
                    }
                    else
                    {
                        await Shell.Current.GoToAsync($"///{nameof(HomePage)}");
                    }
                }
            }
            catch (FirebaseAuthException ex)
            {
                ErrorMessage = ex.Reason switch
                {
                    AuthErrorReason.UserNotFound or AuthErrorReason.WrongPassword => "The email or password you entered is incorrect. Please try again.",
                    AuthErrorReason.InvalidEmailAddress => "Hmm, that email doesn't look quite right. Please check it and try again.",
                    _ => "Something went wrong. Please try again in a moment."
                };
            }
            catch (ArgumentException)
            {
                ErrorMessage = "Please fill out all fields.";
            }
            catch (Exception ex)
            {
                var msg = ex.Message.ToLowerInvariant();
                if (msg.Contains("invalid email") || msg.Contains("password"))
                    ErrorMessage = "The email or password you entered is incorrect. Please try again.";
                else
                    ErrorMessage = "Something went wrong. Please try again in a moment.";
            }
            finally
            {
                IsBusy = false;
            }
        }

        [RelayCommand]
        private async Task GoToRegisterAsync()
        {
            await _navigationService.NavigateToAsync(nameof(RegisterPage));
        }
    }
}
