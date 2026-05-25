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
    public partial class OrderTrackingViewModel : BaseViewModel
    {
        private readonly IOrderService _orderService;

        [ObservableProperty]
        private string _orderId = string.Empty;

        [ObservableProperty]
        private Order? _order;

        [ObservableProperty]
        private bool _isWaiting = true;

        [ObservableProperty]
        private bool _isPreparing;

        [ObservableProperty]
        private bool _isPickedUp;

        [ObservableProperty]
        private bool _isOnTheWay;

        [ObservableProperty]
        private bool _isDelivered;

        [ObservableProperty]
        private string _estimatedDistance = "Calculating...";

        [ObservableProperty]
        private string _riderStatusText = "Awaiting restaurant validation...";

        public OrderTrackingViewModel(IOrderService orderService)
        {
            _orderService = orderService;
            Title = "Track Order";
        }

        partial void OnOrderIdChanged(string value)
        {
            if (!string.IsNullOrEmpty(value))
            {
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

            MainThread.BeginInvokeOnMainThread(() =>
            {
                Order = updatedOrder;
                UpdateTimelineStates(updatedOrder.Status);
                UpdateLocationAndDistance(updatedOrder);
            });
        }

        private void UpdateTimelineStates(string status)
        {
            IsWaiting = true;
            IsPreparing = status == DeliveryStatus.Preparing || status == DeliveryStatus.PickedUp || status == DeliveryStatus.OnTheWay || status == DeliveryStatus.Delivered;
            IsPickedUp = status == DeliveryStatus.PickedUp || status == DeliveryStatus.OnTheWay || status == DeliveryStatus.Delivered;
            IsOnTheWay = status == DeliveryStatus.OnTheWay || status == DeliveryStatus.Delivered;
            IsDelivered = status == DeliveryStatus.Delivered;

            switch (status)
            {
                case DeliveryStatus.Waiting:
                    RiderStatusText = "Awaiting store validation...";
                    break;
                case DeliveryStatus.Preparing:
                    RiderStatusText = "Kitchen is cooking your Jolly meal...";
                    break;
                case DeliveryStatus.PickedUp:
                    RiderStatusText = "Rider accepted and picked up your food counter!";
                    break;
                case DeliveryStatus.OnTheWay:
                    RiderStatusText = $"{Order?.RiderName ?? "Rider"} is moving to your address...";
                    break;
                case DeliveryStatus.Delivered:
                    RiderStatusText = "Order delivered. Enjoy your warm meal!";
                    break;
                default:
                    RiderStatusText = "Order in progress...";
                    break;
            }
        }

        private void UpdateLocationAndDistance(Order ord)
        {
            if (ord.Status == DeliveryStatus.OnTheWay)
            {
                double remainingProgress = 100.0 - (ord.DistanceProgress * 100.0);
                double distanceKm = Math.Round(1.5 * (1.0 - ord.DistanceProgress), 2);
                
                EstimatedDistance = distanceKm <= 0.02 ? "Arrived!" : $"{distanceKm:0.00} km away ({remainingProgress:0}% left)";
            }
            else if (ord.Status == DeliveryStatus.Delivered)
            {
                EstimatedDistance = "Arrived at your doorstep!";
            }
            else
            {
                EstimatedDistance = "Waiting for dispatch...";
            }
        }

        [RelayCommand]
        private async Task GoBackAsync()
        {
            Cleanup();
            await Shell.Current.GoToAsync("///HomePage"); // Return to Home, clearing the stack
        }

        public void Cleanup()
        {
            if (!string.IsNullOrEmpty(OrderId))
            {
                _orderService.StopTrackingOrder(OrderId);
            }
        }
    }
}
