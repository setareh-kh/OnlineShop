
using OnlineShop.Dtos.Responses;
using OnlineShop.Models;
using OnlineShop.Models.Enums;
using OnlineShop.Repositories;

namespace OnlineShop.Services.Services;

public class FavoriteService(
    IFavoriteRepository favoriteRepository,
    IImageService imageService) : IFavoriteService
{
    public async Task<List<FavoriteResponse>> GetMyFavoritesAsync(int userId)
    {
        var favorites = await favoriteRepository.GetMyFavoritesAsync(userId);

        if (favorites.Count == 0)
            return [];

        // دریافت شناسه محصولات علاقه‌مندی
        var productIds = favorites
            .Select(x => x.ProductId)
            .ToList();

        // دریافت تصاویر اصلی محصولات
        var mainImages = await imageService.GetMainProductImagesAsync(productIds);

        // تبدیل تصاویر به Dictionary برای دسترسی سریع
        var imageDictionary = mainImages.ToDictionary(
            x => x.ItemId,
            x => x.Url
        );

        return favorites.Select(x => new FavoriteResponse
        {
            ProductId = x.ProductId,
            ProductName = x.Product.Name,
            Price = x.Product.Price,
            Discount = x.Product.Discount,

            FinalPrice = x.Product.Price *
                         (1m - x.Product.Discount / 100m),

            Quantity = x.Product.Quantity,
            Available = x.Product.Available,
            CategoryId = x.Product.CategoryId,

            ImageUrl = imageDictionary.TryGetValue(
                x.ProductId,
                out var imageUrl
            ) ? imageUrl : null,

            AddedAt = x.CreateAt

        }).ToList();
    }

    public async Task<FavoriteAddResult> AddFavoriteAsync(
        int userId,
        int productId)
    {
        if (!await favoriteRepository.IsProductActiveAsync(productId))
            return FavoriteAddResult.ProductNotFound;

        if (await favoriteRepository.ExistsAsync(userId, productId))
            return FavoriteAddResult.AlreadyExists;

        var favorite = new Favorite
        {
            UserId = userId,
            ProductId = productId,
            CreateAt = DateTime.UtcNow
        };

        var added = await favoriteRepository.AddAsync(favorite);

        return added
            ? FavoriteAddResult.Added
            : FavoriteAddResult.AlreadyExists;
    }

    public async Task<bool> RemoveFavoriteAsync(int userId, int productId)
    {
        return await favoriteRepository.RemoveAsync(userId, productId);
    }

    public async Task<bool> IsFavoriteAsync(int userId, int productId)
    {
        return await favoriteRepository.ExistsAsync(userId, productId);
    }
}
