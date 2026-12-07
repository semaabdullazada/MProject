using Domain.Models;

namespace Repository.Data
{
    public class AppDbContext
    {
        public List<Category> Categories { get; set; }
        public List<Product> Products { get; set; } = new List<Product>();

        private int _categoryId = 1;
        private int _productId = 1;

        public AppDbContext()
        {
            Categories = new List<Category>();
            Products = new List<Product>();
        }

        public int GenerateCategoryId()
        {
            return _categoryId++;
        }

        public int GenerateProductId()
        {
            return _productId++;
        }
    }
}