using Microsoft.Extensions.DependencyInjection;
using ShopArticleSystem.Application.Repositories.Articles;
using ShopArticleSystem.Infrastructure.Repositories.Articles;

namespace ShopArticleSystem.Infrastructure.Common;

public static class AppComposition
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services)
    {
        services.AddScoped<IArticleRepository, ArticleRepository>();

        return services;
    }
}