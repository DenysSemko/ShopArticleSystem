using FluentValidation;
using Microsoft.Extensions.DependencyInjection;
using ShopArticleSystem.Application.Services.Articles;
using ShopArticleSystem.Application.Validators.Articles;

namespace ShopArticleSystem.Application.Common;

public static class AppComposition
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        services.AddScoped<IArticleService, ArticleService>();

        services.AddValidatorsFromAssemblyContaining<AddArticleRequestValidator>();
        
        return services;
    }
}