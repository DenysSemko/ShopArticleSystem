using ShopArticleSystem.SharedKernel;

namespace ShopArticleSystem.Domain.Articles;

public static class ArticleErrors
{
    public static readonly Error NotFound =
        Error.NotFound("article.not_found", "Article not found");

    public static readonly Error InvalidData =
        Error.Validation("article.invalid_data", "Invalid data");
}