using FluentValidation;
using Microsoft.Extensions.DependencyInjection;
using Products.Application.Auth;
using Products.Application.Common;
using Products.Application.Products;

namespace Products.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        services.AddValidatorsFromAssemblyContaining<CreateProductValidator>();
        services.AddScoped<CreateProductHandler>();
        services.AddScoped<GetProductsHandler>();
        services.AddScoped<LoginHandler>();
        services.AddOptions<PagingOptions>();

        return services;
    }
}
