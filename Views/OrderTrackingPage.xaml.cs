using JollibeeApp.ViewModels;
using Microsoft.Maui.Controls;

namespace JollibeeApp.Views
{
    public partial class OrderTrackingPage : ContentPage
    {
        public OrderTrackingPage(OrderTrackingViewModel viewModel)
        {
            InitializeComponent();
            BindingContext = viewModel;
        }

        protected override void OnDisappearing()
        {
            base.OnDisappearing();
            if (BindingContext is OrderTrackingViewModel vm)
            {
                vm.Cleanup();
            }
        }
    }
}
