using Domain.Models;
using Repository.Repositories.IRepositories;
using Service.Helpers.Constants;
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
                throw new Exception(Messages.CategoryNameEmpty);
            }

            if (category.Name.Any(c => !char.IsLetter(c) && c != ' '))
            {
                throw new Exception(Messages.CategoryNameInvalid);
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
                throw new Exception(Messages.CategoryHasProducts);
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
                throw new Exception(Messages.InvalidCategoryId);
            }

            var category = _categoryRepo.GetCategoryById(id);

            if (category == null)
            {
                throw new Exception(Messages.CategoryNotFound);
            }

            return category;
        }

        public List<Category> SearchCategoriesByName(string name)
        {
            if (string.IsNullOrWhiteSpace(name))
            {
                throw new Exception(Messages.SearchNameEmpty);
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
                throw new Exception(Messages.CategoryNameEmpty);
            }

            category.Name = category.Name.Trim();

            if (category.Name.Any(c => !char.IsLetter(c) && c != ' '))
            {
                throw new Exception(Messages.CategoryNameInvalid);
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