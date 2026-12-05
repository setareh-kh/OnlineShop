using Microsoft.EntityFrameworkCore;
using OnlineShop.Dtos.Requests;
using OnlineShop.Dtos.Responses;
using OnlineShop.Models;

namespace OnlineShop.Repositories.Repositories;

public class OrderRepository(SqlContext context) : BaseRepository<Order>(context), IOrderRepository
{
    public async Task<PaginateResponse<Order>> GetMyOrdersAsync(int userId, BaseFilterRequest filter)
    {
        var query = SqlContext.Orders
            .AsNoTracking()
            .Where(x => x.UserId == userId)
            .Include(x => x.Items)
            .AsQueryable();

        if (!string.IsNullOrWhiteSpace(filter.Search))
        {
            query = query.Where(x => x.OrderNumber.Contains(filter.Search));
        }

        return await Paginate(filter, query);
    }

    public async Task<Order?> GetMyOrderByIdAsync(int userId, int orderId)
    {
        return await SqlContext.Orders.AsNoTracking()
            .Include(x => x.Items).FirstOrDefaultAsync(x => x.Id == orderId && x.UserId == userId);
    }
}