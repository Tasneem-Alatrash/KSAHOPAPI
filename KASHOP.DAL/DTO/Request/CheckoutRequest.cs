using System;
using System.Text.Json.Serialization;
using KASHOP.DAL.Models;

namespace KASHOP.DAL.DTO.Request;

public class CheckoutRequest
{
    [JsonConverter(typeof(JsonStringEnumConverter))]
    public PaymentMethodEnum PaymentMethod { get; set; }
}
