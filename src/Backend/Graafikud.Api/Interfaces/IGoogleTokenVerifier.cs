namespace Graafikud.Api.Interfaces
{
    public interface IGoogleTokenVerifier
    {
        Task<GoogleTokenPayload?> VerifyAsync(string idToken, CancellationToken cancellationToken = default);
    }

    public sealed record GoogleTokenPayload(string Subject, string Email, bool EmailVerified);
}
