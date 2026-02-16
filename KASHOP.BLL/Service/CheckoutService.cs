using System;
using KASHOP.DAL.DTO.Request;
using KASHOP.DAL.DTO.Response;
using KASHOP.DAL.Repository;
using Stripe.Checkout;
using Stripe;
using KASHOP.DAL.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.UI.Services;

namespace KASHOP.BLL.Service;

public class CheckoutService : ICheckoutService
{
    private readonly ICartRepository _cartRepository;
    private readonly IOrderRepository _orderRepository;
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly IEmailSender _emailSender;
    private readonly IOrderItemRepository _orderItemRepository;
    private readonly IProductRepository _productRepository;

    public CheckoutService(ICartRepository cartRepository,
     IOrderRepository orderRepository, UserManager<ApplicationUser> userManager,
      IEmailSender emailSender , IOrderItemRepository orderItemRepository,
      IProductRepository productRepository)
    {
        _cartRepository = cartRepository;
        _orderRepository = orderRepository;
        _userManager = userManager;
        _emailSender = emailSender;
        _orderItemRepository = orderItemRepository;
        _productRepository = productRepository;
    }

    public async Task<CheckoutResponse> ProcessPaymentAsync(CheckoutRequest request, string userId)
    {
        var cartItems = await _cartRepository.GetUserCartAsync(userId);
        if (!cartItems.Any())
        {
            return new CheckoutResponse
            {
                Success = false,
                Message = "Cart is empty"
            };
        }
        decimal totalAmount = 0;

        foreach (var item in cartItems)
        {
            if (item.product.Quantity < item.Count)
            {
                return new CheckoutResponse
                {
                    Success = false,
                    Message = "Not enough stock "
                };
            }
            totalAmount += item.product.Price * item.Count;
        }
        Order order = new Order
        {
            UserId = userId,
            PaymentMethod = request.PaymentMethod,
            AmountPaid = totalAmount,
            paymentStatusEnum = PaymentStatusEnum.UnPaid

        };

        if (request.PaymentMethod == PaymentMethodEnum.Cash)
        {
            return new CheckoutResponse
            {
                Success = true,
                Message = "Order placed successfully. Please prepare cash payment upon delivery.",

            };
        }
        else if (request.PaymentMethod == PaymentMethodEnum.Visa)
        {
            var options = new SessionCreateOptions
            {
                PaymentMethodTypes = new List<string> { "card" },
                LineItems = new List<SessionLineItemOptions>(),
                Mode = "payment",
                SuccessUrl = $"https://takashop12.runasp.net/api/Checkouts/success?SessionId={{CHECKOUT_SESSION_ID}}",
                CancelUrl = $"https://localhost:5039/checkout/cancel",
                Metadata = new Dictionary<string, string>
                {
                    {"UserId" ,userId}

                },
            };

            foreach (var item in cartItems)
            {
                options.LineItems.Add(new SessionLineItemOptions
                {

                    PriceData = new SessionLineItemPriceDataOptions
                    {
                        Currency = "USD",
                        ProductData = new SessionLineItemPriceDataProductDataOptions
                        {
                            Name = item.product.Translation.FirstOrDefault(t => t.Language == "en").Name,

                        },
                        UnitAmount = (long)item.product.Price * 100,
                    },
                    Quantity = item.Count,

                });

            }


            var service = new SessionService();
            var session = service.Create(options);
            order.SessionId = session.Id;
            order.paymentStatusEnum = PaymentStatusEnum.Paid;
            await _orderRepository.AddAsync(order);
            return new CheckoutResponse
            {
                Success = true,
                Message = "Payment session created successfully",
                Url = session.Url
            };
        }
        else
        {
            return new CheckoutResponse
            {
                Success = false,
                Message = "Invalid payment method"
            };
        }
    }

    public async Task<CheckoutResponse> HandleSuccessAsync(string sessionId)
    {
        var service = new SessionService();
        var session = service.Get(sessionId);
        var UserId = session.Metadata["UserId"];

        var order = await _orderRepository.GetBySessionIdAsync(sessionId);
        order.PaymentId = session.PaymentIntentId;
        order.OrderStatus = OrderStatusEnum.Approved;
        await _orderRepository.UpdateAsync(order);
        var user = await _userManager.FindByIdAsync(UserId);

        var CartItems = await _cartRepository.GetUserCartAsync(UserId);
        var orderItems = new List<OrderItem>();
        var productUpdated =  new List<(int productId , int quantity)>();
        foreach (var item in CartItems)
        {
            var orderItem = new OrderItem
            {
                OrderId = order.Id,
                ProductId = item.productId,
                Quantity = item.Count,
                UnitPrice = item.product.Price,
                TotalPrice = item.product.Price * item.Count
            };
          orderItems.Add(orderItem);
          productUpdated.Add((item.productId, item.Count));
        
        }
        await _orderItemRepository.AddRangeAsync(orderItems);
        await _cartRepository.ClearCartAsync(UserId); 
        await _productRepository.DecreaseQuantitesAsync(productUpdated);
        await _emailSender.SendEmailAsync(user.Email, "Payment Successfull", "<h2>Your payment has been processed successfully.</h2>");

        return new CheckoutResponse
        {
            Success = true,
            Message = "Payment completed  successfully"
        };
    }
}

