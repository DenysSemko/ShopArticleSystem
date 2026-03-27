using System.Reflection;
using ShopArticleSystem.API.Endpoints;

namespace ShopArticleSystem.API.Extensions;

public static class EndpointExtensions
{
    public static void MapEndpoints(this IEndpointRouteBuilder app)
    {
        var assembly = Assembly.GetExecutingAssembly();
        var endpoints = assembly
            .GetTypes()
            .Where(type => typeof(IEndpoint).IsAssignableFrom(type) && type is { IsAbstract: false, IsInterface: false });

        foreach (var endpointType in endpoints)
        {
            var endpointInstance = (IEndpoint)Activator.CreateInstance(endpointType)!;
            endpointInstance.MapEndpoint(app);
        }
    }
}