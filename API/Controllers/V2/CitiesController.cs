using API.Extensions;
using Application.DTOs.CityDtos;
using Application.Interfaces.Services;
using Application.Responses;
using Asp.Versioning;
using Microsoft.AspNetCore.Mvc;

namespace API.Controllers.V2;

[ApiController]
[ApiVersion("2.0")]
[Route("api/v{version:apiVersion}/[controller]")]
public class CitiesController(ICityService service) : ControllerBase
{
    private readonly ICityService _service = service;

    [HttpGet]
    public async Task<IActionResult> GetCities()
    {
        var cities = await _service.GetCitiesAsync();
        if(!cities.Success)
            return this.ToActionResult(cities);

        var dataCities = cities.Data!
            .Select(c => new CityV2Dto {Id = c.Id, Title = c.Name})
            .ToList();
        
        return this.ToActionResult(
            GenericResponse<List<CityV2Dto>>.Ok(dataCities, cities.Message, cities.Code));
    }

    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetCity(int id)
    {
        var city = await _service.GetCityAsync(id);
        if(!city.Success)
            return this.ToActionResult(city);
        
        var dataCity = new CityV2Dto {Id = city.Data!.Id, Title = city.Data.Name};

        return this.ToActionResult(
            GenericResponse<CityV2Dto>.Ok(dataCity, city.Message, city.Code));
    }

    [HttpPost]
    public async Task<IActionResult> AddCity(SaveCityV2Dto dto)
    {
        var add = await _service.AddCityAsync(new CreateCityDto { Name = dto.Title });
        return this.ToActionResult(add);
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> UpdateCity(SaveCityV2Dto dto, int id)
    {
        var update = await _service.UpdateCityAsync(new UpdateCityDto { Name = dto.Title }, id);
        return this.ToActionResult(update);
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> DeleteCity(int id)
    {
        var delete = await _service.DeleteCityAsync(id);
        return this.ToActionResult(delete);
    }
}