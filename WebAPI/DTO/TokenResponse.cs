namespace Application.DTO;

public record TokenResponse
{
    public string AccessToken { get; set; }
    public string RefreshToken { get; set; }

    public TokenResponse(string accessToken, string refreshToken)
    {
        AccessToken = accessToken;
        RefreshToken = refreshToken;
    }

    public TokenResponse((string accessToken, string refreshToken) tokenPair)
        : this(tokenPair.accessToken, tokenPair.refreshToken)
    { }
}