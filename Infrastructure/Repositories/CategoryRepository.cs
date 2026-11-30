using Application.Interfaces.Repositories;
using Domain.Models;
using Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repositories;

public class CategoryRepository(AppDbContext context) : ICategoryRepository
{
    private readonly AppDbContext _context = context;

    public async Task<bool> AddCategoryAsync(Category category)
    {
        _context.Categories.Add(category);
        return await _context.SaveChangesAsync() > 0;
    }

    public async Task<bool> CategoryExistsAsync(int id)
    {
        return await _context.Categories.AnyAsync(c => c.Id == id);
    }

    public async Task<bool> CategoryHasAdsAsync(int id)
    {
        return await _context.Ads.AnyAsync(a => a.CategoryId == id);
    }

    public async Task<bool> CategoryHasChildrenAsync(int id)
    {
        return await _context.Categories.AnyAsync(c => c.ParentCategoryId == id);
    }

    public async Task<bool> DeleteCategoryAsync(Category category)
    {
        _context.Categories.Remove(category);
        return await _context.SaveChangesAsync() > 0;
    }

    public async Task<List<Category>> GetCategoriesAsync()
    {
        return await _context.Categories.AsNoTracking().OrderBy(c => c.Name).ToListAsync();
    }

    public async Task<Category?> GetCategoryAsync(int id)
    {
        return await _context.Categories.FindAsync(id);
    }

    public async Task<bool> UpdateCategoryAsync(Category category)
    {
        _context.Categories.Update(category);
        return await _context.SaveChangesAsync() > 0;
    }
}
