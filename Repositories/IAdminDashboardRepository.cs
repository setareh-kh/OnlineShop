using OnlineShop.Dtos.Responses;

namespace OnlineShop.Repositories;

public interface IAdminDashboardRepository
{
    Task<AdminDashboardResponse> GetDashboardAsync();
}