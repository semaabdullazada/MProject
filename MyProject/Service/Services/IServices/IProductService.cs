using Domain.Models;
using System.Reflection.Metadata;

namespace Service.Services.IServices
{
    public interface IProductService
    {
        void CreateProduct(Product product);
        void UpdateProduct(Product product);
        void DeleteProductById(int id);
        Product GetProductById(int id);
        List<Product> SearchProductsByName(string name);
        List<Product> FilterProductsByCategoryName(string categoryName);
        List<Product> SortProductsByPrice();
        List<Product> GetAllProducts();
    }
}