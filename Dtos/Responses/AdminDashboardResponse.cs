namespace OnlineShop.Dtos.Responses;

public class AdminDashboardResponse
{
    public decimal TotalSales { get; set; }

    public int TotalOrders { get; set; }

    public int ActiveCustomers { get; set; }

    public List<DashboardChartPointResponse> OrdersChart { get; set; } = [];

    public List<DashboardChartPointResponse> SalesChart { get; set; } = [];

    public List<TopSellingProductResponse> TopSellingProducts { get; set; } = [];
}