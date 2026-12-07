using Domain.Models;
//using Repository.Repositories.IRepositories;

namespace Service.Services.IServices
{
    public interface ICategoryService
    {
        

        void CreateCategory(Category category);
        void UpdateCategory(Category category);
        void DeleteCategoryById(int id);
        Category GetCategoryById(int id);
        List<Category> SortCategoryByName();
        List<Category> SearchCategoriesByName(string name);
        List<Category> GetAllCategories();
    }
}

