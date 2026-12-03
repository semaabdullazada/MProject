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

        public List<Product> GetProductsByCategoryId(int categoryId)
        {
            return _context.Products.
                Where(p=>p.Category.Id == categoryId)
                .ToList();
        }
    }
}
