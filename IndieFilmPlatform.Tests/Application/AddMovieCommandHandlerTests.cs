using Application;
using Application.Commands;
using Application.Interfaces;
using Domain.Entitie;
using Domain.Interface;
using FakeItEasy;
using FluentAssertions;
using Microsoft.AspNetCore.Http;
using NUnit.Framework;
using Moq;

namespace IndieFilmPlatform.Tests.Application;


[TestFixture]
public class AddMovieCommandHandlerTests
{
    private Mock<IMovieRepository> _movieRepoMock;
    private Mock<IFileStorageService> _fileStorageMock;
    private Mock<ICurrentUserService> _currentUserMock;
    private Mock<IUnitOfWork> _unitOfWorkMock;
    private AddMovieCommandHandler _handler;

    [SetUp]
    public void SetUp()
    {
        _movieRepoMock = new Mock<IMovieRepository>();
        _fileStorageMock = new Mock<IFileStorageService>();
        _currentUserMock = new Mock<ICurrentUserService>();
        _unitOfWorkMock = new Mock<IUnitOfWork>();
        _handler = new AddMovieCommandHandler(
            _movieRepoMock.Object,
            _fileStorageMock.Object,
            _currentUserMock.Object,
            _unitOfWorkMock.Object);
    }

    [Test]
    public async Task Handle_ValidCommand_ShouldCreateAndReturnId()
    {
        // Arrange
        var userId = Guid.NewGuid();
        _currentUserMock.Setup(x => x.UserId).Returns(userId);
        _fileStorageMock.Setup(x => x.UploadAsync(It.IsAny<IFormFile>(), "posters", It.IsAny<CancellationToken>()))
            .ReturnsAsync("http://fakeurl.com/poster.jpg");

        var command = new AddMovieCommand("Title", "Desc", 2025, 90, null, null);

        // Act
        var result = await _handler.Handle(command, CancellationToken.None);

        // Assert
        result.Should().NotBeEmpty();
        _movieRepoMock.Verify(x => x.AddAsync(It.IsAny<Movie>(), It.IsAny<CancellationToken>()), Times.Once);
        _unitOfWorkMock.Verify(x => x.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
    }

    [Test]
    public void Handle_UserNotAuthenticated_ShouldThrow()
    {
        _currentUserMock.Setup(x => x.UserId).Returns((Guid?)null);
        var command = new AddMovieCommand("Title", "Desc", 2025, 90, null, null);

        AsyncTestDelegate act = async () => await _handler.Handle(command, CancellationToken.None);
        Assert.That(act, Throws.TypeOf<UnauthorizedAccessException>());
    }
}