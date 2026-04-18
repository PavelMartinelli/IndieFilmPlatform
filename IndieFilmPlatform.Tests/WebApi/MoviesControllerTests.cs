using System.Net;
using FluentAssertions;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.VisualStudio.TestPlatform.TestHost;
using NUnit.Framework;


namespace IndieFilmPlatform.Tests.WebApi;



[TestFixture]
public class MoviesControllerTests
{
    private WebApplicationFactory<Program> _factory;
    private HttpClient _client;

    [SetUp]
    public void SetUp()
    {
        _factory = new WebApplicationFactory<Program>();
        _client = _factory.CreateClient();
    }

    [TearDown]
    public void TearDown()
    {
        _client.Dispose();
        _factory.Dispose();
    }

    [Test]
    public async Task GetMovies_ShouldReturnOk()
    {
        var response = await _client.GetAsync("/api/movies");
        response.StatusCode.Should().Be(HttpStatusCode.OK);
    }
}