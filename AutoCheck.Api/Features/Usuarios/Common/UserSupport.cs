// AutoCheck / INTEC | SRS 1.1 | Source history: Git.

using AutoCheck.Api.Features.Usuarios;
using AutoCheck.Api.Features.Usuarios.Common;

namespace AutoCheck.Api.Features.Usuarios.Common;

public static class UserSupport
{
    public static UserResponse Response(UserAccount u) => new(u.Id, u.Email, u.Name, u.Phone, u.Role, u.Permissions.ToImmutableArray(), u.CenterId, u.Active, u.Version, u.ArchivedAt, u.Cedula);
}
