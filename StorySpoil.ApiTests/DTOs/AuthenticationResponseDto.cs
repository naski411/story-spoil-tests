namespace StorySpoil.ApiTests.DTOs;

public sealed class AuthenticationResponseDto
{
    public string? UserName { get; init; }

    public string? AccessToken { get; init; }
}
