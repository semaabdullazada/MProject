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

            categoryName = categoryName.Trim();

            while (categoryName.Contains("  "))
            {
                categoryName = categoryName.Replace("  ", " ");
            }

            return _productRepo.FilterProductsByCategoryName(categoryName.Trim());
        }

        public List<Product> GetAllProducts()
        {
            return _productRepo.GetAllProducts();
        }

        public Product GetProductById(int id)
        {
            if (id <= 0)
            {
                throw new Exception("Product ID must be greater than zero");
            }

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

            name = name.Trim();

            while (name.Contains("  "))
            {
                name = name.Replace("  ", " ");
            }

            return _productRepo.SearchProductsByName(name);
        }

        public List<Product> SortProductsByPrice()
        {
            return _productRepo.SortProductsByPrice();
        }

        public void UpdateProduct(Product product)
        {
            Product existingProduct = GetProductById(product.Id);
            ValidateProduct(product);

            product.CreatedDate = existingProduct.CreatedDate;

            _productRepo.UpdateProduct(product);
        }

        private void ValidateProduct(Product product)
        {
            if (product.Name.Any(c => !char.IsLetterOrDigit(c) && c != ' '))
            {
                throw new Exception("Product name must contain only letters and digits");
            }

            if (_productRepo.GetAllProducts().Any(p =>p.Name.ToLower() == product.Name.ToLower() && p.Id != product.Id))
            {
                throw new Exception("Product already exists");
            }

            if (product.Count < 0)
            {
                throw new Exception("Product count cannot be negative");
            }
            if (string.IsNullOrWhiteSpace(product.Name))
            {
                throw new Exception("Product name cannot be empty");
            }

            product.Name = product.Name.Trim();

            while (product.Name.Contains("  "))
            {
                product.Name = product.Name.Replace("  ", " ");
            }

            if (product.Name.Any(c => !char.IsLetterOrDigit(c) && c != ' '))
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

            if (product.Category.Id <= 0)
            {
                throw new Exception("Invalid category ID");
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