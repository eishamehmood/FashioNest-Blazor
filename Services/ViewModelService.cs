using Blazor.Model;

namespace Blazor.Services
{
    public class ViewModelService
    {
        public Product CurrentProduct { get; set; }
        public ViewModel ViewModel { get; private set; }
        private List<Product> _filteredProducts;
        private DapperRepository<Product> _dapperRepository;
        private DapperRepository<Category> _catDapper;

        public ViewModelService()
        {
            // Initialize repositories
            _dapperRepository = new DapperRepository<Product>();
            _catDapper = new DapperRepository<Category>();

            // Fetch data and initialize ViewModel
            ViewModel = new ViewModel
            {
                Products = _dapperRepository.Get_All(),
                Categories = _catDapper.Get_All()
            };
            // Initialize the filtered list with "UNSTITCHED" category
            _filteredProducts = FilterProductsByCategory("UNSTITCHED");
        }


        // Method to filter products by category
        public List<Product> FilterProductsByCategory(string categoryType)
        {
            return ViewModel.Products.Where(p => p.Type == categoryType).ToList();
        }

        // Method to update the filtered products based on a category
        public void UpdateFilteredProducts(string categoryType)
        {
            _filteredProducts = FilterProductsByCategory(categoryType);
        }
        public List<Product> GetProducts()
        {
            return ViewModel.Products;
        }

        public List<Category> GetCategories()
        {
            return ViewModel.Categories;
        }

        // Explicit getter for the filtered products
        public List<Product> FilteredProducts
        {
            get { return _filteredProducts; }
        }



    }
}
