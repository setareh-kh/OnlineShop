using Microsoft.EntityFrameworkCore;
using OnlineShop.Models;

namespace OnlineShop.Repositories.Repositories;

public class FavoriteRepository(SqlContext context) : IFavoriteRepository
{
    public async Task<List<Favorite>> GetMyFavoritesAsync(int userId)
    {
        return await context.Favorites
            .AsNoTracking()
            .Where(x => x.UserId == userId && x.Product.Active)
            .Include(x => x.Product)
            .OrderByDescending(x => x.CreateAt)
            .ToListAsync();
    }

    public async Task<bool> IsProductActiveAsync(int productId)
    {
        return await context.Products
            .AnyAsync(x => x.Id == productId && x.Active);
    }

    public async Task<bool> ExistsAsync(int userId, int productId)
    {
        return await context.Favorites
            .AnyAsync(x => x.UserId == userId && x.ProductId == productId);
    }

    public async Task<bool> AddAsync(Favorite favorite)
    {
        context.Favorites.Add(favorite);

        try
        {
            await context.SaveChangesAsync();
            return true;
        }
        catch (DbUpdateException)
        {
            context.Entry(favorite).State = EntityState.Detached;

            // اگر درخواست همزمان باعث ثبت رکورد مشابه شده باشد
            if (await ExistsAsync(favorite.UserId, favorite.ProductId))
                return false;

            throw;
        }
    }

    public async Task<bool> RemoveAsync(int userId, int productId)
    {
        var favorite = await context.Favorites
            .FirstOrDefaultAsync(x =>
                x.UserId == userId &&
                x.ProductId == productId);

        if (favorite == null)
            return false;

        context.Favorites.Remove(favorite);

        await context.SaveChangesAsync();

        return true;
    }
}