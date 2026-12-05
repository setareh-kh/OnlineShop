using OnlineShop.Dtos.Requests;
using OnlineShop.Dtos.Responses;
using OnlineShop.Models;
using OnlineShop.Repositories;

namespace OnlineShop.Services.Services;

public class OrderService(IOrderRepository orderRepository): IOrderService
{
    public async Task<PaginateResponse<OrderResponse>> GetMyOrdersAsync(int userId, BaseFilterRequest filter)
    {
        var result = await orderRepository.GetMyOrdersAsync(userId, filter);

        return new PaginateResponse<OrderResponse>
        {
            Page = result.Page,
            Pager = result.Pager,
            Pages = result.Pages,
            Total = result.Total,
            Items = result.Items?.Select(MapOrder).ToList()
        };
    }

    public async Task<OrderResponse?> GetMyOrderByIdAsync(int userId,int orderId)
    {
        var order = await orderRepository.GetMyOrderByIdAsync(userId,orderId);

        if (order == null)
            return null;

        return MapOrder(order);
    }

    private static OrderResponse MapOrder(Order order)
    {
        return new OrderResponse
        {
            Id = order.Id,
            OrderNumber = order.OrderNumber,

            Status = (int)order.Status,
            PaymentStatus = (int)order.PaymentStatus,
            PaymentMethod = (int)order.PaymentMethod,

            SubTotal = order.SubTotal,
            DiscountTotal = order.DiscountTotal,
            ShippingCost = order.ShippingCost,
            TotalPrice = order.TotalPrice,

            RecipientName = order.RecipientName,
            RecipientMobile = order.RecipientMobile,
            Province = order.Province,
            City = order.City,
            Address = order.Address,
            PostalCode = order.PostalCode,

            ShippingTrackingCode = order.ShippingTrackingCode,

            CreateAt = order.CreateAt,
            ShippedAt = order.ShippedAt,
            DeliveredAt = order.DeliveredAt,
            CancelledAt = order.CancelledAt,
            CancellationReason = order.CancellationReason,

            Items = order.Items
                .Select(item => new OrderItemResponse
                {
                    Id = item.Id,
                    ProductId = item.ProductId,
                    ProductName = item.ProductName,
                    ImageUrl = item.ImageUrl,
                    UnitPrice = item.UnitPrice,
                    DiscountPercent = item.DiscountPercent,
                    FinalUnitPrice = item.FinalUnitPrice,
                    Quantity = item.Quantity,
                    DiscountAmount = item.DiscountAmount,
                    TotalPrice = item.TotalPrice
                }).ToList()
        };
    }
}