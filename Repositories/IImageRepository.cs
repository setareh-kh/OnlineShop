
using Microsoft.AspNetCore.Http;
using OnlineShop.Models;
using OnlineShop.Models.Enums;

namespace OnlineShop.Repositories;

public interface IImageRepository : IBaseRepository<Image>
{
    // ذخیره تصویر جدید
    Task<Image> SaveAsync(
        IFormFile file,
        ImageItemType itemType,
        int itemId,
        int priority = 0);

    // دریافت اولین تصویر بر اساس Priority
    Task<Image?> GetAsync(
        ImageItemType itemType,
        int itemId);

    // دریافت تمام تصاویر یک موجودیت
    Task<List<Image>> GetImagesAsync(
        ImageItemType itemType,
        int itemId);

    // دریافت تصاویر چند موجودیت در یک Query
    Task<List<Image>> GetImagesByItemIdsAsync(
        ImageItemType itemType,
        List<int> itemIds);

    // حذف تمام تصاویر یک موجودیت
    Task<bool> DeleteAsync(
        ImageItemType itemType,
        int itemId);

    // حذف یک تصویر مشخص
    Task<bool> DeleteImageAsync(int imageId);

    // تغییر ترتیب تصاویر یک موجودیت
    Task<bool> UpdatePrioritiesAsync(
        ImageItemType itemType,
        int itemId,
        List<int> imageIds);

    // دریافت تصویر اصلی محصولات
    Task<List<Image>> GetMainProductImagesAsync(
        List<int> productIds);
}
