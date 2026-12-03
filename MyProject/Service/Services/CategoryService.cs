using Domain.Models;
using Repository.Repositories.IRepositories;
using Service.Services.IServices;

namespace Service.Services
{
    public class CategoryService : ICategoryService
    {
        private readonly ICategoryRepo _categoryRepo;
        private readonly IProductRepo _productRepo;
        public void CreateCategory(Category category)
        {
            if (string.IsNullOrEmpty(category.Name))
            {
                throw new Exception("Category name cannot be empty");
            }

            _categoryRepo.CreateCategory(category);

        }

        public CategoryService (ICategoryRepo category, IProductRepo productRepo)
        {
            _categoryRepo = category;
            _productRepo = productRepo;
        }

        
        public void DeleteCategoryById(int id)
        {
            var product = _productRepo.GetProductsByCategoryId(id);

            if (product.Any())
            {
                throw new Exception("Category siline bilmez");
            }
            _categoryRepo.DeleteCategoryById(id);
        }


        public List<Category> GetAllCategories()
        {
            throw new NotImplementedException();
        }

        public Category GetCategoryById(int id)
        {
            throw new NotImplementedException();
        }

        public List<Category> SearchCategoriesByName(string name)
        {
            throw new NotImplementedException();
        }

        public List<Category> SortCategoryByName()
        {
            throw new NotImplementedException();
        }

        public void UpdateCategory(Category category)
        {
            if (string.IsNullOrWhiteSpace(category.Name))
            {
                throw new Exception("Category name cannot be empty");
            }
            _categoryRepo.UpdateCategory(category);
        }
    }
}
