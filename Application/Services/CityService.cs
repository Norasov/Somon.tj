using Application.DTOs.CityDtos;
using Application.Interfaces.Repositories;
using Application.Interfaces.Services;
using Application.Mappings;
using Application.Responses;
using Domain.Models;

namespace Application.Services;

public class CityService(ICityRepository repository) : ICityService
{
    private readonly ICityRepository _repository = repository;

    public async Task<GenericResponse<bool>> AddCityAsync(CreateCityDto createCityDto)
    {
        var name = createCityDto.Name.Trim();

        if (await _repository.CityNameExistsAsync(name))
            return GenericResponse<bool>.Fail("Город с таким названием уже существует.", 409);

        City city = new()
        {
            Name = name
        };

        var add = await _repository.AddCityAsync(city);
        if (!add)
            return GenericResponse<bool>.Fail("Не удалось добавить.");

        return GenericResponse<bool>.Ok(add, "Created", 201);
    }

    public async Task<GenericResponse<bool>> DeleteCityAsync(int id)
    {
        var city = await _repository.GetCityAsync(id);
        if (city is null)
            return GenericResponse<bool>.Fail("Нет города с таким идентификатором.", 404);

        if (await _repository.CityHasAdsAsync(id))
            return GenericResponse<bool>.Fail("Нельзя удалить город, в котором есть объявления.", 409);

        var deleted = await _repository.DeleteCityAsync(city);
        if (!deleted)
            return GenericResponse<bool>.Fail("Не удалось удалить.");

        return GenericResponse<bool>.Ok(deleted);
    }

    public async Task<GenericResponse<List<CityDto>>> GetCitiesAsync()
    {
        var cities = await _repository.GetCitiesAsync();

        return GenericResponse<List<CityDto>>.Ok(cities.Select(c => c.ToDto()).ToList());
    }

    public async Task<GenericResponse<CityDto>> GetCityAsync(int id)
    {
        var city = await _repository.GetCityAsync(id);
        if (city is null)
            return GenericResponse<CityDto>.Fail("Нет города с таким идентификатором.", 404);

        return GenericResponse<CityDto>.Ok(city.ToDto());
    }

    public async Task<GenericResponse<bool>> UpdateCityAsync(UpdateCityDto updateCityDto, int id)
    {
        var update = await _repository.GetCityAsync(id);
        if (update is null)
            return GenericResponse<bool>.Fail("Нет города с таким идентификатором.", 404);

        var name = updateCityDto.Name.Trim();

        if (await _repository.CityNameExistsAsync(name, id))
            return GenericResponse<bool>.Fail("Город с таким названием уже существует.", 409);

        update.Name = name;

        var updated = await _repository.UpdateCityAsync(update);
        if (!updated)
            return GenericResponse<bool>.Fail("Не удалось обновить.");

        return GenericResponse<bool>.Ok(updated);
    }
}
