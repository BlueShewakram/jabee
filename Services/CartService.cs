using System;
using System.Collections.ObjectModel;
using System.Linq;
using JollibeeApp.Models;

namespace JollibeeApp.Services
{
    public interface ICartService
    {
        ObservableCollection<CartItem> Items { get; }
        double TotalPrice { get; }
        double DeliveryFee { get; }
        double GrandTotal { get; }
        event EventHandler? CartChanged;
        void AddToCart(FoodItem food, int qty = 1);
        void RemoveFromCart(CartItem item);
        void UpdateQuantity(CartItem item, int change);
        void ClearCart();
    }

    public class CartService : ICartService
    {
        public ObservableCollection<CartItem> Items { get; } = new();

        public double TotalPrice => Items.Sum(i => i.Subtotal);

        public double DeliveryFee => Items.Count > 0 ? 49.0 : 0.0;

        public double GrandTotal => TotalPrice + DeliveryFee;

        public event EventHandler? CartChanged;

        public void AddToCart(FoodItem food, int qty = 1)
        {
            if (food == null) return;

            var existing = Items.FirstOrDefault(i => i.Food.Id == food.Id);
            if (existing != null)
            {
                existing.Quantity += qty;
            }
            else
            {
                var item = new CartItem { Food = food, Quantity = qty };
                item.PropertyChanged += (s, e) =>
                {
                    if (e.PropertyName == nameof(CartItem.Quantity) || e.PropertyName == nameof(CartItem.Subtotal))
                    {
                        CartChanged?.Invoke(this, EventArgs.Empty);
                    }
                };
                Items.Add(item);
            }
            CartChanged?.Invoke(this, EventArgs.Empty);
        }

        public void RemoveFromCart(CartItem item)
        {
            if (item == null) return;
            Items.Remove(item);
            CartChanged?.Invoke(this, EventArgs.Empty);
        }

        public void UpdateQuantity(CartItem item, int change)
        {
            if (item == null) return;
            item.Quantity += change;
            if (item.Quantity <= 0)
            {
                Items.Remove(item);
            }
            CartChanged?.Invoke(this, EventArgs.Empty);
        }

        public void ClearCart()
        {
            Items.Clear();
            CartChanged?.Invoke(this, EventArgs.Empty);
        }
    }
}
