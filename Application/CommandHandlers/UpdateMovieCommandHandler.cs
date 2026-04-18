using Application.Commands;
using Application.Common;
using Application.Interfaces;
using Domain.Entitie;
using Domain.Enum;
using Domain.Interface;
using Domain.ValueObject;
using MediatR;

namespace Application.CommandHandlers;

public class UpdateMovieCommandHandler : IRequestHandler<UpdateMovieCommand>
{
    private readonly IMovieRepository _movieRepository;
    private readonly IFileStorageService _fileStorage;
    private readonly ICurrentUserService _currentUser;
    private readonly IUnitOfWork _unitOfWork;

    public UpdateMovieCommandHandler(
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

    public async Task Handle(UpdateMovieCommand request, CancellationToken cancellationToken)
    {
        var movie = await _movieRepository.GetByIdAsync(request.Id, cancellationToken);
        if (movie == null)
            throw new NotFoundException(nameof(Movie), request.Id);

        if (movie.CreatorId != _currentUser.UserId && _currentUser.Role != UserRole.Admin)
            throw new ForbiddenAccessException();

        if (request.Title != null)
            movie.UpdateDetails(request.Title, request.Description ?? movie.Description,
                request.Year.HasValue ? new Year(request.Year.Value) : movie.Year,
                request.DurationMinutes ?? movie.DurationMinutes);

        if (request.Poster != null)
        {
            if (movie.PosterUrl != null)
                await _fileStorage.DeleteAsync(movie.PosterUrl, cancellationToken);
            var newPosterUrl = await _fileStorage.UploadAsync(request.Poster, "posters", cancellationToken);
            movie.SetPosterUrl(newPosterUrl);
        }

        if (request.VideoUrl != null)
            movie.SetVideoUrl(request.VideoUrl);

        await _movieRepository.UpdateAsync(movie);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
    }
}