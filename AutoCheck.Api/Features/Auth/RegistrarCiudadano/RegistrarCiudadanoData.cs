// AutoCheck / INTEC | SRS 1.1 | Source history: Git.

using Npgsql;

namespace AutoCheck.Api.Features.Auth.RegistrarCiudadano;

public sealed class Data(AutoCheckDb db, TimeProvider clock) : IData
{
    public async Task<RegistrationResponse> Execute(RegisterRequest request, HttpContext http, Func<CancellationToken, Task<ProviderRegistration>> createIdentity, CancellationToken ct)
    {
        var email = ApiContract.NormalizeEmail(request.Correo);
        var pending = await Reserve(request.Cedula, email, http.TraceIdentifier, ct);

        // Once reserved, finish within a bounded budget even if the client disconnects.
        using var deadline = new CancellationTokenSource(TimeSpan.FromSeconds(10));
        var operation = deadline.Token;
        await using var tx = await db.Database.BeginTransactionAsync(operation);
        await db.LockAsync("account:" + email, operation);
        await db.LockAsync("citizen-id:" + ApiContract.Hash(request.Cedula), operation);

        ProviderRegistration registered;
        try
        {
            registered = await createIdentity(operation);
        }
        catch (RegistrationRejectedException)
        {
            db.PendingCitizenRegistrations.Remove(pending);
            await db.SaveChangesAsync(operation);
            await tx.CommitAsync(operation);
            throw;
        }

        var account = new UserAccount
        {
            AuthId = registered.AuthId,
            Email = email,
            Name = request.Nombre.Trim(),
            Cedula = request.Cedula
        };
        db.Users.Add(account);
        db.Audit.Add(new() { ActorId = account.Id, At = clock.GetUtcNow(), Operation = "REGISTRO", Entity = account.Id.ToString(), Outcome = "CREADO", Correlation = http.TraceIdentifier });
        db.PendingCitizenRegistrations.Remove(pending);
        try
        {
            await db.SaveChangesAsync(operation);
            await tx.CommitAsync(operation);
        }
        catch (DbUpdateException ex) when (ex.InnerException is PostgresException
            { SqlState: PostgresErrorCodes.UniqueViolation, ConstraintName: "IX_UserAccount_Cedula" })
        {
            throw DuplicateCedula();
        }

        return new RegistrationResponse(account.Id, registered.NeedsConfirmation ? "PENDIENTE_CONFIRMACION" : "ACTIVA");
    }

    private async Task<PendingCitizenRegistration> Reserve(string cedula, string email, string correlation, CancellationToken ct)
    {
        await using var tx = await db.Database.BeginTransactionAsync(ct);
        await db.LockAsync("account:" + email, ct);
        await db.LockAsync("citizen-id:" + ApiContract.Hash(cedula), ct);

        if (await db.Users.AnyAsync(x => x.Cedula == cedula, ct)
            || await db.PendingCitizenRegistrations.AnyAsync(x => x.Cedula == cedula, ct))
        {
            throw DuplicateCedula();
        }
        if (await db.Users.AnyAsync(x => x.Email == email, ct)
            || await db.PendingCitizenRegistrations.AnyAsync(x => x.Email == email, ct))
        {
            throw ApiContract.Conflict(ApiErrorCode.CorreoExistente, "El correo ya está registrado.");
        }

        var pending = new PendingCitizenRegistration
        {
            Cedula = cedula,
            Email = email,
            CreatedAt = clock.GetUtcNow(),
            Correlation = correlation
        };
        db.PendingCitizenRegistrations.Add(pending);
        await db.SaveChangesAsync(ct);
        await tx.CommitAsync(ct);
        return pending;
    }

    private static ApiException DuplicateCedula()
    {
        const string message = "La cédula ya está registrada.";
        return new ApiException(409, ApiErrorCode.CedulaExistente, message)
        {
            Errors = new Dictionary<string, string[]> { ["cedula"] = [message] }
        };
    }
}
