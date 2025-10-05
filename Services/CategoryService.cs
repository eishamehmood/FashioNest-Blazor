using System;
using System.Collections.Generic;
using Blazor.Model;

namespace Blazor.Services
{
    public class CategoryService
    {
        private readonly DapperRepository<Category> _categoryRepository;

        public CategoryService()
        {
            _categoryRepository = new DapperRepository<Category>();
        }

        // Create a new category
        public void CreateCategory(Category category)
        {
            try
            {
                _categoryRepository.Add(category);
                Console.WriteLine("Category added successfully.");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error adding category: {ex.Message}");
            }
        }

        // Read all categories
        public List<Category> GetAllCategories()
        {
            try
            {
                return _categoryRepository.Get_All();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error fetching categories: {ex.Message}");
                return new List<Category>();
            }
        }

        // Read a category by ID
        public Category GetCategoryById(string id)
        {
            try
            {
                return _categoryRepository.GetBy_ID(id);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error fetching category by ID: {ex.Message}");
                return null;
            }
        }

        // Update an existing category
        public void UpdateCategory(Category category)
        {
            try
            {
                if (_categoryRepository.EntityExists(category.Id))
                {
                    _categoryRepository.Update(category);
                    Console.WriteLine("Category updated successfully.");
                }
                else
                {
                    Console.WriteLine("Error: Category does not exist.");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error updating category: {ex.Message}");
            }
        }

        // Delete a category by ID
        public void DeleteCategory(string id)
        {
            try
            {
                if (_categoryRepository.EntityExists(id))
                {
                    _categoryRepository.Delete(id);
                    Console.WriteLine("Category deleted successfully.");
                }
                else
                {
                    Console.WriteLine("Error: Category does not exist.");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error deleting category: {ex.Message}");
            }
        }
    }
}
