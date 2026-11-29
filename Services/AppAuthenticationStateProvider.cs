using System.Security.Claims;
using Microsoft.AspNetCore.Components.Authorization;

namespace kbSharpApi.Services;

/// <summary>
/// Treibt Blazors [Authorize]/AuthorizeRouteView anhand des RestApiClient-Sessionstatus.
/// Wird von AuthService nach Login/Logout benachrichtigt, damit AuthorizeRouteView
/// auf jeder Navigation (nicht nur beim App-Start) neu auswertet.
/// </summary>
public class AppAuthenticationStateProvider : AuthenticationStateProvider
{
    private static readonly AuthenticationState AnonymousState =
        new(new ClaimsPrincipal(new ClaimsIdentity()));

    private readonly RestApiClient _apiClient;

    public AppAuthenticationStateProvider(RestApiClient apiClient)
    {
        _apiClient = apiClient;
    }

    public override Task<AuthenticationState> GetAuthenticationStateAsync()
    {
        if (!_apiClient.IsAuthenticated())
        {
            return Task.FromResult(AnonymousState);
        }

        var identity = new ClaimsIdentity(
            new[] { new Claim(ClaimTypes.Name, "session-user") },
            authenticationType: "SessionKey");

        return Task.FromResult(new AuthenticationState(new ClaimsPrincipal(identity)));
    }

    public void NotifyAuthenticationChanged()
    {
        NotifyAuthenticationStateChanged(GetAuthenticationStateAsync());
    }
}
