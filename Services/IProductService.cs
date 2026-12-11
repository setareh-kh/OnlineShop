
using OnlineShop.Dtos.Requests;
using OnlineShop.Dtos.Responses;
using OnlineShop.Models;
using OnlineShop.Models.Enums;

namespace OnlineShop.Services;

public interface IProductService : IBaseService<Product>
{
    Task<Product?> AddAsync(AddProductRequest dto);

    Task<ProductDeleteStatus> DeleteAsync(int id);

    Task<bool> UpdateAsync(int id, UpdateProductRequest updateProduct);

    Task<PaginateResponse<ProductResponse>> Filter(ProductFilterRequest filterDto);

    Task<List<ProductResponse>> GetAllWithImages();

    Task<List<ProductResponse>> GetAllWithDetailsAsync();

    Task<ProductResponse?> GetWithDetailsAsync(int id);
}
