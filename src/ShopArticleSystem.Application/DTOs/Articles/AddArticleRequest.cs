namespace ShopArticleSystem.Application.DTOs.Articles;

public sealed record AddArticleRequest(
    string Name,
    string Description,
    string? Category,
    decimal Price,
    string? Currency);