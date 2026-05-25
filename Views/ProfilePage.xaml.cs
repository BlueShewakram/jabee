using JollibeeApp.ViewModels;
using Microsoft.Maui.Controls;

namespace JollibeeApp.Views
{
    public partial class ProfilePage : ContentPage
    {
        public ProfilePage(ProfileViewModel viewModel)
        {
            InitializeComponent();
            BindingContext = viewModel;
        }

        protected override async void OnAppearing()
        {
            base.OnAppearing();
            if (BindingContext is ProfileViewModel vm)
            {
                await vm.InitializeAsync();
            }
        }
    }
}
