using Application.Commands;
using Application.Validators;
using FluentValidation.TestHelper;
using NUnit.Framework;

namespace IndieFilmPlatform.Tests.Application;

[TestFixture]
public class AddMovieCommandValidatorTests
{
    private AddMovieCommandValidator _validator;

    [SetUp]
    public void SetUp()
    {
        _validator = new AddMovieCommandValidator();
    }

    [Test]
    public void Should_HaveError_WhenTitleIsEmpty()
    {
        var command = new AddMovieCommand("", "Desc", 2025, 90, null, null);
        var result = _validator.TestValidate(command);
        result.ShouldHaveValidationErrorFor(x => x.Title);
    }

    [Test]
    public void Should_NotHaveError_WhenAllValid()
    {
        var command = new AddMovieCommand("Valid Title", "Desc", 2025, 90, null, null);
        var result = _validator.TestValidate(command);
        result.ShouldNotHaveAnyValidationErrors();
    }
}