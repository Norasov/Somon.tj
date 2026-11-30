using Domain.Models;

namespace Application.Interfaces.Repositories;

public interface ICategoryRepository
{
    Task<bool> AddCategoryAsync(Category category);
    Task<bool> UpdateCategoryAsync(Category category);
    Task<bool> DeleteCategoryAsync(Category category);
    Task<List<Category>> GetCategoriesAsync();
    Task<Category?> GetCategoryAsync(int id);
    Task<bool> CategoryExistsAsync(int id);
    Task<bool> CategoryHasChildrenAsync(int id);
    Task<bool> CategoryHasAdsAsync(int id);
}
