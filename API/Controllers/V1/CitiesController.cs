using API.Extensions;
using Application.DTOs.CityDtos;
using Application.Interfaces.Services;
using Asp.Versioning;
using Microsoft.AspNetCore.Mvc;

namespace API.Controllers.V1;

[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/[controller]")]
public class CitiesController(ICityService service) : ControllerBase
{
    private readonly ICityService _service = service;

    [HttpGet]
    public async Task<IActionResult> GetCities()
    {
        var cities = await _service.GetCitiesAsync();
        return this.ToActionResult(cities);
    }

    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetCity(int id)
    {
        var city = await _service.GetCityAsync(id);
        return this.ToActionResult(city);
    }

    [HttpPost]
    public async Task<IActionResult> AddCity(CreateCityDto createCityDto)
    {
        var add = await _service.AddCityAsync(createCityDto);
        return this.ToActionResult(add);
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> UpdateCity(UpdateCityDto updateCityDto, int id)
    {
        var update = await _service.UpdateCityAsync(updateCityDto, id);
        return this.ToActionResult(update);
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> DeleteCity(int id)
    {
        var delete = await _service.DeleteCityAsync(id);
        return this.ToActionResult(delete);
    }
}
