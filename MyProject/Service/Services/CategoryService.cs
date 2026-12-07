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
            if (string.IsNullOrWhiteSpace(category.Name))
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
                throw new Exception("Category can not be delete");
            }
            _categoryRepo.DeleteCategoryById(id);
        }


        public List<Category> GetAllCategories()
        {
            return _categoryRepo.GetAllCategories();
        }

        public Category GetCategoryById(int id)
        {
            return _categoryRepo.GetCategoryById(id);
        }

        public List<Category> SearchCategoriesByName(string name)
        {
            if (string.IsNullOrWhiteSpace(name))
            {
                throw new Exception("Name cannot be empty");
            }
            return _categoryRepo.SearchCategoriesByName(name);
        }

        public List<Category> SortCategoryByName()
        {
            return _categoryRepo.SortCategoryByName();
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
