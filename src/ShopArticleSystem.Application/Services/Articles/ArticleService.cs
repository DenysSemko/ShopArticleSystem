using FluentValidation;
using ShopArticleSystem.Application.DTOs.Articles;
using ShopArticleSystem.Application.Mappers;
using ShopArticleSystem.Application.Repositories.Articles;
using ShopArticleSystem.Domain.Articles;
using ShopArticleSystem.SharedKernel;

namespace ShopArticleSystem.Application.Services.Articles;

public interface IArticleService
{
    Task<Result<IReadOnlyList<ArticleResponse>>> GetAllAsync(string? name, string? category, CancellationToken cancellationToken);
    Task<Result<ArticleResponse?>> GetByIdAsync(int articleId, CancellationToken cancellationToken);
    Task<Result<ArticleResponse>> CreateAsync(AddArticleRequest request, CancellationToken cancellationToken);
}

public class ArticleService(
    IArticleRepository articleRepository,
    IValidator<AddArticleRequest> addArticleRequestValidator) : IArticleService
{
    public async Task<Result<IReadOnlyList<ArticleResponse>>> GetAllAsync(string? name, string? category, CancellationToken cancellationToken)
    {
        var articles = await articleRepository.GetAllAsync(name, category, cancellationToken);

        IReadOnlyList<ArticleResponse> result = articles
            .OrderBy(a => a.ArticleId)
            .Select(a => a.ToArticleResponse())
            .ToList();

        return Result<IReadOnlyList<ArticleResponse>>.Success(result);
    }
    
    public async Task<Result<ArticleResponse?>> GetByIdAsync(int articleId, CancellationToken cancellationToken)
    {
        var article = await articleRepository.GetByIdAsync(articleId, cancellationToken);

        return article?.ToArticleResponse() ?? Result<ArticleResponse?>.Failure<ArticleResponse?>(ArticleErrors.NotFound);
    }

    public async Task<Result<ArticleResponse>> CreateAsync(AddArticleRequest request, CancellationToken cancellationToken)
    {
        var validation = await addArticleRequestValidator.ValidateAsync(request, cancellationToken);
        if (!validation.IsValid)
        {
            var message = string.Join("; ", validation.Errors.Select(e => e.ErrorMessage));
            return Result<ArticleResponse>.Failure<ArticleResponse>(Error.Validation("article.validation", message));
        }

        var articleId = articleRepository.GenerateArticleId();

        var articleResult = Article.Create(
            articleId,
            request.Name,
            request.Description,
            request.Category,
            request.Price,
            request.Currency);

        if (!articleResult.IsSuccess)
            return Result<ArticleResponse>.Failure<ArticleResponse>(articleResult.Error!);

        var createdArticle = await articleRepository.AddAsync(articleResult.Value!, cancellationToken);

        return Result<ArticleResponse>.Success(createdArticle.ToArticleResponse());
    }
}