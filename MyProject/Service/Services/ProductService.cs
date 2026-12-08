using Domain.Models;
using Repository.Repositories.IRepositories;
using Service.Services.IServices;
using Service.Helpers.Constants;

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
                throw new Exception(Messages.CategoryNameEmpty);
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
                throw new Exception(Messages.InvalidProductId);
            }

            var product = _productRepo.GetProductById(id);

            if (product == null)
            {
                throw new Exception(Messages.ProductNotFound);
            }

            return product;
        }

        public List<Product> SearchProductsByName(string name)
        {
            if (string.IsNullOrWhiteSpace(name))
            {
                throw new Exception(Messages.SearchNameEmpty);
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
                throw new Exception(Messages.ProductNameInvalid);
            }

            if (_productRepo.GetAllProducts().Any(p =>p.Name.ToLower() == product.Name.ToLower() && p.Id != product.Id))
            {
                throw new Exception(Messages.ProductAlreadyExists);
            }

            if (product.Count < 0)
            {
                throw new Exception("Product count cannot be negative");
            }
            if (string.IsNullOrWhiteSpace(product.Name))
            {
                throw new Exception(Messages.ProductNameInvalid);
            }

            product.Name = product.Name.Trim();

            while (product.Name.Contains("  "))
            {
                product.Name = product.Name.Replace("  ", " ");
            }

            if (product.Name.Any(c => !char.IsLetterOrDigit(c) && c != ' '))
            {
                throw new Exception(Messages.ProductNameInvalid);
            }

            if (product.Count < 0)
            {
                throw new Exception(Messages.NegativeCount);
            }

            if (product.Price < 0)
            {
                throw new Exception(Messages.NegativePrice);
            }

            if (product.Category == null)
            {
                throw new Exception(Messages.CategoryRequired);
            }

            if (product.Category.Id <= 0)
            {
                throw new Exception(Messages.InvalidCategoryId);
            }

            var category = _categoryRepo.GetCategoryById(product.Category.Id);

            if (category == null)
            {
                throw new Exception(Messages.CategoryNotFound);
            }

            product.Category = category;
        }
    }
}