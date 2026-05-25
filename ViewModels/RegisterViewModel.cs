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
    public partial class RegisterViewModel : BaseViewModel
    {
        private readonly IFirebaseAuthService _authService;
        private readonly INavigationService _navigationService;

        [ObservableProperty]
        private string _name = string.Empty;

        [ObservableProperty]
        private string _email = string.Empty;

        [ObservableProperty]
        private string _password = string.Empty;

        [ObservableProperty]
        private bool _isCustomerSelected = true;

        [ObservableProperty]
        private bool _isRiderSelected = false;

        public RegisterViewModel(IFirebaseAuthService authService, INavigationService navigationService)
        {
            _authService = authService;
            _navigationService = navigationService;
            Title = "Register";
        }

        [RelayCommand]
        private async Task RegisterAsync()
        {
            if (IsBusy) return;

            ErrorMessage = string.Empty;
            IsBusy = true;

            try
            {
                if (string.IsNullOrWhiteSpace(Name) || string.IsNullOrWhiteSpace(Email) || string.IsNullOrWhiteSpace(Password))
                {
                    ErrorMessage = "Please fill out all fields.";
                    return;
                }

                string role = IsRiderSelected ? Constants.AppConstants.RoleRider : Constants.AppConstants.RoleCustomer;

                var user = await _authService.RegisterAsync(Name, Email, Password, role);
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
                    AuthErrorReason.EmailExists => "It looks like this email is already registered. Try logging in instead, or use a different email.",
                    AuthErrorReason.WeakPassword => "Your password needs to be at least 6 characters. Please try a stronger one.",
                    AuthErrorReason.InvalidEmailAddress => "Hmm, that email doesn't look quite right. Please check it and try again.",
                    _ => "Something went wrong during signup. Please try again in a moment."
                };
            }
            catch (ArgumentException)
            {
                ErrorMessage = "Please fill out all fields.";
            }
            catch (Exception ex)
            {
                var msg = ex.Message.ToLowerInvariant();
                if (msg.Contains("already in use") || msg.Contains("email exists"))
                    ErrorMessage = "It looks like this email is already registered. Try logging in instead, or use a different email.";
                else if (msg.Contains("weak password"))
                    ErrorMessage = "Your password needs to be at least 6 characters. Please try a stronger one.";
                else if (msg.Contains("invalid email"))
                    ErrorMessage = "Hmm, that email doesn't look quite right. Please check it and try again.";
                else
                    ErrorMessage = "Something went wrong during signup. Please try again in a moment.";
            }
            finally
            {
                IsBusy = false;
            }
        }

        [RelayCommand]
        private async Task GoToLoginAsync()
        {
            await _navigationService.GoBackAsync();
        }
    }
}
