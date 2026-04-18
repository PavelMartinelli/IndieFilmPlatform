using Application.Commands;
using Application.Common;
using Application.Querys;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using WebAPI.DTO;

namespace WebAPI.Controllers;

[ApiController]
[Route("api/[controller]")]
public class MoviesController : ControllerBase
{
    private readonly IMediator _mediator;

    public MoviesController(IMediator mediator)
    {
        _mediator = mediator;
    }

    [HttpGet]
    public async Task<ActionResult<PaginatedList<MovieDto>>> GetMovies([FromQuery] GetMoviesQuery query)
    {
        var result = await _mediator.Send(query);
        return Ok(result);
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<MovieDetailsDto>> GetMovie(Guid id)
    {
        var result = await _mediator.Send(new GetMovieQuery(id));
        return Ok(result);
    }

    [Authorize(Roles = "Creator")]
    [HttpPost]
    public async Task<ActionResult<Guid>> CreateMovie([FromForm] CreateMovieDto dto)
    {
        var command = new AddMovieCommand(
            dto.Title, dto.Description, dto.Year, dto.DurationMinutes,
            dto.Poster, dto.VideoUrl);
        var id = await _mediator.Send(command);
        return CreatedAtAction(nameof(GetMovie), new { id }, id);
    }

    [Authorize(Roles = "Creator,Admin")]
    [HttpPut("{id}")]
    public async Task<IActionResult> UpdateMovie(Guid id, [FromForm] UpdateMovieDto dto)
    {
        var command = new UpdateMovieCommand(
            id, dto.Title, dto.Description, dto.Year,
            dto.DurationMinutes, dto.Poster, dto.VideoUrl);
        await _mediator.Send(command);
        return NoContent();
    }

    [Authorize(Roles = "Creator,Admin")]
    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteMovie(Guid id)
    {
        await _mediator.Send(new DeleteMovieCommand(id));
        return NoContent();
    }
}