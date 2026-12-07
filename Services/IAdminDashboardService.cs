using OnlineShop.Dtos.Responses;

namespace OnlineShop.Services;

public interface IAdminDashboardService
{
    Task<AdminDashboardResponse> GetDashboardAsync();
}