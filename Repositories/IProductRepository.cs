using OnlineShop.Dtos.Requests;
using OnlineShop.Dtos.Responses;
using OnlineShop.Models;

namespace OnlineShop.Repositories;

public interface IProductRepository : IBaseRepository<Product>
{
    /// <summary>
    /// فیلتر و صفحه‌بندی محصولات
    /// </summary>
    /// <param name="filterDto"></param>
    /// <returns>PaginateResponse<Product></returns>
    Task<PaginateResponse<Product>> Filter(ProductFilterRequest filterDto);
    /// <summary>
    /// 	دریافت همه محصولات همراه دسته‌بندی
    /// </summary>
    /// <returns></returns>
    Task<List<Product>> GetAllWithCategoryAsync();
    /// <summary>
    /// 	دریافت یک محصول همراه دسته‌بندی
    /// </summary>
    /// <param name="id"></param>
    /// <returns></returns>

    Task<Product?> GetWithCategoryAsync(int id);
    /// <summary>
    /// 	بررسی وجود محصول در سبد خرید مشتریان
    /// </summary>
    /// <param name="productId"></param>
    /// <returns></returns>
    Task<bool> HasCartItemsAsync(int productId);
}
