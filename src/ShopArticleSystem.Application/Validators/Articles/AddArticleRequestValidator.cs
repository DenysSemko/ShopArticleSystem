using FluentValidation;
using ShopArticleSystem.Application.DTOs.Articles;

namespace ShopArticleSystem.Application.Validators.Articles;

public sealed class AddArticleRequestValidator : AbstractValidator<AddArticleRequest>
{
    public AddArticleRequestValidator()
    {
        RuleFor(x => x.Name)
            .NotEmpty()
            .MaximumLength(64);

        RuleFor(x => x.Description)
            .NotEmpty()
            .MaximumLength(2048);

        RuleFor(x => x.Category)
            .MaximumLength(64)
            .When(x => x.Category is not null);

        RuleFor(x => x.Price)
            .GreaterThanOrEqualTo(0);

        RuleFor(x => x.Currency)
            .Must(x => string.IsNullOrWhiteSpace(x) || (x.Trim().Length == 3 && x.Trim().All(char.IsLetter)))
            .WithMessage("Currency must be a 3-letter code.");

        RuleFor(x => x)
            .Must(x => x.Price == 0 || !string.IsNullOrWhiteSpace(x.Currency))
            .WithMessage("Currency is required when price is greater than 0.");
    }
}