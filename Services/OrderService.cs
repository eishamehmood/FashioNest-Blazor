using System;
using System.Collections.Generic;
using Blazor.Components.Pages;
using Blazor.Model; 


namespace Blazor.Services
{
    public class OrderService
    {
        private readonly OrderRepository _orderRepository;
        private readonly ProductRepository _productRepository;

        public OrderService()
        {
            _orderRepository = new OrderRepository();
        }

        // Add a new order
        public void AddOrder(Order order,List<Product> cart)
        {
            if (order == null) throw new ArgumentNullException(nameof(order));

            // Perform any business logic here if needed
            _orderRepository.AddOrder(order);

            // Get the last inserted order ID from the Order table
            int lastOrderId = _orderRepository.GetLastOrderId(); // You need to implement this in your repository

            // Save the products in the orderDescription table
            foreach (var p in cart)
            {
                OrderDescription orderDescription = new OrderDescription
                {
                    orderId = lastOrderId,  // Set the last order ID here
                    productId = p.Id  // Assuming 'p.Id' is the product's ID
                };

                _orderRepository.AddOrderDescription(orderDescription);
            }

            foreach (var p in cart)
            {
                _productRepository.UpdateProductQuantity(p.Id, p.Quantity);
            }






        }

       

        // Get all orders
        public List<Order> GetAllOrders()
        {
            // Retrieve all orders from the repository
            return _orderRepository.GetAllOrders();
        }

        // Get the last order ID
        public int GetLastOrderId()
        {
            return _orderRepository.GetLastOrderId();
        }


        public string GetUserIdByEmail(string email)
        {
            return _orderRepository.GetUserIdByEmail(email);
        }
    }
}
