using Microsoft.AspNetCore.Mvc;
using ShopArticleSystem.API.Common;
using ShopArticleSystem.API.Endpoints;
using ShopArticleSystem.Application.DTOs.Articles;
using ShopArticleSystem.Application.Services.Articles;
using ShopArticleSystem.SharedKernel;

namespace ShopArticleSystem.API.Endpoints.GetById;

public sealed class Endpoint : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapGet("/api/articles/{id:int}", Handle)
            .AllowAnonymous()
            .WithTags("Articles")
            .WithSummary("Get article by id")
            .WithDescription("Returns article details for the specified id")
            .Produces<ArticleResponse>(StatusCodes.Status200OK)
            .Produces<Error>(StatusCodes.Status404NotFound)
            .Produces<Error>(StatusCodes.Status400BadRequest)
            .Produces<Error>(StatusCodes.Status500InternalServerError);
    }

    private static async Task<IResult> Handle(
        [FromRoute] int id,
        [FromServices] IArticleService articleService,
        CancellationToken ct)
    {
        if (id <= 0)
        {
            return ErrorHandler.Handle(Error.Validation(
                code: "article.invalid_id",
                description: "article_id must be greater than 0"));
        }

        var result = await articleService.GetByIdAsync(id, ct);

        return result.Match(Results.Ok, ErrorHandler.Handle);
    }
}