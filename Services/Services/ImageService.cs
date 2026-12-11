
using OnlineShop.Models;
using OnlineShop.Models.Enums;
using OnlineShop.Repositories;

namespace OnlineShop.Services.Services;

public class ImageService(IImageRepository imageRepository) : BaseService<Image>(imageRepository), IImageService
{
    public async Task<Image> SaveAsync(IFormFile file, ImageItemType itemType, int itemId, int priority = 0)
    {
        return await imageRepository.SaveAsync(file, itemType, itemId, priority);
    }

    public async Task<Image?> GetAsync(ImageItemType itemType, int itemId)
    {
        return await imageRepository.GetAsync(itemType, itemId);
    }

    public async Task<List<Image>> GetImagesAsync(ImageItemType itemType, int itemId)
    {
        return await imageRepository.GetImagesAsync(itemType, itemId);
    }

    public async Task<List<Image>> GetImagesByItemIdsAsync(ImageItemType itemType, List<int> itemIds)
    {
        return await imageRepository.GetImagesByItemIdsAsync(itemType, itemIds);
    }

    public async Task<bool> DeleteAsync(ImageItemType itemType, int itemId)
    {
        return await imageRepository.DeleteAsync(itemType, itemId);
    }

    public async Task<bool> DeleteImageAsync(int imageId)
    {
        return await imageRepository.DeleteImageAsync(imageId);
    }

    public async Task<bool> UpdatePrioritiesAsync(ImageItemType itemType, int itemId, List<int> imageIds)
    {
        return await imageRepository.UpdatePrioritiesAsync(itemType, itemId, imageIds);
    }

    public async Task<List<Image>> GetMainProductImagesAsync(List<int> productIds)
    {
        return await imageRepository.GetMainProductImagesAsync(productIds);
    }
}
