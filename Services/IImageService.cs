
using Microsoft.AspNetCore.Http;
using OnlineShop.Models;
using OnlineShop.Models.Enums;

namespace OnlineShop.Services;

public interface IImageService : IBaseService<Image>
{
    Task<Image> SaveAsync(
        IFormFile file,
        ImageItemType itemType,
        int itemId,
        int priority = 0);

    Task<Image?> GetAsync(
        ImageItemType itemType,
        int itemId);

    Task<List<Image>> GetImagesAsync(
        ImageItemType itemType,
        int itemId);
    //دریافت تصاویر چند محصول
    Task<List<Image>> GetImagesByItemIdsAsync(
        ImageItemType itemType,
        List<int> itemIds);

    Task<bool> DeleteAsync(
        ImageItemType itemType,
        int itemId);
    //حذف یک تصویر
    Task<bool> DeleteImageAsync(int imageId);
    //تغییر ترتیب تصاویر
    Task<bool> UpdatePrioritiesAsync(
        ImageItemType itemType,
        int itemId,
        List<int> imageIds);

    Task<List<Image>> GetMainProductImagesAsync(
        List<int> productIds);
}
