using Application.DTOs.CityDtos;
using Application.Responses;

namespace Application.Interfaces.Services;

public interface ICityService
{
    Task<GenericResponse<bool>> AddCityAsync(CreateCityDto createCityDto);
    Task<GenericResponse<bool>> UpdateCityAsync(UpdateCityDto updateCityDto, int id);
    Task<GenericResponse<bool>> DeleteCityAsync(int id);
    Task<GenericResponse<List<CityDto>>> GetCitiesAsync();
    Task<GenericResponse<CityDto>> GetCityAsync(int id);
}
