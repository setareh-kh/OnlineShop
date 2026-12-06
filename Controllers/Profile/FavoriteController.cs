using Microsoft.AspNetCore.Mvc;
using OnlineShop.Models;
using OnlineShop.Models.Enums;
using OnlineShop.Services;
using OnlineShop.Setting;
using OnlineShop.Validators;

namespace OnlineShop.Controllers.Profile;

[Authorize(AllowedTypes = [1])]
[ApiController]
[Route(ApiRoutes.Profile.Favorite)]
public class FavoriteController(IFavoriteService favoriteService): ControllerBase
{
    private User? CurrentUser =>
        HttpContext.Items["user"] as User;

    [HttpGet("MyFavorites")]
    public async Task<IActionResult> GetMyFavorites()
    {
        var user = CurrentUser;

        if (user == null)
            return Unauthorized();

        var result = await favoriteService.GetMyFavoritesAsync(user.Id);

        return Ok(new
        {
            success = true,
            @object = result,
            message = "دریافت علاقه‌مندی‌ها موفق بود."
        });
    }

    [HttpPost("Add/{productId:int}")]
    public async Task<IActionResult> AddFavorite(int productId)
    {
        var user = CurrentUser;

        if (user == null)
            return Unauthorized();

        if (productId <= 0)
            return BadRequest(new
            {
                success = false,
                @object = false,
                message = "شناسه محصول معتبر نیست."
            });

        var result = await favoriteService.AddFavoriteAsync(
            user.Id,
            productId);

        if (result == FavoriteAddResult.ProductNotFound)
        {
            return NotFound(new
            {
                success = false,
                @object = false,
                message = "محصول موردنظر پیدا نشد یا فعال نیست."
            });
        }

        var message = result == FavoriteAddResult.Added
            ? "محصول به علاقه‌مندی‌ها اضافه شد."
            : "این محصول قبلاً به علاقه‌مندی‌ها اضافه شده است.";

        return Ok(new
        {
            success = true,
            @object = true,
            message
        });
    }

    [HttpDelete("Remove/{productId:int}")]
    public async Task<IActionResult> RemoveFavorite(int productId)
    {
        var user = CurrentUser;

        if (user == null)
            return Unauthorized();

        if (productId <= 0)
            return BadRequest(new
            {
                success = false,
                @object = false,
                message = "شناسه محصول معتبر نیست."
            });

        var removed = await favoriteService.RemoveFavoriteAsync(
            user.Id,
            productId);

        if (!removed)
        {
            return NotFound(new
            {
                success = false,
                @object = false,
                message = "این محصول در علاقه‌مندی‌های شما وجود ندارد."
            });
        }

        return Ok(new
        {
            success = true,
            @object = true,
            message = "محصول از علاقه‌مندی‌ها حذف شد."
        });
    }

    [HttpGet("IsFavorite/{productId:int}")]
    public async Task<IActionResult> IsFavorite(int productId)
    {
        var user = CurrentUser;

        if (user == null)
            return Unauthorized();

        if (productId <= 0)
            return BadRequest();

        var result = await favoriteService.IsFavoriteAsync(
            user.Id,
            productId);

        return Ok(new
        {
            success = true,
            @object = result,
            message = ""
        });
    }
}