using System;
using KASHOP.DAL.Models;

namespace KASHOP.DAL.Repository;

public interface IReviewRepository
{
    Task<bool> HasUserReviewdProduct (string userId , int productId);
    Task<Review> CreateAsync (Review request);
}
