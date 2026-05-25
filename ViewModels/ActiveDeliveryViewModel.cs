using System;
using System.Threading.Tasks;
using JollibeeApp.Models;
using JollibeeApp.Services;
using CommunityToolkit.Mvvm.Input;
using CommunityToolkit.Mvvm.ComponentModel;
using Microsoft.Maui.Controls;

namespace JollibeeApp.ViewModels
{
    [QueryProperty(nameof(OrderId), "OrderId")]
    public partial class ActiveDeliveryViewModel : BaseViewModel
    {
        private readonly IOrderService _orderService;
        private readonly ITrackingService _trackingService;
        private bool _isDeliveredAlertShown = false;

        [ObservableProperty]
        private string _orderId = string.Empty;

        [ObservableProperty]
        private Order? _order;

        [ObservableProperty]
        private bool _canPickUp;

        [ObservableProperty]
        private bool _canStartDelivery;

        [ObservableProperty]
        private bool _canCompleteDelivery;

        [ObservableProperty]
        private bool _isSimulationActive;

        public ActiveDeliveryViewModel(IOrderService orderService, ITrackingService trackingService)
        {
            _orderService = orderService;
            _trackingService = trackingService;
            Title = "Active Delivery";
        }

        partial void OnOrderIdChanged(string value)
        {
            if (!string.IsNullOrEmpty(value))
            {
                _isDeliveredAlertShown = false;
                StartTracking(value);
            }
        }

        private void StartTracking(string id)
        {
            _orderService.StartTrackingOrder(id, OnOrderUpdated);
        }

        private void OnOrderUpdated(Order updatedOrder)
        {
            if (updatedOrder == null) return;

            MainThread.BeginInvokeOnMainThread(async () =>
            {
                Order = updatedOrder;
                
                // Toggle active actions based on current status
                CanPickUp = updatedOrder.Status == DeliveryStatus.Preparing || updatedOrder.Status == DeliveryStatus.Waiting;
                CanStartDelivery = updatedOrder.Status == DeliveryStatus.PickedUp;
                CanCompleteDelivery = updatedOrder.Status == DeliveryStatus.OnTheWay;
                IsSimulationActive = _trackingService.IsSimulating && _trackingService.ActiveOrderId == updatedOrder.Id;

                // Auto success alert and redirection when delivery transitions to Delivered
                if (updatedOrder.Status == DeliveryStatus.Delivered && !_isDeliveredAlertShown)
                {
                    _isDeliveredAlertShown = true;
                    _trackingService.StopSimulation();
                    await Shell.Current.DisplayAlert("Delivery Success!", "You have successfully completed this Jollibee delivery!", "Hooray");
                    await Shell.Current.GoToAsync("///RiderDashboardPage");
                }
            });
        }

        [RelayCommand]
        private async Task UpdateStatusAsync(string status)
        {
            if (Order == null || IsBusy) return;

            IsBusy = true;
            ErrorMessage = string.Empty;

            try
            {
                await _orderService.UpdateStatusAsync(Order.Id, status);
                
                if (status == DeliveryStatus.OnTheWay)
                {
                    _trackingService.StartSimulation(Order.Id);
                    IsSimulationActive = true;
                }
                else if (status == DeliveryStatus.Delivered)
                {
                    _trackingService.StopSimulation();
                    IsSimulationActive = false;
                    // Auto-redirect is handled by the OnOrderUpdated listener
                }
            }
            catch (Exception ex)
            {
                ErrorMessage = "Failed to update delivery status: " + ex.Message;
            }
            finally
            {
                IsBusy = false;
            }
        }

        [RelayCommand]
        private async Task GoBackAsync()
        {
            Cleanup();
            await Shell.Current.GoToAsync("///RiderDashboardPage");
        }

        public void Cleanup()
        {
            if (!string.IsNullOrEmpty(OrderId))
            {
                _orderService.StopTrackingOrder(OrderId);
                _trackingService.StopSimulation();
            }
        }
    }
}
