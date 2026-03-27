using ShopArticleSystem.SharedKernel;

namespace ShopArticleSystem.Domain.Articles;

public sealed class Article
{
    public int ArticleId { get; private set; }
    public string Name { get; private set; }
    public string Description { get; private set; }
    public string? Category { get; private set; }
    public decimal Price { get; private set; }
    public string? Currency { get; private set; }
    
    private Article() { }

    public static Result<Article> Create(
        int articleId,
        string name,
        string description,
        string? category,
        decimal price,
        string? currency)
    {
        List<string> errors = [];

        if (articleId <= 0)
            errors.Add("article_id must be greater than 0");

        if (string.IsNullOrWhiteSpace(name))
            errors.Add("name is required");
        else if (name.Trim().Length > 64)
            errors.Add("name cannot exceed 64 characters");

        if (string.IsNullOrWhiteSpace(description))
            errors.Add("description is required");
        else if (description.Trim().Length > 2048)
            errors.Add("description cannot exceed 2048 characters");

        if (!string.IsNullOrWhiteSpace(category) && category.Trim().Length > 64)
            errors.Add("category cannot exceed 64 characters");

        if (price < 0)
            errors.Add("price must be greater than or equal to 0");

        var normCurrency = string.IsNullOrWhiteSpace(currency) ? null : currency.Trim();
        if (price > 0)
        {
            if (string.IsNullOrWhiteSpace(normCurrency))
                errors.Add("currency is required when price is greater than 0");
        }

        if (!string.IsNullOrWhiteSpace(normCurrency))
        {
            if (normCurrency.Length != 3 || !normCurrency.All(char.IsLetter))
                errors.Add("currency must be a 3-letter ISO code");
        }

        if (errors.Count > 0)
        {
            var message = string.Join("; ", errors);
            return Result<Article>.Failure<Article>(Error.Validation("article.invalid_data", message));
        }

        return new Article
        {
            ArticleId = articleId,
            Name = name.Trim(),
            Description = description.Trim(),
            Category = string.IsNullOrWhiteSpace(category) ? null : category.Trim(),
            Price = price,
            Currency = normCurrency?.ToUpperInvariant()
        };
    }
}