using OnlineShop.Dtos.Responses;
using OnlineShop.Repositories;

namespace OnlineShop.Services.Services;

public class AdminDashboardService(IAdminDashboardRepository repository): IAdminDashboardService
{
    public async Task<AdminDashboardResponse> GetDashboardAsync()
    {
        return await repository.GetDashboardAsync();
    }
}