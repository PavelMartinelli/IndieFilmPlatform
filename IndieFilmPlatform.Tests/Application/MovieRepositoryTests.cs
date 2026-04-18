using Domain.Entitie;
using Domain.ValueObject;

namespace IndieFilmPlatform.Tests.WebApi;

using Infrastructure.Data;
using Infrastructure.Repositories;
using Microsoft.EntityFrameworkCore;
using NUnit.Framework;
using FluentAssertions;

[TestFixture]
public class MovieRepositoryTests
{
    private AppDbContext _context;
    private MovieRepository _repository;

    [SetUp]
    public void SetUp()
    {
        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
            .Options;
        _context = new AppDbContext(options);
        _repository = new MovieRepository(_context);
    }

    [TearDown]
    public void TearDown()
    {
        _context.Dispose();
    }

    [Test]
    public async Task AddAsync_ShouldSaveMovie()
    {
        var movie = Movie.Create("Test", "Desc", new Year(2025), 90, Guid.NewGuid());
        await _repository.AddAsync(movie);
        await _context.SaveChangesAsync();

        var saved = await _context.Movies.FirstOrDefaultAsync(m => m.Id == movie.Id);
        saved.Should().NotBeNull();
        saved.Title.Should().Be("Test");
    }

    [Test]
    public async Task GetPublishedAsync_ShouldReturnOnlyPublished()
    {
        var creatorId = Guid.NewGuid();
        var publishedMovie = Movie.Create("Pub", "Desc", new Year(2025), 90, creatorId);
        publishedMovie.Publish();
        var unpublishedMovie = Movie.Create("Unpub", "Desc", new Year(2025), 90, creatorId);
        await _context.AddRangeAsync(publishedMovie, unpublishedMovie);
        await _context.SaveChangesAsync();

        var result = _repository.GetPublishedAsync(0, 10, CancellationToken.None);
        
        result

        result.Should().ContainSingle();
        result.First().Title.Should().Be("Pub");
    }
}