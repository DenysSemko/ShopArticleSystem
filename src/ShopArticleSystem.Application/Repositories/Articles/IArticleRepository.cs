using ShopArticleSystem.Domain.Articles;

namespace ShopArticleSystem.Application.Repositories.Articles;

public interface IArticleRepository
{
    Task<IReadOnlyList<Article>> GetAllAsync(string? name, string? category, CancellationToken cancellationToken);
    Task<Article?> GetByIdAsync(int articleId, CancellationToken cancellationToken);
    Task<Article> AddAsync(Article article, CancellationToken cancellationToken);
    int GenerateArticleId();
}