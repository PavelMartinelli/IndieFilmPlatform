using Amazon.Runtime;
using Amazon.S3;
using Amazon.S3.Model;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Options;

namespace Application;

public class S3FileStorageService : IFileStorageService
{
    private readonly IAmazonS3 _s3Client;
    private readonly S3Options _options;

    public S3FileStorageService(IOptions<S3Options> options)
    {
        _options = options.Value;
        var config = new AmazonS3Config();
        if (!string.IsNullOrEmpty(_options.ServiceUrl))
        {
            config.ServiceURL = _options.ServiceUrl;
            config.UseHttp = true; // MinIO по умолчанию HTTP, можно переключить на HTTPS
        }
        var credentials = new BasicAWSCredentials(_options.AccessKey, _options.SecretKey);
        _s3Client = new AmazonS3Client(credentials, config);
    }

    private async Task EnsureBucketExistsAsync(CancellationToken ct)
    {
        await _s3Client.EnsureBucketExistsAsync(_options.BucketName);
        var putBucketRequest = new PutBucketRequest { BucketName = _options.BucketName };
        await _s3Client.PutBucketAsync(putBucketRequest, ct);
    }

    public async Task<string> UploadAsync(IFormFile file, string containerName, CancellationToken cancellationToken = default)
    {
        await using var stream = file.OpenReadStream();
        return await UploadAsync(stream, containerName, file.FileName, cancellationToken);
    }

    public async Task<string> UploadAsync(Stream fileStream, string containerName, string fileName, CancellationToken cancellationToken = default)
    {
        await EnsureBucketExistsAsync(cancellationToken);

        var key = $"{containerName}/{Guid.NewGuid()}_{Path.GetFileName(fileName)}";
        var putRequest = new PutObjectRequest
        {
            BucketName = _options.BucketName,
            Key = key,
            InputStream = fileStream,
            AutoCloseStream = true,
            UseChunkEncoding = false
        };

        var response = await _s3Client.PutObjectAsync(putRequest, cancellationToken);
        if (response.HttpStatusCode != System.Net.HttpStatusCode.OK)
            throw new Exception($"S3 upload failed: {response.HttpStatusCode}");

        // Возвращаем публичный URL
        var publicUrl = $"{_options.PublicUrl}/{key}";
        return publicUrl;
    }

    public async Task DeleteAsync(string fileUrl, CancellationToken cancellationToken = default)
    {
        // Из URL извлекаем ключ: предполагаем, что URL имеет вид {PublicUrl}/{containerName}/{fileName}
        var prefix = _options.PublicUrl.TrimEnd('/') + "/";
        if (!fileUrl.StartsWith(prefix))
            throw new ArgumentException("Invalid file URL");

        var key = fileUrl.Substring(prefix.Length);
        var deleteRequest = new DeleteObjectRequest
        {
            BucketName = _options.BucketName,
            Key = key
        };
        await _s3Client.DeleteObjectAsync(deleteRequest, cancellationToken);
    }
}