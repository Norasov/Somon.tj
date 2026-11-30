using Domain.Models;

namespace Application.Interfaces.Repositories;

public interface ICityRepository
{
    Task<bool> AddCityAsync(City city);
    Task<bool> UpdateCityAsync(City city);
    Task<bool> DeleteCityAsync(City city);
    Task<List<City>> GetCitiesAsync();
    Task<City?> GetCityAsync(int id);
    Task<bool> CityExistsAsync(int id);
    Task<bool> CityNameExistsAsync(string name, int? excludeId = null);
    Task<bool> CityHasAdsAsync(int id);
}
