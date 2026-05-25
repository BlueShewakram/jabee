using CommunityToolkit.Mvvm.ComponentModel;

namespace JollibeeApp.Models
{
    public partial class CartItem : ObservableObject
    {
        [ObservableProperty]
        private FoodItem _food = new FoodItem();

        [ObservableProperty]
        [NotifyPropertyChangedFor(nameof(Subtotal))]
        private int _quantity;

        [ObservableProperty]
        private string _specialInstructions = string.Empty;

        public double Subtotal => Food.Price * Quantity;
    }
}
