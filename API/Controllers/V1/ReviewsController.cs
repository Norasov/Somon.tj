using API.Extensions;
using Application.DTOs.ReviewDtos;
using Application.Interfaces.Services;
using Asp.Versioning;
using Domain.Filters;
using Microsoft.AspNetCore.Mvc;

namespace API.Controllers.V1;

[ApiController]
[ApiVersion("1.0")]
[ApiVersion("2.0")]
[Route("api/v{version:apiVersion}/[controller]")]
public class ReviewsController(IReviewService service) : ControllerBase
{
    private readonly IReviewService _service = service;

    [HttpGet("ad/{adId:int}")]
    public async Task<IActionResult> GetReviews(int adId, [FromQuery] ReviewFilter filter)
    {
        var reviews = await _service.GetReviewsAsync(adId, filter);
        return this.ToActionResult(reviews);
    }

    [HttpPost]
    public async Task<IActionResult> AddReview(CreateReviewDto createReviewDto)
    {
        var add = await _service.AddReviewAsync(createReviewDto);
        return this.ToActionResult(add);
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> DeleteReview(int id)
    {
        var delete = await _service.DeleteReviewAsync(id);
        return this.ToActionResult(delete);
    }

    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetReview(int id)
    {
        var review = await _service.GetReviewAsync(id);
        return this.ToActionResult(review);
    }

    [HttpGet("ad/{adId:int}/rating")]
    public async Task<IActionResult> GetAdRating(int adId)
    {
        var rating = await _service.GetAdRatingAsync(adId);
        return this.ToActionResult(rating);
    }
}
