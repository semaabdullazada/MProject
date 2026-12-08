using Domain.Models;
using Repository.Data;
using Repository.Repositories.IRepositories;

namespace Repository.Repositories
{
    public class ProductRepo : IProductRepo
    {
        private readonly AppDbContext _context;
        public ProductRepo(AppDbContext context)
        {
            _context = context;
        }

        public void CreateProduct(Product product)
        {
            product.Id = _context.GenerateProductId();
            _context.Products.Add(product);
        }

        public void DeleteProduct(int id)
        {
            var product = _context.Products
      .FirstOrDefault(p => p.Id == id);

            if (product == null)
            {
                throw new Exception("Product not found");
            }

            _context.Products.Remove(product);
        }

        public List<Product> FilterProductsByCategoryName(string categoryName)
        {
            return _context.Products
        .Where(p => p.Category.Name.Equals(
            categoryName,
            StringComparison.OrdinalIgnoreCase))
        .ToList();

        }

        public List<Product> GetAllProducts()
        {
            return _context.Products.ToList();
        }

        public Product? GetProductById(int id)
        {
            var product = _context.Products
                .FirstOrDefault(p => p.Id == id);

            if (product == null)
            {
                throw new Exception("Product not found");
            }

            return product;
        }

        public List<Product> GetProductsByCategoryId(int categoryId)
        {
            return _context.Products
      .Where(p => p.Category.Id == categoryId)
      .ToList();
        }

        public List<Product> SearchProductsByName(string name)
        {
            return _context.Products
       .Where(p => p.Name.Contains(
           name,
           StringComparison.OrdinalIgnoreCase))
       .ToList();
        }

        public List<Product> SortProductsByPrice()
        {
            return _context.Products
        .OrderBy(p => p.Price)
        .ToList();
        }

        public void UpdateProduct(Product product)
        {
            var existing = _context.Products
        .FirstOrDefault(p => p.Id == product.Id);

            if (existing == null)
            {
                throw new Exception("Product not found");
            }

            existing.Name = product.Name;
            existing.Count = product.Count;
            existing.Price = product.Price;
            existing.Category = product.Category;
        }

        //public List<Product> GetProductsByCategoryId(int categoryId)
        //{
        //    return _context.Products.
        //        Where(p=>p.Category.Id == categoryId)
        //        .ToList();
        //}
    }
}
