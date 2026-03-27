using Microsoft.AspNetCore.Mvc;
using ShopArticleSystem.API.Common;
using ShopArticleSystem.Application.DTOs.Articles;
using ShopArticleSystem.Application.Services.Articles;
using ShopArticleSystem.SharedKernel;

namespace ShopArticleSystem.API.Endpoints.GetAll;

public sealed class Endpoint : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapGet("/api/articles", Handle)
            .AllowAnonymous()
            .WithTags("Articles")
            .WithSummary("Get all articles")
            .WithDescription("Returns all articles ordered by article id")
            .Produces<IReadOnlyList<ArticleResponse>>(StatusCodes.Status200OK)
            .Produces<Error>(StatusCodes.Status400BadRequest)
            .Produces<Error>(StatusCodes.Status500InternalServerError);
    }

    private static async Task<IResult> Handle(
        [FromQuery] string? name,
        [FromQuery] string? category,
        [FromServices] IArticleService articleService,
        CancellationToken ct)
    {
        var result = await articleService.GetAllAsync(name, category, ct);

        return result.Match(Results.Ok, ErrorHandler.Handle);
    }
}