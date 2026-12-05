using OnlineShop.Dtos.Requests;
using OnlineShop.Dtos.Responses;

namespace OnlineShop.Services;

public interface IOrderService
{
    Task<PaginateResponse<OrderResponse>> GetMyOrdersAsync(int userId, BaseFilterRequest filter);

    Task<OrderResponse?> GetMyOrderByIdAsync(int userId, int orderId);
}