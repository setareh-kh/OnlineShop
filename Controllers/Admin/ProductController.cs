using Microsoft.AspNetCore.Mvc;
using OnlineShop.Dtos.Requests;
using OnlineShop.Dtos.Responses;
using OnlineShop.Models.Enums;
using OnlineShop.Services;
using OnlineShop.Setting;
using OnlineShop.Validators;

namespace OnlineShop.Controllers.Admin;

[Authorize(AllowedTypes = [0])]
[ApiController]
[Route(ApiRoutes.Admin.Product)]
public class ProductController(IProductService productService, IRedisService redisService) : ControllerBase
{
    private static readonly TimeSpan CacheDuration = TimeSpan.FromMinutes(10);

    //private const string AllProductsCacheKey = "all_products";
    private const string AllProductsCacheKey = "admin_all_products";
    //دریافت همه محصولات
    // GET: api/v1/admin/product/All
    [HttpGet("All")]
    public async Task<IActionResult> GetAll()
    {
        if (redisService.KeyExists(AllProductsCacheKey))
        {
            var cachedProducts =
                await redisService.GetValueAsync<List<ProductResponse>>(
                    AllProductsCacheKey);

            if (cachedProducts != null)
                return Ok(cachedProducts);
        }

        var products = await productService.GetAllWithDetailsAsync();

        await redisService.SetValueAsync(AllProductsCacheKey, products, CacheDuration);

        return Ok(products);
    }
    //دریافت محصول	200 OK	404 Not Found
    // GET: api/v1/admin/product/{id}
    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetById(int id)
    {
        var cacheKey =  $"admin_product_{id}";

        if (redisService.KeyExists(cacheKey))
        {
            var cachedProduct =
                await redisService.GetValueAsync<ProductResponse>(cacheKey);

            if (cachedProduct != null)
                return Ok(cachedProduct);
        }

        var product = await productService.GetWithDetailsAsync(id);

        if (product == null)
            return NotFound("Product was not found.");

        await redisService.SetValueAsync(cacheKey, product, CacheDuration);

        return Ok(product);
    }
    //افزودن محصول	201 Created	400 Bad Request
    // POST: api/v1/admin/product/Add
    [HttpPost("Add")]
    [Consumes("multipart/form-data")]
    public async Task<IActionResult> Add(
        [FromForm] AddProductRequest addProduct)
    {
        var product = await productService.AddAsync(addProduct);

        if (product == null)
            return BadRequest("Product category does not exist.");

        // Invalidate product list cache.
        redisService.DeleteKey(AllProductsCacheKey);

        // Get complete product response with category and images.
        var response = await productService.GetWithDetailsAsync(product.Id);

        if (response != null)
        {
            await redisService.SetValueAsync(
                $"product_{product.Id}",
                response,
                CacheDuration);
        }

        return CreatedAtAction(
            nameof(GetById),
            new { id = product.Id },
            response);
    }
    //حذف محصول	200 OK	404 یا 409 Conflict
    // DELETE: api/v1/admin/product/{id}
    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        var result = await productService.DeleteAsync(id);

        switch (result)
        {
            case ProductDeleteStatus.NotFound:
                return NotFound("Product was not found.");

            case ProductDeleteStatus.InCart:
                return Conflict(
                    "This product cannot be deleted because it exists in a customer cart.");

            case ProductDeleteStatus.Deleted:
                redisService.DeleteKey($"admin_product_{id}");
                redisService.DeleteKey(AllProductsCacheKey);

                return Ok("Product was deleted successfully.");

            default:
                return StatusCode(
                    StatusCodes.Status500InternalServerError,
                    "Unknown product deletion result.");
        }
    }
    //ویرایش محصول	200 OK	404 Not Found
    // PUT: api/v1/admin/product/{id}
    [HttpPut("{id:int}")]
    [Consumes("multipart/form-data")]
    public async Task<IActionResult> Update(
        int id,
        [FromForm] UpdateProductRequest updateProduct)
    {
        var result = await productService.UpdateAsync(id, updateProduct);

        if (!result)
            return NotFound(
                "Product was not found or the specified category does not exist.");

        // Invalidate caches only after successful update.
        redisService.DeleteKey( $"admin_product_{id}");
        redisService.DeleteKey(AllProductsCacheKey);

        var response = await productService.GetWithDetailsAsync(id);

        if (response != null)
        {
            await redisService.SetValueAsync(
                 $"admin_product_{id}",
                response,
                CacheDuration);
        }

        return Ok(response);
    }
    //فیلتر محصولات	200 OK	خطای اعتبارسنجی در صورت ورودی نامعتبر
    // GET: api/v1/admin/product/Filter
    [HttpGet("Filter")]
    public async Task<IActionResult> Filter(
        [FromQuery] ProductFilterRequest productFilter)
    {
        var result = await productService.Filter(productFilter);

        return Ok(result);
    }
}
