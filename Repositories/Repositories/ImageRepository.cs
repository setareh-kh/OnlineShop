
using Microsoft.EntityFrameworkCore;
using OnlineShop.Models;
using OnlineShop.Models.Enums;

namespace OnlineShop.Repositories.Repositories;

public class ImageRepository(
    SqlContext context,
    IWebHostEnvironment environment,
    ILogger<ImageRepository> logger)
    : BaseRepository<Image>(context), IImageRepository
{
    private static readonly HashSet<string> AllowedExtensions = new(
        StringComparer.OrdinalIgnoreCase)
    {
        ".jpg", ".jpeg", ".png", ".bmp", ".gif",
        ".tga", ".tiff", ".jfif", ".webp"
    };

    private static string GetItemTypeName(ImageItemType itemType)
    {
        if (!Enum.IsDefined(typeof(ImageItemType), itemType))
            throw new ArgumentOutOfRangeException(
                nameof(itemType),
                "Invalid image item type.");

        return itemType.ToString();
    }

    private string GetStorageDirectory(ImageItemType itemType)
    {
        var itemTypeName = GetItemTypeName(itemType);

        return Path.Combine(
            environment.ContentRootPath,
            "Assets",
            $"{itemTypeName}s");
    }


    private async Task<string> StoreToFileAsync(
        IFormFile file,
        ImageItemType itemType,
        int itemId)
    {
        if (file == null || file.Length == 0)
            throw new ArgumentException("Image file is empty.");

        if (itemId <= 0)
            throw new ArgumentException("Invalid item ID.");

        var extension = Path.GetExtension(file.FileName);

        if (string.IsNullOrWhiteSpace(extension) ||
            !AllowedExtensions.Contains(extension))
        {
            throw new ArgumentException("Invalid image file extension.");
        }

        extension = extension.ToLowerInvariant();

        var directory = GetStorageDirectory(itemType);

        Directory.CreateDirectory(directory);

        var fileName = $"{itemId}_{Guid.NewGuid():N}{extension}";
        var filePath = Path.Combine(directory, fileName);

        try
        {
            await using var stream = new FileStream(
                filePath,
                FileMode.CreateNew,
                FileAccess.Write,
                FileShare.None,
                81920,
                FileOptions.Asynchronous);

            await file.CopyToAsync(stream);

            return fileName;
        }
        catch
        {
            TryDeleteFile(filePath);
            throw;
        }
    }


    private void TryDeleteFile(string filePath)
    {
        try
        {
            if (File.Exists(filePath))
                File.Delete(filePath);
        }
        catch (IOException ex)
        {
            logger.LogWarning(
                ex,
                "Could not delete image file: {FilePath}",
                filePath);
        }
        catch (UnauthorizedAccessException ex)
        {
            logger.LogWarning(
                ex,
                "Access denied while deleting image file: {FilePath}",
                filePath);
        }
    }

    private void TryDeleteImageFile(Image image)
    {
        // ItemType is stored as a string in the database.
        // Validate it before using it to build a storage path.
        if (!Enum.TryParse<ImageItemType>(
                image.ItemType,
                ignoreCase: false,
                out var itemType) ||
            !Enum.IsDefined(typeof(ImageItemType), itemType))
        {
            logger.LogWarning(
                "Cannot determine storage directory for image {ImageId}. Invalid ItemType: {ItemType}",
                image.Id,
                image.ItemType);

            return;
        }

        var safeFileName = Path.GetFileName(image.Name);

        if (string.IsNullOrWhiteSpace(safeFileName))
            return;

        var directory = GetStorageDirectory(itemType);
        var filePath = Path.Combine(directory, safeFileName);

        TryDeleteFile(filePath);
    }

    public async Task<Image> SaveAsync(IFormFile file, ImageItemType itemType, int itemId, int priority = 0)
    {
        var itemTypeName = GetItemTypeName(itemType);

        if (itemId <= 0)
            throw new ArgumentException("Invalid item ID.");

        if (priority < 0)
            throw new ArgumentException("Priority cannot be negative.");

        var name = await StoreToFileAsync(file, itemType, itemId);

        var directory = GetStorageDirectory(itemType);
        var filePath = Path.Combine(directory, name);

        var image = new Image
        {
            Name = name,
            ItemType = itemTypeName,
            ItemId = itemId,
            Url = $"/Assets/{itemTypeName}s/{name}",
            Priority = priority,
            CreateAt = DateTime.UtcNow
        };

        try
        {
            await SqlContext.Images.AddAsync(image);
            await SqlContext.SaveChangesAsync();

            return image;
        }
        catch
        {
            SqlContext.Entry(image).State = EntityState.Detached;

            TryDeleteFile(filePath);

            throw;
        }
    }

    public async Task<Image?> GetAsync(
        ImageItemType itemType,
        int itemId)
    {
        var itemTypeName = GetItemTypeName(itemType);

        if (itemId <= 0)
            return null;

        return await SqlContext.Images
            .AsNoTracking()
            .Where(x =>
                x.ItemType == itemTypeName &&
                x.ItemId == itemId)
            .OrderBy(x => x.Priority)
            .ThenBy(x => x.Id)
            .FirstOrDefaultAsync();
    }

    public async Task<List<Image>> GetImagesAsync(
        ImageItemType itemType,
        int itemId)
    {
        var itemTypeName = GetItemTypeName(itemType);

        if (itemId <= 0)
            return new List<Image>();

        return await SqlContext.Images
            .AsNoTracking()
            .Where(x =>
                x.ItemType == itemTypeName &&
                x.ItemId == itemId)
            .OrderBy(x => x.Priority)
            .ThenBy(x => x.Id)
            .ToListAsync();
    }
    //دریافت تصاویر چند محصول با یک کوئری
    public async Task<List<Image>> GetImagesByItemIdsAsync(
        ImageItemType itemType,
        List<int> itemIds)
    {
        var itemTypeName = GetItemTypeName(itemType);

        if (itemIds == null || itemIds.Count == 0)
            return new List<Image>();

        var validIds = itemIds
            .Where(id => id > 0)
            .Distinct()
            .ToList();

        if (validIds.Count == 0)
            return new List<Image>();

        return await SqlContext.Images
            .AsNoTracking()
            .Where(x =>
                x.ItemType == itemTypeName &&
                validIds.Contains(x.ItemId))
            .OrderBy(x => x.ItemId)
            .ThenBy(x => x.Priority)
            .ThenBy(x => x.Id)
            .ToListAsync();
    }

    public async Task<bool> DeleteAsync(
        ImageItemType itemType,
        int itemId)
    {
        var itemTypeName = GetItemTypeName(itemType);

        if (itemId <= 0)
            return false;

        var images = await SqlContext.Images
            .Where(x =>
                x.ItemType == itemTypeName &&
                x.ItemId == itemId)
            .ToListAsync();

        if (images.Count == 0)
            return false;

        SqlContext.Images.RemoveRange(images);

        // Save database changes first.
        await SqlContext.SaveChangesAsync();

        // Then delete physical files.
        foreach (var image in images)
            TryDeleteImageFile(image);

        return true;
    }
    //حذف یک تصویر مشخص از دیتابیس و پوشه
    public async Task<bool> DeleteImageAsync(int imageId)
    {
        if (imageId <= 0)
            return false;

        var image = await SqlContext.Images
            .FirstOrDefaultAsync(x => x.Id == imageId);

        if (image == null)
            return false;

        SqlContext.Images.Remove(image);

        // Save database changes first.
        await SqlContext.SaveChangesAsync();

        // Then delete the physical file.
        TryDeleteImageFile(image);

        return true;
    }
    //تغییر ترتیب تصاویر یک محصول
    // ترتیب ارسالی شناسه ها در لیست تعیین کننده اولویتشون هست.
    public async Task<bool> UpdatePrioritiesAsync(
        ImageItemType itemType,
        int itemId,
        List<int> imageIds)
    {
        var itemTypeName = GetItemTypeName(itemType);

        if (itemId <= 0 ||
            imageIds == null ||
            imageIds.Count == 0)
        {
            return false;
        }

        // Duplicate image IDs are not allowed.
        if (imageIds.Distinct().Count() != imageIds.Count)
            return false;

        var images = await SqlContext.Images
            .Where(x =>
                x.ItemType == itemTypeName &&
                x.ItemId == itemId &&
                imageIds.Contains(x.Id))
            .ToListAsync();

        // Every submitted ID must belong to this item.
        if (images.Count != imageIds.Count)
            return false;

        var imagesById = images.ToDictionary(x => x.Id);

        // The position in the submitted list determines priority.
        for (var index = 0; index < imageIds.Count; index++)
        {
            imagesById[imageIds[index]].Priority = index;
        }

        // EF Core SaveChanges executes these updates transactionally.
        await SqlContext.SaveChangesAsync();

        return true;
    }

    public async Task<List<Image>> GetMainProductImagesAsync(
        List<int> productIds)
    {
        if (productIds == null || productIds.Count == 0)
            return new List<Image>();

        var validIds = productIds
            .Where(id => id > 0)
            .Distinct()
            .ToList();

        if (validIds.Count == 0)
            return new List<Image>();

        var productType = GetItemTypeName(ImageItemType.Product);

        return await SqlContext.Images
            .AsNoTracking()
            .Where(image =>
                image.ItemType == productType &&
                validIds.Contains(image.ItemId) &&
                !SqlContext.Images.Any(other =>
                    other.ItemType == productType &&
                    other.ItemId == image.ItemId &&
                    (
                        other.Priority < image.Priority ||
                        (
                            other.Priority == image.Priority &&
                            other.Id < image.Id
                        )
                    )))
            .ToListAsync();
    }
}
