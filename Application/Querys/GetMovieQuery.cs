using MediatR;
using WebAPI.DTO;

namespace Application.Querys;

public record GetMovieQuery(Guid Id) : IRequest<MovieDetailsDto>;