using OnlineShop.Dtos.Responses;
using OnlineShop.Models.Enums;

namespace OnlineShop.Services;

public interface IFavoriteService
{
    Task<List<FavoriteResponse>> GetMyFavoritesAsync(int userId);

    Task<FavoriteAddResult> AddFavoriteAsync(int userId, int productId);

    Task<bool> RemoveFavoriteAsync(int userId, int productId);

    Task<bool> IsFavoriteAsync(int userId, int productId);
}