using System;
using KASHOP.DAL.Models;
using KASHOP.DAL.Validation;
using Microsoft.AspNetCore.Http;

namespace KASHOP.DAL.DTO.Request;

public class ProductRequest
{
    public List<ProductTranslationRequest> Translation{get;set;}
    public decimal Price{get;set;}
    [MinValue(6)]
    public decimal Discount{get;set;}
    public int Quantity{get;set;}
    public IFormFile MainImage{get;set;}
    public List<IFormFile> subImages{get;set;}
    public int CategoryId{get;set;}
    

}
