using Microsoft.AspNetCore.Http;

namespace Application;

public interface IFileStorageService
{
    Task<string?> UploadAsync(IFormFile requestPoster, string posters, CancellationToken cancellationToken);
    Task DeleteAsync(string moviePosterUrl, CancellationToken cancellationToken);
}