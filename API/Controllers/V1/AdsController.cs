using API.Extensions;
using Application.DTOs.AdDtos;
using Application.Interfaces.Services;
using Asp.Versioning;
using Domain.Filters;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace API.Controllers.V1;

[ApiController]
[ApiVersion("1.0")]
[ApiVersion("2.0")]
[Route("api/v{version:apiVersion}/[controller]")]
public class AdsController(IAdService service) : ControllerBase
{
    private readonly IAdService _service = service;

    [HttpGet]
    public async Task<IActionResult> GetAds([FromQuery] AdFilter filter)
    {
        var ads = await _service.GetAdsAsync(filter);
        return this.ToActionResult(ads);
    }

    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetAd(int id)
    {
        var ad = await _service.GetAdAsync(id);
        return this.ToActionResult(ad);
    }

    [Authorize]
    [HttpPost]
    public async Task<IActionResult> AddAd(CreateAdDto createAdDto)
    {
        var add = await _service.AddAdAsync(createAdDto);
        return this.ToActionResult(add);
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> UpdateAd(UpdateAdDto updateAdDto, int id)
    {
        var update = await _service.UpdateAdAsync(updateAdDto, id);
        return this.ToActionResult(update);
    }

    [HttpPatch("{id:int}/status")]
    public async Task<IActionResult> PatchAd(ChangeAdStatusDto changeAdStatusDto, int id)
    {
        var patch = await _service.PatchAdAsync(changeAdStatusDto, id);
        return this.ToActionResult(patch);
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> DeleteAd(int id)
    {
        var delete = await _service.DeleteAdAsync(id);
        return this.ToActionResult(delete);
    }

    [HttpGet("by-seller")]
    public async Task<IActionResult> GetAdsBySeller([FromQuery] SellerAdFilter filter)
    {
        var ads = await _service.GetAdsBySellerAsync(filter);
        return this.ToActionResult(ads);
    }

    [HttpGet("popular")]
    public async Task<IActionResult> GetPopularAds([FromQuery] int count = 10)
    {
        var ads = await _service.GetPopularAdsAsync(count);
        return this.ToActionResult(ads);
    }
}
