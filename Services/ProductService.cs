using Blazor.Model;
using System;
using System.Collections.Generic;

namespace Blazor.Services
{
    public class ProductService
    {
        private readonly DapperRepository<Product> _productRepository;

        private readonly ProductRepository _product;

        // Event to notify when a new product is added
        public event Action<Product> ProductAdded;

        public ProductService()
        {
            _productRepository = new DapperRepository<Product>();
            _product=new ProductRepository();
        }

        // Create a new product
        public void CreateProduct(Product product)
        {
            try
            {
                _productRepository.Add(product);

                // Notify subscribers that a new product has been added
                ProductAdded?.Invoke(product);

                Console.WriteLine("Product created successfully.");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error while creating product: {ex.Message}");
            }
        }

        // Retrieve a product by ID
        public Product GetProductById(string id)
        {
            try
            {
                var product = _productRepository.GetBy_ID(id);
                if (product == null)
                {
                    Console.WriteLine("Product not found.");
                }
                return product;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error while retrieving product: {ex.Message}");
                return null;
            }
        }

        // Retrieve all products
        public List<Product> GetAllProducts()
        {
            try
            {
                return _productRepository.Get_All();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error while retrieving products: {ex.Message}");
                return new List<Product>();
            }
        }

        // Update an existing product
        public void UpdateProduct(Product product)
        {
            try
            {
                if (!_productRepository.EntityExists(product.Id))
                {
                    Console.WriteLine("Product does not exist.");
                    return;
                }

                _productRepository.Update(product);
                Console.WriteLine("Product updated successfully.");

                // Notify subscribers that a new product has been added
                ProductAdded?.Invoke(product);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error while updating product: {ex.Message}");
            }
        }

        // Delete a product by ID
        public void DeleteProduct(string id)
        {
            try
            {
                if (!_productRepository.EntityExists(id))
                {
                    Console.WriteLine("Product does not exist.");
                    return;
                }

                _productRepository.Delete(id);
                Console.WriteLine("Product deleted successfully.");

               
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error while deleting product: {ex.Message}");
            }
        }


        public List<Product> SearchProducts(string keyword)
        {
            try
            {
                // Calling the asynchronous SearchAsync method synchronously
                return _product.Search(keyword);
            }
            catch (AggregateException ae)
            {
                foreach (var ex in ae.InnerExceptions)
                {
                    Console.WriteLine($"Error while searching for products: {ex.Message}");
                }
                return new List<Product>();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error while searching for products: {ex.Message}");
                return new List<Product>();
            }
        }





    }
}
