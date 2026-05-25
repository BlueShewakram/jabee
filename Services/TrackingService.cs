using System;
using System.Threading;
using System.Threading.Tasks;
using JollibeeApp.Models;

namespace JollibeeApp.Services
{
    public interface ITrackingService
    {
        bool IsSimulating { get; }
        string ActiveOrderId { get; }
        void StartSimulation(string orderId);
        void StopSimulation();
    }

    public class TrackingService : ITrackingService
    {
        private readonly IFirebaseDatabaseService _dbService;
        private Timer? _simulationTimer;
        private double _progress = 0.0;
        
        // Restaurant Location (Plaza branch)
        private const double StartLat = 10.3157;
        private const double StartLng = 123.8854;
        
        // Customer Location (Simulated destination)
        private const double EndLat = 10.3325;
        private const double EndLng = 123.9015;

        public bool IsSimulating { get; private set; }
        public string ActiveOrderId { get; private set; } = string.Empty;

        public TrackingService(IFirebaseDatabaseService dbService)
        {
            _dbService = dbService;
        }

        public void StartSimulation(string orderId)
        {
            if (string.IsNullOrWhiteSpace(orderId)) return;
            
            StopSimulation(); // Ensure previous simulation is stopped
            
            ActiveOrderId = orderId;
            _progress = 0.0;
            IsSimulating = true;

            // Update database every 2 seconds
            _simulationTimer = new Timer(async _ => await OnTimerTick(), null, TimeSpan.Zero, TimeSpan.FromSeconds(2));
            System.Diagnostics.Debug.WriteLine($"Simulating live tracking for Order {orderId} started.");
        }

        public void StopSimulation()
        {
            if (!IsSimulating) return;

            _simulationTimer?.Dispose();
            _simulationTimer = null;
            IsSimulating = false;
            ActiveOrderId = string.Empty;
            _progress = 0.0;
            System.Diagnostics.Debug.WriteLine("Simulating live tracking stopped.");
        }

        private async Task OnTimerTick()
        {
            if (!IsSimulating || string.IsNullOrEmpty(ActiveOrderId)) return;

            _progress += 0.05; // 5% progress every 2 seconds (takes 40 seconds total to arrive)

            if (_progress >= 1.0)
            {
                _progress = 1.0;
                double currentLat = EndLat;
                double currentLng = EndLng;
                
                await _dbService.UpdateRiderLocationAsync(ActiveOrderId, currentLat, currentLng, _progress);
                
                // Automatically transition order to delivered or let rider complete it
                // We keep it in "delivered" state
                await _dbService.UpdateOrderStatusAsync(ActiveOrderId, DeliveryStatus.Delivered);
                
                // Stop simulation
                StopSimulation();
                return;
            }

            // Interpolate coordinates
            double interpolatedLat = StartLat + (EndLat - StartLat) * _progress;
            double interpolatedLng = StartLng + (EndLng - StartLng) * _progress;

            try
            {
                await _dbService.UpdateRiderLocationAsync(ActiveOrderId, interpolatedLat, interpolatedLng, _progress);
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error updating simulated location: {ex.Message}");
            }
        }
    }
}
