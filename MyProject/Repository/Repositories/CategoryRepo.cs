
using Domain.Models;
using Repository.Data;
using Repository.Repositories.IRepositories;


namespace Repository.Repositories
{
    public class CategoryRepo : ICategoryRepo
    {
        private readonly AppDbContext _context;

        public CategoryRepo(AppDbContext context)
        {
            _context = context;
        }

        public void CreateCategory(Category category)
        {
            category.Id = _context.GenerateCategoryId();
            _context.Categories.Add(category);
        }

        public void DeleteCategoryById(int id)
        {
            var category = GetCategoryById(id);

            if (category != null)
            {
                _context.Categories.Remove(category);
            }
        }

        public List<Category> GetAllCategories()
        {
            return _context.Categories.ToList();
        }

        public Category? GetCategoryById(int id)
        {
            var category = _context.Categories
                .FirstOrDefault(c => c.Id == id);

            return category;
        }

        public List<Category> SearchCategoriesByName(string name)
        {
            return _context.Categories
                .Where(c => c.Name.Contains(name, StringComparison.OrdinalIgnoreCase))
                .ToList();
        }

        public List<Category> SortCategoryByName()
        {
            return _context.Categories
                .OrderBy(c => c.Name)
                .ToList();
        }

        public void UpdateCategory(Category category)
        {
            var existing = GetCategoryById(category.Id);

            if (existing != null)
            {
                existing.Name = category.Name;
            }
        }
    }
}