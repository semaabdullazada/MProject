using Domain.Models;

namespace Repository.Repositories.IRepositories
{
    public interface IProductRepo
    {   
        void CreateProduct (Product product);
        void UpdateProduct (Product product);
        void DeleteProduct (int id);
        Product? GetProductById (int id);
        List<Product> SearchProductsByName(string name);

        List<Product> FilterProductsByCategoryName(string categoryName);
        List<Product> SortProductsByPrice();
        List<Product> GetAllProducts();

        List<Product> GetProductsByCategoryId(int categoryId);

    }
}
