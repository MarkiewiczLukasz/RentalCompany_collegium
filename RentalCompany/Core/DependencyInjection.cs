using Core.Authentication;
using Core.Catalog;
using Core.Maintenance;
using Core.Orders;
using Core.Payments;
using Core.Reports;
using Core.Returns;
using Data;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Core;

public static class DependencyInjection
{
    public static IServiceCollection AddCore(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddData(configuration);
        services.AddOptions<SessionOptions>().Bind(configuration.GetSection("Authentication:Session"))
            .Validate(options => options.LifetimeMinutes is >= 1 and <= 1440, "Czas sesji musi wynosić od 1 do 1440 minut.")
            .ValidateOnStart();
        services.AddScoped<IAccountService, AccountService>();
        services.AddScoped<IUserAccess, UserAccess>();
        services.AddScoped<ICatalogService, CatalogService>();
        services.AddScoped<IBrowseService, BrowseService>();
        services.AddScoped<IOrderService, OrderService>();
        services.AddSingleton<IPaymentGateway, FakePaymentGateway>();
        services.AddScoped<IPaymentService, PaymentService>();
        services.AddScoped<IReturnService, ReturnService>();
        services.AddScoped<IMaintenanceService, MaintenanceService>();
        services.AddScoped<IReportService, ReportService>();
        return services;
    }
}
