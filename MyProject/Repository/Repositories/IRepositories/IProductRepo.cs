using Domain.Models;

namespace Repository.Repositories.IRepositories
{
    public interface IProductRepo
    {
        List <Product> GetProductsByCategoryId(int categoryId);
    }
}
