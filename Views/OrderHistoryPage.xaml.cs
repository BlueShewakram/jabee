using JollibeeApp.ViewModels;
using Microsoft.Maui.Controls;

namespace JollibeeApp.Views
{
    public partial class OrderHistoryPage : ContentPage
    {
        public OrderHistoryPage(OrderHistoryViewModel viewModel)
        {
            InitializeComponent();
            BindingContext = viewModel;
        }

        protected override async void OnAppearing()
        {
            base.OnAppearing();
            if (BindingContext is OrderHistoryViewModel vm)
            {
                await vm.LoadOrdersAsync();
            }
        }
    }
}
