using System;
using KASHOP.DAL.DTO.Request;
using KASHOP.DAL.DTO.Response;
using KASHOP.DAL.Models;
using KASHOP.DAL.Repository;
using Mapster;

namespace KASHOP.BLL.Service;

public class ReviewService : IReviewService
{

    private readonly IOrderRepository _orderRepository;
    private readonly IReviewRepository _reviewRepository;
    public ReviewService(IOrderRepository orderRepository, IReviewRepository reviewRepository)
    {
        _orderRepository = orderRepository;
        _reviewRepository = reviewRepository;
    }
    public async Task<BaseResponse> AddReviewAsync(string userId,int ProductId, CreateReviewRequest request)
    {
        var HasDeliverdOreder = await _orderRepository.HasUserDeliverdForProduct(userId,ProductId);
        if (!HasDeliverdOreder)
        {
            return new BaseResponse
            {
                Success = false,
                Message = "you can only review product you have received"
            };
        }

        var alreadyReview = await _reviewRepository.HasUserReviewdProduct(userId, ProductId);
        if (alreadyReview)
        {
            return new BaseResponse
            {
                Success = false,
                Message = "Can't add review"
            };
        }

        var review = request.Adapt<Review>();
        review.UserId = userId;
        review.ProductId = ProductId ;

        await _reviewRepository.CreateAsync(review);

        return new BaseResponse
        {
            Success = true,
            Message = "review added succesfully"
        };
    }
}
