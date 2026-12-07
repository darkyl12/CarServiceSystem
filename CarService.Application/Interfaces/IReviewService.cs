using CarService.Application.DTOs.Review;
using System;
using System.Collections.Generic;
using System.Text;

namespace CarService.Application.Interfaces
{
    public interface IReviewService
    {
        Task<bool>AddReviewAsync(string userId,CreateReviewDto createReviewDto);
        Task<IEnumerable<ReviewDto>>GetShopReviewsAsync(Guid shopId );
    }
}
