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
            ValidateProduct(product);

            _productRepo.CreateProduct(product);
        }

        public void DeleteProductById(int id)
        {
            GetProductById(id);

            _productRepo.DeleteProduct(id);
        }

        public List<Product> FilterProductsByCategoryName(string categoryName)
        {
            if (string.IsNullOrWhiteSpace(categoryName))
            {
                throw new Exception("Category name cannot be empty");
            }

            return _productRepo.FilterProductsByCategoryName(categoryName.Trim());
        }

        public List<Product> GetAllProducts()
        {
            return _productRepo.GetAllProducts();
        }

        public Product GetProductById(int id)
        {
            var product = _productRepo.GetProductById(id);

            if (product == null)
            {
                throw new Exception("Product not found");
            }

            return product;
        }

        public List<Product> SearchProductsByName(string name)
        {
            if (string.IsNullOrWhiteSpace(name))
            {
                throw new Exception("Search name cannot be empty");
            }

            return _productRepo.SearchProductsByName(name.Trim());
        }

        public List<Product> SortProductsByPrice()
        {
            return _productRepo.SortProductsByPrice();
        }

        public void UpdateProduct(Product product)
        {
            GetProductById(product.Id);

            ValidateProduct(product);

            _productRepo.UpdateProduct(product);
        }

        private void ValidateProduct(Product product)
        {
            if (string.IsNullOrWhiteSpace(product.Name))
            {
                throw new Exception("Product name cannot be empty");
            }

            product.Name = product.Name.Trim();

            if (product.Name.Any(c => !char.IsLetter(c) && c != ' '))
            {
                throw new Exception("Product name must contain only letters");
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
                throw new Exception("Category is required");
            }

            var category = _categoryRepo.GetCategoryById(product.Category.Id);

            if (category == null)
            {
                throw new Exception("Category not found");
            }

            product.Category = category;
        }
    }
}