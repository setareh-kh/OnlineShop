using OnlineShop.Dtos.Requests;
using OnlineShop.Dtos.Responses;
using OnlineShop.Models;

namespace OnlineShop.Repositories;

public interface IOrderRepository : IBaseRepository<Order>
{
    Task<PaginateResponse<Order>> GetMyOrdersAsync(int userId, BaseFilterRequest filter);

    Task<Order?> GetMyOrderByIdAsync(int userId, int orderId);
}