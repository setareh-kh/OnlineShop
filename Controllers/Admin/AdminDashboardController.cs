using Microsoft.AspNetCore.Mvc;
using OnlineShop.Services;
using OnlineShop.Setting;
using OnlineShop.Validators;

namespace OnlineShop.Controllers.Admin;

[Authorize(AllowedTypes = [0])]
[ApiController]
[Route(ApiRoutes.Admin.Dashboard)]
public class AdminDashboardController(
    IAdminDashboardService dashboardService) : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> GetDashboard()
    {
        var result = await dashboardService.GetDashboardAsync();

        return Ok(result);
    }
}