using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using OnlineShop.Dtos.Requests;
using OnlineShop.Dtos.Responses;
using OnlineShop.Models;
using OnlineShop.Models.Enums;
using OnlineShop.Services;
using OnlineShop.Setting;
using OnlineShop.Validators;

namespace OnlineShop.Controllers.Profile;


[ApiController]
[Route(ApiRoutes.Profile.MyProfile)]
public class MyProfileController(IUserService userService, IImageService imageService) : ControllerBase
{
    [HttpGet("MyProfile")]
    public async Task<IActionResult> GetMyProfile()
    {
        var user = HttpContext.Items["user"] as User;

        if (user == null)
            return Unauthorized();

        var image = await imageService.GetAsync(ImageItemType.User, user.Id);

        return Ok(new StandardResponse
        {
            Success = true,
            Message = "Profile retrieved successfully.",
            Object = new
            {
                user.Id,
                user.Name,
                user.Mobile,
                user.CreateAt,
                user.Active,
                user.IsVerified,
                ImageUrl = image?.Url
            }
        });
    }
    [HttpPut("Edit")]
    public async Task<IActionResult> Edit([FromForm] UpdateUserRequest updateUser)
    {
        var user = HttpContext.Items["user"] as User;

        if (user == null)
            return Unauthorized();

        var result = await userService.UpdateAsync(user.Id, updateUser);
        if (!result)
            return NotFound();
        object ob = "";
        if (!string.IsNullOrWhiteSpace(updateUser.Name)) ob = updateUser.Name;
        if (updateUser.Image?.Length > 0)
            ob = (await imageService.GetAsync(ImageItemType.User, user.Id))!.Url;
        if (!string.IsNullOrWhiteSpace(updateUser.Name) && (updateUser.Image?.Length > 0))
            ob = new
            {
                Url = (await imageService.GetAsync(ImageItemType.User, user.Id))!.Url,
                Name = updateUser.Name
            };
        return Ok(new StandardResponse
        {
            Success = true,
            Message = "Update is successful.",
            Object = ob
        });

    }


}
