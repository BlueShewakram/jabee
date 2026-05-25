using JollibeeApp.ViewModels;
using Microsoft.Maui.Controls;

namespace JollibeeApp.Views
{
    public partial class ActiveDeliveryPage : ContentPage
    {
        public ActiveDeliveryPage(ActiveDeliveryViewModel viewModel)
        {
            InitializeComponent();
            BindingContext = viewModel;
        }

        protected override void OnDisappearing()
        {
            base.OnDisappearing();
            if (BindingContext is ActiveDeliveryViewModel vm)
            {
                vm.Cleanup();
            }
        }
    }
}
