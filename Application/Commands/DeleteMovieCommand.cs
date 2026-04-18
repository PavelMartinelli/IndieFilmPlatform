using MediatR;

namespace Application.Commands;

public record DeleteMovieCommand(Guid Id) : IRequest;