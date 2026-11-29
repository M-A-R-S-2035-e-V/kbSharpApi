namespace kbSharpApi.Services;

public interface IAuthService
{
    Task<(bool Success, string? Message)> LoginAsync(string username, string password);
    Task<bool> LogoutAsync();

    bool IsAuthenticated { get; }
}
