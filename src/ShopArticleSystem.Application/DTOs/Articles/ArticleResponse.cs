namespace ShopArticleSystem.Application.DTOs.Articles;

public sealed record ArticleResponse(
    int ArticleId,
    string Name,
    string Description,
    string? Category,
    decimal Price,
    string? Currency);