using Application.Common;
using MediatR;
using WebAPI.DTO;

namespace Application.Querys;

public record GetMoviesQuery(
    int Page = 1, 
    int PageSize = 10, 
    string? SortBy = null, 
    bool Descending = false)
    : IRequest<PaginatedList<MovieDto>>;