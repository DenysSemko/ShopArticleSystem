using Microsoft.AspNetCore.Mvc;
using ShopArticleSystem.API.Common;
using ShopArticleSystem.API.Endpoints;
using ShopArticleSystem.Application.DTOs.Articles;
using ShopArticleSystem.Application.Services.Articles;
using ShopArticleSystem.Domain.Articles;
using ShopArticleSystem.SharedKernel;

namespace ShopArticleSystem.API.Endpoints.AddArticle;

public sealed class Endpoint : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapPost("/api/articles", Handle)
            .AllowAnonymous() // as we're not handling auth at the moment
            .WithTags("Articles")
            .WithSummary("Add article")
            .WithDescription("Adds a new article and returns the created one")
            .Produces<ArticleResponse>(StatusCodes.Status200OK)
            .Produces<Error>(StatusCodes.Status400BadRequest)
            .Produces<Error>(StatusCodes.Status500InternalServerError);
    }

    private static async Task<IResult> Handle(
        [FromBody] AddArticleRequest request,
        [FromServices] IArticleService articleService,
        CancellationToken ct)
    {
        var result = await articleService.CreateAsync(request, ct);

        return result.Match(Results.Ok, ErrorHandler.Handle);
    }
}