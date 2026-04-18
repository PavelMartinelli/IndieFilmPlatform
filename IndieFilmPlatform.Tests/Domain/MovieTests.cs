using Domain.Entitie;
using Domain.ValueObject;
using FluentAssertions;
using NUnit.Framework;

namespace IndieFilmPlatform.Tests.Domain;


[TestFixture]
public class MovieTests
{
    [Test]
    public void Create_Should_SetPropertiesAndGenerateId()
    {
        // Arrange
        var title = "Test Movie";
        var description = "Description";
        var year = new Year(2025);
        var duration = 90;
        var creatorId = Guid.NewGuid();

        // Act
        var movie = Movie.Create(title, description, year, duration, creatorId);

        // Assert
        movie.Id.Should().NotBeEmpty();
        movie.Title.Should().Be(title);
        movie.Description.Should().Be(description);
        movie.Year.Should().Be(year);
        movie.DurationMinutes.Should().Be(duration);
        movie.CreatorId.Should().Be(creatorId);
        movie.IsPublished.Should().BeFalse();
        movie.CreatedAt.Should().BeCloseTo(DateTime.UtcNow, TimeSpan.FromSeconds(1));
    }

    [Test]
    public void UpdateDetails_Should_ChangeProperties()
    {
        // Arrange
        var movie = CreateSampleMovie();
        var newTitle = "New Title";
        var newDescription = "New Desc";
        var newYear = new Year(2026);
        var newDuration = 120;

        // Act
        movie.UpdateDetails(newTitle, newDescription, newYear, newDuration);

        // Assert
        movie.Title.Should().Be(newTitle);
        movie.Description.Should().Be(newDescription);
        movie.Year.Should().Be(newYear);
        movie.DurationMinutes.Should().Be(newDuration);
    }

    [Test]
    public void AddScreening_Should_AddToCollection()
    {
        // Arrange
        var movie = CreateSampleMovie();
        var screening = Screening.Create(movie.Id, "Cinema", DateTime.UtcNow);

        // Act
        movie.AddScreening(screening);

        // Assert
        movie.Screenings.Should().Contain(screening);
    }

    private Movie CreateSampleMovie()
    {
        return Movie.Create("Test", "Desc", new Year(2025), 90, Guid.NewGuid());
    }
}