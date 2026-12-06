using OnlineShop.Models;

namespace OnlineShop.Repositories;

public interface IFavoriteRepository
{
    Task<List<Favorite>> GetMyFavoritesAsync(int userId);

    Task<bool> IsProductActiveAsync(int productId);

    Task<bool> ExistsAsync(int userId, int productId);

    Task<bool> AddAsync(Favorite favorite);

    Task<bool> RemoveAsync(int userId, int productId);
}