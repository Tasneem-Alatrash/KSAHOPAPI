using System;
using KASHOP.DAL.DTO.Request;
using KASHOP.DAL.DTO.Response;

namespace KASHOP.BLL.Service;

public interface IReviewService
{
    Task<BaseResponse> AddReviewAsync(string userId,int ProductId, CreateReviewRequest request);
}
