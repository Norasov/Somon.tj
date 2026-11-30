using Application.Interfaces.Repositories;
using Domain.Models;
using Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repositories;

public class CityRepository(AppDbContext context) : ICityRepository
{
    private readonly AppDbContext _context = context;

    public async Task<bool> AddCityAsync(City city)
    {
        _context.Cities.Add(city);
        return await _context.SaveChangesAsync() > 0;
    }

    public async Task<bool> CityExistsAsync(int id)
    {
        return await _context.Cities.AnyAsync(c => c.Id == id);
    }

    public async Task<bool> CityHasAdsAsync(int id)
    {
        return await _context.Ads.AnyAsync(a => a.CityId == id);
    }

    public async Task<bool> CityNameExistsAsync(string name, int? excludeId = null)
    {
        return await _context.Cities
            .AnyAsync(c => c.Name.ToLower() == name.ToLower() && (excludeId == null || c.Id != excludeId));
    }

    public async Task<bool> DeleteCityAsync(City city)
    {
        _context.Cities.Remove(city);
        return await _context.SaveChangesAsync() > 0;
    }

    public async Task<List<City>> GetCitiesAsync()
    {
        return await _context.Cities.AsNoTracking().OrderBy(c => c.Name).ToListAsync();
    }

    public async Task<City?> GetCityAsync(int id)
    {
        return await _context.Cities.FindAsync(id);
    }

    public async Task<bool> UpdateCityAsync(City city)
    {
        _context.Cities.Update(city);
        return await _context.SaveChangesAsync() > 0;
    }
}
