using Application;
using Application.Commands;
using Application.Interfaces;
using Domain.Entitie;
using Domain.Interface;
using Domain.ValueObject;
using MediatR;
using Microsoft.AspNetCore.Http;

public class AddMovieCommandHandler : IRequestHandler<AddMovieCommand, Guid>
{
    private readonly IMovieRepository _movieRepository;
    private readonly IFileStorageService _fileStorage;
    private readonly ICurrentUserService _currentUser;
    private readonly IUnitOfWork _unitOfWork;

    public AddMovieCommandHandler(
        IMovieRepository movieRepository,
        IFileStorageService fileStorage,
        ICurrentUserService currentUser,
        IUnitOfWork unitOfWork)
    {
        _movieRepository = movieRepository;
        _fileStorage = fileStorage;
        _currentUser = currentUser;
        _unitOfWork = unitOfWork;
    }

    public async Task<Guid> Handle(AddMovieCommand request, CancellationToken cancellationToken)
    {
        if (_currentUser.UserId == null)
            throw new UnauthorizedAccessException("User not authenticated");

        var posterUrl = request.Poster != null
            ? await _fileStorage.UploadAsync(request.Poster, "posters", cancellationToken)
            : null;

        var movie = Movie.Create(
            request.Title,
            request.Description,
            new Year(request.Year),
            request.DurationMinutes,
            _currentUser.UserId.Value
        );

        movie.SetPosterUrl(posterUrl);
        movie.SetVideoUrl(request.VideoUrl);
        movie.Publish(); // или IsPublished = true

        await _movieRepository.AddAsync(movie, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return movie.Id;
    }
}