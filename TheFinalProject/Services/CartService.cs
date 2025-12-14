using TheFinalProject.Models;
using System.Collections.Generic;
using System.Linq;

namespace TheFinalProject.Services
{
    public class CartService
    {
        public List<Product> CartItems { get; set; } = new();

        public decimal Balance { get; private set; } = 1_000_000;

        public bool TryAddToCart(Product product)
        {
            if (Balance < product.Price)
                return false;

            CartItems.Add(product);
            Balance -= product.Price;
            return true;
        }

        public decimal GetTotal()
        {
            return CartItems.Sum(p => p.Price);
        }

        // ✅ НОВОЕ: создание заказа
        public Order CreateOrder()
        {
            return new Order
            {
                OrderDate = DateTime.Now,
                Products = new List<Product>(CartItems),
                TotalPrice = GetTotal()
            };
        }

        // ✅ НОВОЕ: очистка корзины
        public void ClearCart()
        {
            CartItems.Clear();
        }
    }
}
