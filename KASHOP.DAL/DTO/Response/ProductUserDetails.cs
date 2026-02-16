using System;

namespace KASHOP.DAL.DTO.Response;

public class ProductUserDetails
{
    public int Id { get; set; }
    public string Name { get; set; }
    public string Description { get; set; }
    public decimal Price{get;set;}
    // public decimal Discount{get;set;}
    public int Quantity{get;set;}
    public double Rate{get;set;}
    public string MainImage{get;set;}
    public List<string> subImages { get; set; }

    public List<ReviewResponse> Reviews { get; set; }

}
