using Application.Commands;
using Application.Common;
using Application.Interfaces;
using Domain.Entitie;
using Domain.Enum;
using Domain.Interface;
using MediatR;

namespace Application.CommandHandlers;

public class DeleteMovieCommandHandler : IRequestHandler<DeleteMovieCommand>
{
    private readonly IMovieRepository _movieRepository;
    private readonly ICurrentUserService _currentUser;
    private readonly IUnitOfWork _unitOfWork;

    public DeleteMovieCommandHandler(IMovieRepository movieRepository, ICurrentUserService currentUser, IUnitOfWork unitOfWork)
    {
        _movieRepository = movieRepository;
        _currentUser = currentUser;
        _unitOfWork = unitOfWork;
    }

    public async Task Handle(DeleteMovieCommand request, CancellationToken cancellationToken)
    {
        var movie = await _movieRepository.GetByIdAsync(request.Id, cancellationToken);
        if (movie == null)
            throw new NotFoundException(nameof(Movie), request.Id);

        if (movie.CreatorId != _currentUser.UserId && _currentUser.Role != UserRole.Admin)
            throw new ForbiddenAccessException();

        await _movieRepository.DeleteAsync(movie);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
    }
}