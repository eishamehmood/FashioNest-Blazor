using Blazor.Model;
using Microsoft.JSInterop;
using System.Text.Json;

namespace Blazor.Services
{
    public class CartService
    {
        private readonly List<Product> _cartItems = new();

        public event Action OnCartUpdated;

        public void AddToCart(Product product)
        {
            _cartItems.Add(product);
            NotifyCartChanged();
        }

        public void RemoveFromCart(Product product)
        {
            _cartItems.Remove(product);
            NotifyCartChanged();
        }

        public List<Product> GetCartItems() => _cartItems;

        public int GetTotalProducts()
        {
            return _cartItems.Sum(product => product.Quantity);
        }

        // New method to calculate the total price of all products in the cart
        public decimal GetTotalPrice()
        {
            return _cartItems.Sum(product => product.Price * product.Quantity);
        }

        private void NotifyCartChanged()
        {
            OnCartUpdated?.Invoke(); // Notify all subscribers
        }
    }
}
