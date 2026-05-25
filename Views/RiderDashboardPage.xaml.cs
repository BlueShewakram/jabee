using JollibeeApp.ViewModels;
using Microsoft.Maui.Controls;

namespace JollibeeApp.Views
{
    public partial class RiderDashboardPage : ContentPage
    {
        public RiderDashboardPage(RiderDashboardViewModel viewModel)
        {
            InitializeComponent();
            BindingContext = viewModel;
        }

        protected override void OnAppearing()
        {
            base.OnAppearing();
            if (BindingContext is RiderDashboardViewModel vm)
            {
                vm.Initialize();
            }
        }

        protected override void OnDisappearing()
        {
            base.OnDisappearing();
            if (BindingContext is RiderDashboardViewModel vm)
            {
                vm.Cleanup();
            }
        }
    }
}
