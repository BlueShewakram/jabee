using System.Collections.Generic;

namespace JollibeeApp.Models
{
    public class Restaurant
    {
        public string Id { get; set; } = string.Empty;
        public string Name { get; set; } = string.Empty;
        public string CoverImage { get; set; } = string.Empty;
        public double Rating { get; set; }
        public string DeliveryTime { get; set; } = string.Empty;
        public double DeliveryFee { get; set; }
        public List<FoodItem> Menu { get; set; } = new List<FoodItem>();
        public string MenuPreview { get; set; } = string.Empty;
    }
}
