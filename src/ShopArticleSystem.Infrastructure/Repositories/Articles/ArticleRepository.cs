using ShopArticleSystem.Application.Repositories.Articles;
using ShopArticleSystem.Domain.Articles;
using ShopArticleSystem.Infrastructure.Persistence;

namespace ShopArticleSystem.Infrastructure.Repositories.Articles;

public sealed class ArticleRepository : IArticleRepository
{
    public async Task<IReadOnlyList<Article>> GetAllAsync(string? name, string? category, CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();

        IEnumerable<Article> query = InMemoryDataStore.GetAllArticles();

        if (!string.IsNullOrWhiteSpace(name))
        {
            var term = name.Trim();
            query = query.Where(a =>
                a.Name?.IndexOf(term, StringComparison.OrdinalIgnoreCase) >= 0);
        }

        if (!string.IsNullOrWhiteSpace(category))
        {
            var cat = category.Trim();
            query = query.Where(a => string.Equals(a.Category, cat, StringComparison.Ordinal));
        }

        var items = query
            .OrderBy(a => a.ArticleId)
            .ToList()
            .AsReadOnly();
        
        return await Task.FromResult(items);
    }

    public async Task<Article?> GetByIdAsync(int articleId, CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();
        InMemoryDataStore.TryGetArticle(articleId, out var article);
        return await Task.FromResult(article);
    }

    public async Task<Article> AddAsync(Article article, CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();

        InMemoryDataStore.AddOrUpdateArticle(article);
        return await Task.FromResult(article);
    }
    
    public int GenerateArticleId()
    {
        return InMemoryDataStore.GenerateArticleId();
    }
}