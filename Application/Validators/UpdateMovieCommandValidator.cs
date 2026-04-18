using Application.Commands;
using FluentValidation;

namespace Application.Validators;

public class UpdateMovieCommandValidator : AbstractValidator<UpdateMovieCommand>
{
    public UpdateMovieCommandValidator()
    {
        RuleFor(x => x.Title).MaximumLength(200).When(x => x.Title != null);
        RuleFor(x => x.Description).MaximumLength(2000).When(x => x.Description != null);
        RuleFor(x => x.Year).InclusiveBetween(1888, DateTime.UtcNow.Year + 2).When(x => x.Year.HasValue);
        RuleFor(x => x.DurationMinutes).GreaterThan(0).When(x => x.DurationMinutes.HasValue);
        When(x => x.Poster != null, () =>
        {
            RuleFor(x => x.Poster!.Length).LessThanOrEqualTo(5 * 1024 * 1024);
            RuleFor(x => x.Poster!.ContentType).Must(t => t == "image/jpeg" || t == "image/png");
        });
    }
}