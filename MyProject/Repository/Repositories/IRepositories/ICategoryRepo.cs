using Domain.Models;

namespace Repository.Repositories.IRepositories
{
    public interface ICategoryRepo
    {
        public void CreateCategory(Category category);
        public void UpdateCategory(Category category);
        public void DeleteCategoryById(int id);
        public Category? GetCategoryById(int id);
        List<Category> SortCategoryByName() ;
        List<Category> SearchCategoriesByName(string name) ;
        List<Category> GetAllCategories() ;
    }
}
