using System;
using KASHOP.DAL.DTO.Request;
using KASHOP.DAL.DTO.Response;

namespace KASHOP.BLL.Service;

public interface ICheckoutService
{
    Task<CheckoutResponse> ProcessPaymentAsync(CheckoutRequest request , string userId);
    Task<CheckoutResponse> HandleSuccessAsync(string sessionId);
}
