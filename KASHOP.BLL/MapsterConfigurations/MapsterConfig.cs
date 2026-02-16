using System;
using KASHOP.DAL.DTO.Response;
using KASHOP.DAL.Migrations;
using KASHOP.DAL.Models;
using Mapster;

namespace KASHOP.BLL.MapsterConfigurations;

public static class MapsterConfig
{
    public static void MapsterConfigRegister()
    {
        TypeAdapterConfig<Category, CategoryResponse>.NewConfig().
        Map(dest => dest.CreatedBy, source => source.User.FullName);


        TypeAdapterConfig<Category, CategoryUserResponse>.NewConfig().
        Map(dest => dest.Name, source => source.Trinslations.
        Where(t => t.Language == MapContext.Current.Parameters["lang"].ToString()).
        Select(t => t.Name).FirstOrDefault());

        TypeAdapterConfig<Product, ProductUserResponse>.NewConfig().
        Map(dest => dest.MainImage, source => $"https://takashop12.runasp.net/images/{source.MainImage}").
        Map(dest => dest.Name, source => source.Translation.
        Where(t => t.Language == MapContext.Current.Parameters["lang"].ToString()).
        Select(t => t.Name).FirstOrDefault());

        TypeAdapterConfig<Product, ProductUserDetails>.NewConfig().
                Map(dest => dest.MainImage, source => $"https://takashop12.runasp.net/images/{source.MainImage}").
                Map(dest => dest.Name, source => source.Translation.
                Where(t => t.Language == MapContext.Current.Parameters["lang"].ToString()).
                Select(t => t.Name).FirstOrDefault()).
                Map(dest => dest.Description, source => source.Translation.
                Where(t => t.Language == MapContext.Current.Parameters["lang"].ToString()).
                Select(t => t.Description).FirstOrDefault());
        TypeAdapterConfig<Product, ProductResponse>.NewConfig().
        Map(dest => dest.MainImage, source => $"https://takashop12.runasp.net/images/{source.MainImage}");

        TypeAdapterConfig<Order, OrderResponse>.NewConfig().
        Map(dest => dest.userName, source => source.User.FullName);

         TypeAdapterConfig<Review, ReviewResponse>.NewConfig().
        Map(dest => dest.UserName, source => source.User.FullName);

    }
}
