namespace kbSharpApi.Services;

public class AuthService : IAuthService
{
    private readonly RestApiClient _apiClient;
    private readonly AppAuthenticationStateProvider _authStateProvider;

    public bool IsAuthenticated => _apiClient.IsAuthenticated();

    public AuthService(RestApiClient apiClient, AppAuthenticationStateProvider authStateProvider)
    {
        _apiClient = apiClient;
        _authStateProvider = authStateProvider;
    }

    public async Task<(bool Success, string? Message)> LoginAsync(string username, string password)
    {
        var (success, message) = await _apiClient.LoginAsync(username, password);
        _authStateProvider.NotifyAuthenticationChanged();
        return (success, message);
    }

    public async Task<bool> LogoutAsync()
    {
        var success = await _apiClient.LogoutAsync();
        _authStateProvider.NotifyAuthenticationChanged();
        return success;
    }
}
