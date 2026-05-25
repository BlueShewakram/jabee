namespace JollibeeApp.Models
{
    public class FoodItem
    {
        public string Id { get; set; } = string.Empty;
        public string Name { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public double Price { get; set; }
        public string Image { get; set; } = string.Empty;
        public string Category { get; set; } = string.Empty; // e.g. "Chicken", "Burgers", "Fries", "Drinks", "Desserts", "Rice meals"
    }
}
