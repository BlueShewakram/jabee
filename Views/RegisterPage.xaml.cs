using System;
using JollibeeApp.ViewModels;
using Microsoft.Maui.Controls;

namespace JollibeeApp.Views
{
    public partial class RegisterPage : ContentPage
    {
        public RegisterPage(RegisterViewModel viewModel)
        {
            InitializeComponent();
            BindingContext = viewModel;
        }

        private void SelectCustomerRole(object sender, EventArgs e)
        {
            if (BindingContext is RegisterViewModel vm)
            {
                vm.IsCustomerSelected = true;
                vm.IsRiderSelected = false;
            }
        }

        private void SelectRiderRole(object sender, EventArgs e)
        {
            if (BindingContext is RegisterViewModel vm)
            {
                vm.IsCustomerSelected = false;
                vm.IsRiderSelected = true;
            }
        }
    }
}
