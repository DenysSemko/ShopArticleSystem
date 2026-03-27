using AwesomeAssertions;
using FluentValidation;
using FluentValidation.Results;
using NSubstitute;
using ShopArticleSystem.Application.DTOs.Articles;
using ShopArticleSystem.Application.Repositories.Articles;
using ShopArticleSystem.Application.Services.Articles;
using ShopArticleSystem.Domain.Articles;
using ShopArticleSystem.SharedKernel;

namespace ShopArticleSystem.UnitTests.Services;

public class ArticleServicesTests
{
    private readonly IArticleRepository _articleRepository;
    private readonly IValidator<AddArticleRequest> _validator;
    private readonly IArticleService _sut;
    
    public ArticleServicesTests()
    {
        _articleRepository = Substitute.For<IArticleRepository>();
        _validator = Substitute.For<IValidator<AddArticleRequest>>();
        _sut = new ArticleService(_articleRepository, _validator);
    }
    
    [Fact]
    public async Task GetAllAsync_WithValidRequest_ReturnsValidResponse()
    {
        // Arrange
        _articleRepository.GetAllAsync(Arg.Any<string>(), Arg.Any<string>(), Arg.Any<CancellationToken>())
            .Returns(Task.FromResult<IReadOnlyList<Article>>(new List<Article> { Default }));

        // Act
        var result = await _sut.GetAllAsync("Brand", null, CancellationToken.None);

        // Assert
        result.IsSuccess.Should().BeTrue();
        result.Value.Should().NotBeNull();
        result.Value![0].ArticleId.Should().Be(1);
        result.Value![0].Name.Should().Be("Brand Memory Stick");
    }
    
    [Fact]
    public async Task GetAllAsync_WithNotFoundName_ReturnsEmptyList()
    {
        // Arrange
        _articleRepository.GetAllAsync(Arg.Any<string>(), Arg.Any<string>(), Arg.Any<CancellationToken>())
            .Returns(Task.FromResult<IReadOnlyList<Article>>(new List<Article> { Default }));
        _articleRepository.GetAllAsync(Arg.Is<string?>(n => n == "What"), Arg.Any<string>(), Arg.Any<CancellationToken>())
            .Returns(Task.FromResult<IReadOnlyList<Article>>(new List<Article>()));

        // Act
        var result = await _sut.GetAllAsync("What", null, CancellationToken.None);

        // Assert
        result.IsSuccess.Should().BeTrue();
        result.Value.Should().NotBeNull();
        result.Value.Should().BeEmpty();
    }

    [Fact]
    public async Task GetByIdAsync_WithValidRequest_ReturnsValidResponse()
    {
        // Arrange
        _articleRepository.GetByIdAsync(1, Arg.Any<CancellationToken>()).Returns(Task.FromResult<Article?>(Default));
    
        // Act
        var result = await _sut.GetByIdAsync(1, CancellationToken.None);
    
        // Assert
        result.IsSuccess.Should().BeTrue();
        result.Value.Should().NotBeNull();
        result.Value!.ArticleId.Should().Be(1);
        result.Value!.Name.Should().Be("Brand Memory Stick");
    }
    
    [Fact]
    public async Task GetByIdAsync_WithNotFoundArticle_ReturnsError()
    {
        // Arrange
        _articleRepository.GetAllAsync(Arg.Any<string>(), Arg.Any<string>(), Arg.Any<CancellationToken>())
            .Returns(Task.FromResult<IReadOnlyList<Article>>(new List<Article> { Default }));
        _articleRepository.GetByIdAsync(99, Arg.Any<CancellationToken>()).Returns(Task.FromResult<Article?>(null));
    
        // Act
        var result = await _sut.GetByIdAsync(99, CancellationToken.None);
    
        // Assert
        result.IsSuccess.Should().BeFalse();
        result.Error.Should().NotBeNull();
        result.Error!.Type.Should().Be(ErrorType.NotFound);
        result.Error!.Code.Should().Be(ArticleErrors.NotFound.Code);
    }
    
    [Fact]
    public async Task CreateAsync_WithInvalidRequest_ReturnsErrors()
    {
        // Arrange
        var failures = new List<ValidationFailure>
        {
            new("Name", "Name is required"),
            new("Currency", "Currency must be a 3-letter code.")
        };
        
        _validator.ValidateAsync(Arg.Any<AddArticleRequest>(), Arg.Any<CancellationToken>())
            .Returns(Task.FromResult(new ValidationResult(failures)));
    
        // Act
        var result = await _sut.CreateAsync(new AddArticleRequest("", "", null, 10, "1"), CancellationToken.None);
    
        // Assert
        result.IsSuccess.Should().BeFalse();
        result.Error.Should().NotBeNull();
        result.Error!.Type.Should().Be(ErrorType.Validation);
        result.Error!.Code.Should().Be("article.validation");
        result.Error!.Description.Should().Contain("Name is required");
        result.Error!.Description.Should().Contain("Currency must be a 3-letter code.");
        await _articleRepository.DidNotReceiveWithAnyArgs().AddAsync(null!, CancellationToken.None);
    }
    
    [Fact]
    public async Task CreateAsync_WithValidRequest_ReturnsValidResponse()
    {
        // Arrange
        _validator.ValidateAsync(Arg.Any<AddArticleRequest>(), Arg.Any<CancellationToken>())
            .Returns(Task.FromResult(new ValidationResult()));
    
        _articleRepository.GenerateArticleId().Returns(1);
    
        _articleRepository.AddAsync(Arg.Any<Article>(), Arg.Any<CancellationToken>())
            .Returns(ci => Task.FromResult(ci.Arg<Article>()));
    
        var request = new AddArticleRequest("Name", "Description", "Category", 17.89m, Currency: "NOK");
    
        // Act
        var result = await _sut.CreateAsync(request, CancellationToken.None);
    
        // Assert
        result.IsSuccess.Should().BeTrue();
        result.Value.Should().NotBeNull();
        result.Value!.ArticleId.Should().Be(1);
        result.Value!.Name.Should().Be(request.Name);
        result.Value!.Currency.Should().Be(request.Currency!.ToUpperInvariant());
    
        _articleRepository.Received(1).GenerateArticleId();
    }

    private static Article Default => CreateArticle(1, name: "Brand Memory Stick", description: "Branded 16 Gb", category: "USB Flash drive", price: 17.89m, currency: "NOK");
    
    private static Article CreateArticle(int id, string name, string description, string? category = null, decimal price = 0, string? currency = null)
    {
        var created = Article.Create(id, name, description, category, price, currency);
        created.IsSuccess.Should().BeTrue();
        return created.Value!;
    }
}