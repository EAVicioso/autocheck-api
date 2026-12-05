// AutoCheck / INTEC | SRS 1.1 | Source history: Git.

using Microsoft.AspNetCore.Http.HttpResults;
using AutoCheck.Api.Features.Auth.Common;
using static AutoCheck.Api.Features.Auth.Common.AuthSupport;
namespace AutoCheck.Api.Features.Auth.RegistrarCiudadano;

public sealed class Validator : AbstractValidator<RegisterRequest>
{
    public Validator()
    {
        RuleFor(x => x.Correo).NotEmpty().EmailAddress().MaximumLength(254);
        RuleFor(x => x.Nombre).NotEmpty().MaximumLength(120);
        RuleFor(x => x.Cedula).Cascade(CascadeMode.Stop)
            .NotEmpty().WithMessage("Indica tu cédula.")
            .Matches(@"\A[0-9]{3}-[0-9]{7}-[0-9]\z").WithMessage("Escribe la cédula con el formato XXX-XXXXXXX-X.");
        Password(RuleFor(x => x.Contrasena));
    }
}
