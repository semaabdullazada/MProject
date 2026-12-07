using Domain.Models;
using Repository.Repositories.IRepositories;
using Service.Services.IServices;

namespace Service.Services
{
    public class ProductService : IProductService
    {
        private readonly IProductRepo _productRepo;
        private readonly ICategoryRepo _categoryRepo;

        public ProductService(IProductRepo productRepo, ICategoryRepo categoryRepo)
        {
            _productRepo = productRepo;
            _categoryRepo = categoryRepo;
        }

        public void CreateProduct(Product product)
        {
            if (string.IsNullOrWhiteSpace(product.Name))
            {
                throw new Exception("Product name cannot be empty");
            }

            if (product.Count < 0)
            {
                throw new Exception("Product count cannot be negative");
            }

            if (product.Price < 0)
            {
                throw new Exception("Product price cannot be negative");
            }

            if (product.Category == null)
            {
                throw new Exception("Category cannot be null");
            }

            var category = _categoryRepo.GetCategoryById(product.Category.Id);

            product.Category = category;

            _productRepo.CreateProduct(product);
        }

        public void DeleteProductById(int id)
        {
            _productRepo.DeleteProduct(id);
        }

        public List<Product> FilterProductsByCategoryName(string categoryName)
        {
            if (string.IsNullOrWhiteSpace(categoryName))
            {
                throw new Exception("Category name cannot be empty");
            }

            return _productRepo.FilterProductsByCategoryName(categoryName);
        }

        public List<Product> GetAllProducts()
        {
            return _productRepo.GetAllProducts();
        }

        public Product GetProductById(int id)
        {
            return _productRepo.GetProductById(id);
        }

        public List<Product> SearchProductsByName(string name)
        {
            if (string.IsNullOrWhiteSpace(name))
            {
                throw new Exception("Search name cannot be empty");
            }

            return _productRepo.SearchProductsByName(name);
        }

        public List<Product> SortProductsByPrice()
        {
            return _productRepo.SortProductsByPrice();
        }

        public void UpdateProduct(Product product)
        {
            if (string.IsNullOrWhiteSpace(product.Name))
            {
                throw new Exception("Product name cannot be empty");
            }

            if (product.Count < 0)
            {
                throw new Exception("Product count cannot be negative");
            }

            if (product.Price < 0)
            {
                throw new Exception("Product price cannot be negative");
            }

            if (product.Category == null)
            {
                throw new Exception("Category cannot be null");
            }

            _productRepo.GetProductById(product.Id);

            var category = _categoryRepo.GetCategoryById(product.Category.Id);

            product.Category = category;

            _productRepo.UpdateProduct(product);
        }
    }
}