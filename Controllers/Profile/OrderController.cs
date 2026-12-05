using Microsoft.AspNetCore.Mvc;
using OnlineShop.Dtos.Requests;
using OnlineShop.Dtos.Responses;
using OnlineShop.Models;
using OnlineShop.Services;
using OnlineShop.Setting;

namespace OnlineShop.Controllers.Profile;

[ApiController]
[Route(ApiRoutes.Profile.Order)]
public class OrderController(IOrderService orderService) : ControllerBase
{
    [HttpGet("MyOrders")]
    public async Task<IActionResult> GetMyOrders(
        [FromQuery] BaseFilterRequest filter)
    {
        var user = HttpContext.Items["user"] as User;

        if (user == null)
        {
            return Unauthorized(new StandardResponse
            {
                Success = false,
                Message = "User is not authenticated."
            });
        }

        var result = await orderService.GetMyOrdersAsync(
            user.Id,
            filter);

        return Ok(new StandardResponse
        {
            Success = true,
            Message = "Orders retrieved successfully.",
            Object = result
        });
    }

    [HttpGet("MyOrders/{id:int}")]
    public async Task<IActionResult> GetMyOrderById(int id)
    {
        if (id <= 0)
        {
            return BadRequest(new StandardResponse
            {
                Success = false,
                Message = "Invalid order id."
            });
        }

        var user = HttpContext.Items["user"] as User;

        if (user == null)
        {
            return Unauthorized(new StandardResponse
            {
                Success = false,
                Message = "User is not authenticated."
            });
        }

        var result = await orderService.GetMyOrderByIdAsync(
            user.Id,
            id);

        if (result == null)
        {
            return NotFound(new StandardResponse
            {
                Success = false,
                Message = "Order not found."
            });
        }

        return Ok(new StandardResponse
        {
            Success = true,
            Message = "Order retrieved successfully.",
            Object = result
        });
    }
}