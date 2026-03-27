using System.Collections.Concurrent;
using ShopArticleSystem.Domain.Articles;

namespace ShopArticleSystem.Infrastructure.Persistence;

internal static class InMemoryDataStore
{
    private static readonly ConcurrentDictionary<int, Article> Storage = new();
    private static int _nextArticleId;

    public static IReadOnlyCollection<Article> GetAllArticles() => Storage.Values.ToArray();

    public static bool TryGetArticle(int id, out Article? article) => Storage.TryGetValue(id, out article);

    public static Article AddOrUpdateArticle(Article article)
    {
        Storage.AddOrUpdate(article.ArticleId, article, (_, _) => article);
        return article;
    }

    public static int GenerateArticleId()
    {
        return Interlocked.Increment(ref _nextArticleId);
    }
}
