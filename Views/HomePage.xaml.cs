using System;
using JollibeeApp.ViewModels;
using Microsoft.Maui.Controls;

namespace JollibeeApp.Views
{
    public partial class HomePage : ContentPage
    {
        public HomePage(HomeViewModel viewModel)
        {
            InitializeComponent();
            BindingContext = viewModel;
        }

        protected override async void OnAppearing()
        {
            base.OnAppearing();
            if (BindingContext is HomeViewModel vm)
            {
                await vm.InitializeAsync();
            }
        }

        private void OnSearchCompleted(object sender, EventArgs e)
        {
            if (BindingContext is HomeViewModel vm)
            {
                vm.SearchCommand.Execute(null);
            }
        }
    }
}
