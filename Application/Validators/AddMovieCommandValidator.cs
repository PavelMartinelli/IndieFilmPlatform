using Application.Commands;
using FluentValidation;

namespace Application.Validators;


public class AddMovieCommandValidator : AbstractValidator<AddMovieCommand>
{
    public AddMovieCommandValidator()
    {
        RuleFor(x => x.Title).NotEmpty().MaximumLength(200);
        RuleFor(x => x.Description).MaximumLength(2000);
        RuleFor(x => x.Year).InclusiveBetween(1888, DateTime.UtcNow.Year + 2);
        RuleFor(x => x.DurationMinutes).GreaterThan(0);
        When(x => x.Poster != null, () =>
        {
            RuleFor(x => x.Poster!.Length).LessThanOrEqualTo(5 * 1024 * 1024); // 5 MB
            RuleFor(x => x.Poster!.ContentType).Must(t => t == "image/jpeg" || t == "image/png");
        });
    }
}