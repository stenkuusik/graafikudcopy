namespace Frontend.Web.Services.Api;

/// <summary>
/// Attaches the Bearer token from AuthStateService to every outgoing API request.
/// Registered as a DelegatingHandler on all typed HttpClients that call the backend.
/// </summary>
public sealed class AuthTokenHandler : DelegatingHandler
{
    private readonly AuthStateService _authState;

    public AuthTokenHandler(AuthStateService authState)
    {
        _authState = authState;
    }

    protected override Task<HttpResponseMessage> SendAsync(
        HttpRequestMessage request,
        CancellationToken cancellationToken)
    {
        if (!string.IsNullOrEmpty(_authState.AccessToken))
        {
            request.Headers.Authorization =
                new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", _authState.AccessToken);
        }

        return base.SendAsync(request, cancellationToken);
    }
}
