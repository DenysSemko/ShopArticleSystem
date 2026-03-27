using ShopArticleSystem.Application.DTOs.Articles;
using ShopArticleSystem.Domain.Articles;

namespace ShopArticleSystem.Application.Mappers;

public static class ArticleMappings
{
    public static ArticleResponse ToArticleResponse(this Article article) =>
        new(
            article.ArticleId,
            article.Name,
            article.Description,
            article.Category,
            article.Price,
            article.Currency);
}