using CarService.Application.DTOs.Review;
using CarService.Application.Interfaces;
using CarService.Domain.Entities;
using CarService.Domain.Enums;
using CarService.Domain.Interfaces;
using System;
using System.Collections.Generic;
using System.Text;

namespace CarService.Application.Services
{
    public class ReviewService : IReviewService
    {
        private readonly IUnitOfWork _unitOfWork;
        public ReviewService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }


        public async Task<bool> AddReviewAsync(string userId, CreateReviewDto model)
        {
            if (!Guid.TryParse(userId, out Guid userGuid))
                return false;

            // Get the service record
            var records = await _unitOfWork.ServiceRecords.FindWithIncludeAsync(
                sr => sr.Id == model.ServiceRecordId,
                sr => sr.Booking
            );

            var record = records.FirstOrDefault();

            if (record == null)
                return false;

            // Check ownership and booking status
            if (record.Booking.UserId != userGuid ||
                record.Booking.Status != BookingStatus.Completed)
                return false;

            // Check if the record already has a review
            var alreadyReviewed = await _unitOfWork.Reviews.ExistsAsync(
                r => r.ServiceRecordId == model.ServiceRecordId
            );

            if (alreadyReviewed)
                return false;

            // Get the shop service
            var shopServices = await _unitOfWork.ShopServices.FindAsync(
                ss => ss.Id == record.Booking.ShopServiceId
            );

            var shopService = shopServices.FirstOrDefault();

            if (shopService == null)
                return false;

            // Get the shop
            var shops = await _unitOfWork.Shops.FindAsync(
                s => s.Id == shopService.ShopId
            );

            var shop = shops.FirstOrDefault();

            if (shop == null)
                return false;

            // Create review
            var review = new Review
            {
                ServiceRecordId = model.ServiceRecordId,
                UserId = userGuid,
                Rating = model.Rating,
                Comment = model.Comment
            };

            await _unitOfWork.Reviews.AddAsyn(review);

            // Save the review first
            await _unitOfWork.SaveChangesAsync();

            // Get all reviews belonging to this shop
            var reviews = await _unitOfWork.Reviews.FindAsync(
                r => r.ServiceRecord.Booking.ShopService.ShopId == shop.Id
            );

            // Calculate average rating
            shop.Rating = reviews.Average(r => r.Rating);

            _unitOfWork.Shops.Update(shop);

            await _unitOfWork.SaveChangesAsync();

            return true;
        }

        public async Task<IEnumerable<ReviewDto>> GetShopReviewsAsync(Guid shopId)
        {
            var reviews = await _unitOfWork.Reviews.FindWithIncludeAsync(
                r => r.ServiceRecord.Booking.ShopService.ShopId == shopId,
                r => r.User
            );

            return reviews.Select(r => new ReviewDto
            {
                Id = r.Id,
                ServiceRecordId = r.ServiceRecordId,
                UserName = r.User.FirstName + " " + r.User.LastName,
                Rating = r.Rating,
                Comment = r.Comment,
                CreatedAt = r.CreatedAt
            });
        }
    }
}


