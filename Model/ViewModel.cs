
namespace Blazor.Model
{
    public class ViewModel
    {
        public List<Product> Products { get; set; }
        public List<Category> Categories { get; set; }

        public ViewModel()
        {
            Products = new List<Product>();
            Categories = new List<Category>();
        }
    }
}
