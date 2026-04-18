using MediatR;
using Microsoft.AspNetCore.Http;

namespace Application.Commands;


public record AddMovieCommand(
    string Title,
    string Description,
    int Year,
    int DurationMinutes,
    IFormFile? Poster,
    string? VideoUrl
) : IRequest<Guid>;