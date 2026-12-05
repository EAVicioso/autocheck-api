"""Keep CI strict while permitting reviewed changes to QR and citizen registration."""
import json
import subprocess
import sys

oasdiff, baseline, current = sys.argv[1:]
result = subprocess.run(
    [oasdiff, "breaking", baseline, current, "--format", "json", "--fail-on", "ERR"],
    capture_output=True, text=True, encoding="utf-8", check=False,
)
if result.stderr:
    print(result.stderr, file=sys.stderr, end="")
if result.stdout:
    print(result.stdout, end="")
if result.returncode == 0:
    sys.exit(0)
if result.returncode != 1:
    sys.exit(result.returncode)

changes = json.loads(result.stdout)
errors = [change for change in changes if change["level"] >= 3]
approved_changes = {
    (
        "response-required-property-removed", "GET", "VerificarCertificado",
        "/api/certificados/{id}/verificacion",
        "removed the required property `integridad` from the response with the `200` status",
    ),
    (
        "new-required-request-property", "POST", "RegistrarCiudadano", "/api/auth/registro",
        "added the new required request property `cedula`",
    ),
}
observed = {
    tuple(change[key] for key in ("id", "operation", "operationId", "path", "text"))
    for change in errors
}
approved = len(errors) == len(observed) and bool(observed) and observed <= approved_changes
if approved:
    print("Approved contract changes: QR public fields and coordinated citizen registration.")
sys.exit(0 if approved else 1)
