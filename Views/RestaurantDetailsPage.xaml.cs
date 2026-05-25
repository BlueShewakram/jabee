using JollibeeApp.ViewModels;
using Microsoft.Maui.Controls;

namespace JollibeeApp.Views
{
    public partial class RestaurantDetailsPage : ContentPage
    {
        public RestaurantDetailsPage(RestaurantDetailsViewModel viewModel)
        {
            InitializeComponent();
            BindingContext = viewModel;
        }

        protected override void OnAppearing()
        {
            base.OnAppearing();
            if (BindingContext is RestaurantDetailsViewModel vm)
            {
                vm.Initialize();
            }
        }
    }
}
