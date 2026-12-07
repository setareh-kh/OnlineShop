using OnlineShop.Repositories.Repositories;
using OnlineShop.Repositories;
using OnlineShop.Dtos.Objects;
using OnlineShop.Services;
using OnlineShop.Services.Services;

namespace OnlineShop.Installer;

public class ServiceInstaller : IInstaller
{
    public void InstallServices(IConfiguration configuration, IServiceCollection services)
    {
        //install Irepositor and repository as services
        services.AddScoped(typeof(IBaseRepository<>), typeof(BaseRepository<>));
        services.AddScoped<ICategoryRepository, CategoryRepository>();
        services.AddScoped<IUserRepository, UserRepository>();
        services.AddScoped<IProductRepository, ProductRepository>();
        services.AddScoped<IImageRepository, ImageRepository>();
        services.AddScoped<ITokenRepository, TokenRepository>();
        services.AddScoped<ICartRepository, CartRepository>();
        services.AddScoped<ICheckoutRepository, CheckoutRepository>();
        services.AddScoped<IOrderExpirationRepository, OrderExpirationRepository>();
        services.AddScoped<IPaymentRepository, PaymentRepository>();
        services.AddScoped<IOrderRepository, OrderRepository>();
        services.AddScoped<IFavoriteRepository, FavoriteRepository>();
        services.AddScoped<IAdminDashboardRepository, AdminDashboardRepository>();


        //install IService and Service as services
        services.AddScoped(typeof(IBaseService<>), typeof(BaseService<>));
        services.AddScoped<ICategoryService, CategoryService>();
        services.AddScoped<IProductService, ProductService>();
        services.AddScoped<IImageService, ImageService>();
        services.AddScoped<IUserService, UserService>();
        services.AddScoped<IAuthService, AuthService>();
        services.AddScoped<ICartService, CartService>();
        services.AddScoped<ICheckoutService, CheckoutService>();
        services.AddScoped<IOrderExpirationService, OrderExpirationService>();
        services.AddScoped<IPaymentService, PaymentService>();
        services.AddScoped<IOrderService, OrderService>();
        services.AddScoped<IFavoriteService, FavoriteService>();
        services.AddScoped<IAdminDashboardService, AdminDashboardService>();


        // Payment Gateway
        if (configuration.GetValue<bool>("PaymentSettings:UseMockGateway"))
        {
            services.AddScoped<IPaymentGateway, MockPaymentGateway>();
        }
        else
        {
            services.AddScoped<IPaymentGateway, ZarinpalPaymentGateway>();
        }





        //For JWT
        var appSettings = configuration.GetSection("AppSettings").Get<AppSettings>();
        services.AddSingleton(appSettings!);
        services.AddHttpContextAccessor();

        services.Configure<CheckoutSettings>(configuration.GetSection("CheckoutSettings"));

        services.Configure<ZarinpalSettings>(configuration.GetSection("ZarinpalSettings"));
        services.AddHttpClient();




        //For RedisCache
        var redisConnectionString = configuration.GetValue<string>("RedisConnectionStrings:Redis");
        var perfixCach = configuration.GetValue<string>("RedisConnectionStrings:RedisPrefix");
        services.AddSingleton<IRedisService>(_ => new RedisService(redisConnectionString!, perfixCach!));
    }
}