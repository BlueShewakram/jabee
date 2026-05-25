using System;
using System.Collections.Generic;

namespace JollibeeApp.Models
{
    public class Order
    {
        public string Id { get; set; } = string.Empty;
        public string CustomerId { get; set; } = string.Empty;
        public string CustomerName { get; set; } = string.Empty;
        public string CustomerPhone { get; set; } = string.Empty;
        public string DeliveryAddress { get; set; } = string.Empty;
        public List<CartItem> Items { get; set; } = new List<CartItem>();
        public double TotalPrice { get; set; }
        public double DeliveryFee { get; set; }
        public string Status { get; set; } = "waiting"; // waiting, preparing, picked_up, on_the_way, delivered
        
        public string RiderId { get; set; } = string.Empty;
        public string RiderName { get; set; } = string.Empty;
        
        // Location simulation fields
        public double Latitude { get; set; } = 10.3157;
        public double Longitude { get; set; } = 123.8854;
        public double DistanceProgress { get; set; } = 0.0; // 0.0 to 1.0 representing percentage complete
        
        public string CreatedAt { get; set; } = string.Empty;
    }
}
