using Domain.Models;
using Repository.Repositories.IRepositories;
using Service.Services.IServices;

namespace Service.Services
{
    public class CategoryService : ICategoryService
    {
        private readonly ICategoryRepo _categoryRepo;
        private readonly IProductRepo _productRepo;

        public CategoryService(ICategoryRepo category, IProductRepo productRepo)
        {
            _categoryRepo = category;
            _productRepo = productRepo;
        }

        public void CreateCategory(Category category)
        {
            if (string.IsNullOrWhiteSpace(category.Name))
            {
                throw new Exception("Category name cannot be empty");
            }

            if (category.Name.Any(c => !char.IsLetter(c) && c != ' '))
            {
                throw new Exception("Category name must contain only letters");
            }

            if (_categoryRepo.GetAllCategories().Any(c =>
                c.Name.Equals(category.Name, StringComparison.OrdinalIgnoreCase)))
            {
                throw new Exception("Category with this name already exists");
            }
            category.Name = category.Name.Trim();

            while (category.Name.Contains("  "))
            {
                category.Name = category.Name.Replace("  ", " ");
            }
            _categoryRepo.CreateCategory(category);
        }
        public void DeleteCategoryById(int id)
        {
            GetCategoryById(id);

            var products = _productRepo.GetProductsByCategoryId(id);

            if (products.Any())
            {
                throw new Exception("Category cannot be deleted because it has products");
            }

            _categoryRepo.DeleteCategoryById(id);
        }

        public List<Category> GetAllCategories()
        {
            return _categoryRepo.GetAllCategories();
        }

        public Category GetCategoryById(int id)
        {
            if (id <= 0)
            {
                throw new Exception("Category ID must be greater than zero");
            }

            var category = _categoryRepo.GetCategoryById(id);

            if (category == null)
            {
                throw new Exception("Category not found");
            }

            return category;
        }

        public List<Category> SearchCategoriesByName(string name)
        {
            if (string.IsNullOrWhiteSpace(name))
            {
                throw new Exception("Search cannot be empty");
            }
            name = name.Trim();
            return GetAllCategories().Where(c => c.Name.ToLower().Contains(name.ToLower())).ToList();
        }
        public List<Category> SortCategoryByName()
        {
            return _categoryRepo.SortCategoryByName();
        }

        public void UpdateCategory(Category category)
        {
            GetCategoryById(category.Id);

            if (string.IsNullOrWhiteSpace(category.Name))
            {
                throw new Exception("Category name cannot be empty");
            }

            category.Name = category.Name.Trim();

            if (category.Name.Any(c => !char.IsLetter(c) && c != ' '))
            {
                throw new Exception("Category name must contain only letters");
            }
            category.Name = category.Name.Trim();

            while (category.Name.Contains("  "))
            {
                category.Name = category.Name.Replace("  ", " ");
            }

            _categoryRepo.UpdateCategory(category);
        }
    }
}