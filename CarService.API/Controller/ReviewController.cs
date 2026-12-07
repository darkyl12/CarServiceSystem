using CarService.Application.DTOs.Review;
using CarService.Application.Interfaces;

using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace CarService.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class ReviewController : ControllerBase
{
    private readonly IReviewService _reviewService;

    public ReviewController(IReviewService reviewService)
    {
        _reviewService = reviewService;
    }

    [AllowAnonymous]
    [HttpPost]
    public async Task<IActionResult> AddReview(CreateReviewDto model)
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

        if (userId == null)
            return Unauthorized();

        var result = await _reviewService.AddReviewAsync(userId, model);

        if (!result)
            return BadRequest("Review could not be added. Check the service record and booking status.");

        return Ok("Review added successfully.");
    }

    [AllowAnonymous]
    [HttpGet("shop/{shopId:guid}")]
    public async Task<IActionResult> GetShopReviews(Guid shopId)
    {
        var reviews = await _reviewService.GetShopReviewsAsync(shopId);

        return Ok(reviews);
    }
}