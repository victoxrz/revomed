# TODO

## Do now (cheap, dev-friendly)

- [ ] Delete the commented antiforgery lines (`SameSite=Strict` + same-origin covers CSRF for JSON endpoints). Revisit only for form/file-upload endpoints.
- [ ] Add `AddProblemDetails`, `UseExceptionHandler`, and `UseStatusCodePages`.
- [ ] Set a fallback authorization policy and mark login (and dev-only OpenAPI/Scalar) with `.AllowAnonymous()`.
- [ ] Throw a clear error if the `DefaultConnection` connection string is missing.
- [ ] Add rate limiting on the login endpoint.

## Accounts / Google auth

- [ ] Add a password set/reset flow (`GeneratePasswordResetTokenAsync`) so an account that
      accepted its invitation through Google (and therefore has no password) has a recovery path.
- [ ] Let patients link/unlink Google from an authenticated session (`/accounts/profile`):
      re-authenticate with the current password, and refuse unlinking when the account has no password.

## Before the first deploy

- [ ] Decide deployment topology: reverse proxy, or ASP.NET serving Angular from `wwwroot`.
- [ ] Decide HTTPS handling based on that:
  - App terminates TLS itself: enable `UseHttpsRedirection` and `UseHsts`.
  - Behind a proxy: leave redirection out, redirect and set HSTS at the proxy, and add `UseForwardedHeaders` (needed for real client IPs in rate limiting).
- [ ] Persist Data Protection keys (Postgres or a volume), otherwise every deploy logs everyone out.
- [ ] Add session revalidation (`OnValidatePrincipal`) so deactivated users and role changes take effect.
- [ ] Add `AddStandardResilienceHandler` to the CNAM client, and set its timeout there instead of `HttpClient.Timeout`.
- [ ] Add health checks if the host needs them.

## Optional

- [ ] Use the `__Host-` cookie prefix.
- [ ] Add per-account login lockout.