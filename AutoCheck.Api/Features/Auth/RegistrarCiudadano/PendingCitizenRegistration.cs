// AutoCheck / INTEC | SRS 1.1 | Source history: Git.

namespace AutoCheck.Api.Features.Auth.RegistrarCiudadano;

internal sealed class PendingCitizenRegistration
{
    public required string Cedula { get; init; }
    public required string Email { get; init; }
    public required DateTimeOffset CreatedAt { get; init; }
    public required string Correlation { get; init; }
}
