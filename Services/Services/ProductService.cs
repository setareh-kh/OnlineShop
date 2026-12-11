
using AutoMapper;
using OnlineShop.Dtos.Requests;
using OnlineShop.Dtos.Responses;
using OnlineShop.Models;
using OnlineShop.Models.Enums;
using OnlineShop.Repositories;

namespace OnlineShop.Services.Services;

public class ProductService(
    IProductRepository productRepository,
    IMapper mapper,
    ICategoryRepository categoryRepository,
    IImageService imageService)
    : BaseService<Product>(productRepository), IProductService
{
    public async Task<Product?> AddAsync(AddProductRequest dto)
    {
        var category = await categoryRepository.GetByIdAsync(dto.CategoryId);

        if (category == null)
            return null;

        var product = mapper.Map<Product>(dto);

        product.CreateAt = DateTime.UtcNow;
        product.Available = product.Quantity > 0;

        int productId = await productRepository.InsertAsync(product);

        var savedImageIds = new List<int>();

        try
        {
            int priority = 0;

            foreach (var image in dto.Images)
            {
                var savedImage = await imageService.SaveAsync(
                    image,
                    ImageItemType.Product,
                    productId,
                    priority);

                savedImageIds.Add(savedImage.Id);
                priority++;
            }

            return product;
        }
        catch
        {
            // Remove images already saved.
            await TryDeleteImagesAsync(savedImageIds);

            // Remove the product if image saving failed.
            try
            {
                productRepository.Delete(product);
                await productRepository.SaveChangesAsync();
            }
            catch
            {
                // Preserve the original exception.
            }

            throw;
        }
    }

    public async Task<ProductDeleteStatus> DeleteAsync(int id)
    {
        var product = await productRepository.GetByIdAsync(id);

        if (product == null)
            return ProductDeleteStatus.NotFound;

        // A product referenced by a cart item cannot be deleted.
        if (await productRepository.HasCartItemsAsync(id))
            return ProductDeleteStatus.InCart;

        productRepository.Delete(product);

        var deleted = await productRepository.SaveChangesAsync();

        if (!deleted)
            throw new InvalidOperationException("Product could not be deleted.");

        // Product is deleted successfully; now remove its images.
        await imageService.DeleteAsync(ImageItemType.Product, id);

        return ProductDeleteStatus.Deleted;
    }


    public async Task<bool> UpdateAsync(
        int id,
        UpdateProductRequest updateProduct)
    {
        var product = await productRepository.GetByIdAsync(id);

        if (product == null)
            return false;

        var category = await categoryRepository.GetByIdAsync(
            updateProduct.CategoryId);

        if (category == null)
            return false;

        var newImages = updateProduct.Images?
            .Where(x => x != null && x.Length > 0)
            .ToList() ?? new List<Microsoft.AspNetCore.Http.IFormFile>();

        var oldImages = new List<Image>();

        if (newImages.Count > 0 && !updateProduct.AddImage)
        {
            oldImages = await imageService.GetImagesAsync(
                ImageItemType.Product,
                id);
        }

        var savedImageIds = new List<int>();

        // Save new images first.
        try
        {
            if (newImages.Count > 0)
            {
                int priority;

                if (updateProduct.AddImage)
                {
                    var existingImages = await imageService.GetImagesAsync(
                        ImageItemType.Product,
                        id);

                    priority = existingImages.Count > 0
                        ? existingImages.Max(x => x.Priority) + 1
                        : 0;
                }
                else
                {
                    priority = 0;
                }

                foreach (var image in newImages)
                {
                    var savedImage = await imageService.SaveAsync(
                        image,
                        ImageItemType.Product,
                        id,
                        priority);

                    savedImageIds.Add(savedImage.Id);
                    priority++;
                }
            }

            // Update product properties.
            mapper.Map(updateProduct, product);

            product.Available = product.Quantity > 0;
            product.UpdateDate = DateTime.UtcNow;

            var updated = await productRepository.SaveChangesAsync();

            if (!updated)
                throw new InvalidOperationException(
                    "Product could not be updated.");
        }
        catch
        {
            // Remove only newly uploaded images.
            await TryDeleteImagesAsync(savedImageIds);

            throw;
        }

        // Remove old images only after successful update.
        // This operation must not delete the newly uploaded images.
        if (newImages.Count > 0 && !updateProduct.AddImage)
        {
            foreach (var oldImage in oldImages)
            {
                await imageService.DeleteImageAsync(oldImage.Id);
            }
        }

        return true;
    }


    public async Task<PaginateResponse<ProductResponse>> Filter(
        ProductFilterRequest filterDto)
    {
        var response = await productRepository.Filter(filterDto);

        var products = response.Items ?? new List<Product>();

        var productIds = products.Select(x => x.Id).ToList();

        var images = await imageService.GetMainProductImagesAsync(productIds);

        var imagesLookup = images.ToDictionary(x => x.ItemId);

        var result = mapper.Map<List<ProductResponse>>(products);

        foreach (var product in result)
        {
            if (imagesLookup.TryGetValue(product.Id, out var image))
            {
                product.Images = new List<ImageResponse>
                {
                    mapper.Map<ImageResponse>(image)
                };
            }
        }

        return new PaginateResponse<ProductResponse>
        {
            Page = response.Page,
            Pager = response.Pager,
            Total = response.Total,
            Pages = response.Pages,
            Items = result
        };
    }

    public async Task<List<ProductResponse>> GetAllWithImages()
    {
        var products = await base.GetAll();

        if (products == null)
            return new List<ProductResponse>();

        var productList = products.ToList();

        if (productList.Count == 0)
            return new List<ProductResponse>();

        var productIds = productList.Select(x => x.Id).ToList();

        var images = await imageService.GetImagesByItemIdsAsync(
            ImageItemType.Product,
            productIds);

        var imagesLookup = images.ToLookup(x => x.ItemId);

        var result = mapper.Map<List<ProductResponse>>(productList);

        foreach (var product in result)
        {
            product.Images = mapper.Map<List<ImageResponse>>(
                imagesLookup[product.Id]
                    .OrderBy(x => x.Priority)
                    .ThenBy(x => x.Id));
        }

        return result;
    }

    public async Task<List<ProductResponse>> GetAllWithDetailsAsync()
    {
        var products = await productRepository.GetAllWithCategoryAsync();

        if (products.Count == 0)
            return new List<ProductResponse>();

        var productIds = products.Select(x => x.Id).ToList();

        var images = await imageService.GetMainProductImagesAsync(productIds);

        var imagesLookup = images.ToDictionary(x => x.ItemId);

        var result = mapper.Map<List<ProductResponse>>(products);

        foreach (var product in result)
        {
            if (imagesLookup.TryGetValue(product.Id, out var image))
            {
                product.Images = new List<ImageResponse>
                {
                    mapper.Map<ImageResponse>(image)
                };
            }
        }

        return result;
    }

    public async Task<ProductResponse?> GetWithDetailsAsync(int id)
    {
        var product = await productRepository.GetWithCategoryAsync(id);

        if (product == null)
            return null;

        var images = await imageService.GetImagesAsync(
            ImageItemType.Product,
            id);

        var result = mapper.Map<ProductResponse>(product);

        result.Images = mapper.Map<List<ImageResponse>>(
            images
                .OrderBy(x => x.Priority)
                .ThenBy(x => x.Id));

        return result;
    }

    private async Task TryDeleteImagesAsync(List<int> imageIds)
    {
        foreach (var imageId in imageIds)
        {
            try
            {
                await imageService.DeleteImageAsync(imageId);
            }
            catch
            {
                // Best-effort cleanup. Do not hide the original exception.
            }
        }
    }
}
