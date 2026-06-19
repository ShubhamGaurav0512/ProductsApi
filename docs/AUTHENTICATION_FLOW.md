# Authentication Flow (High Level)

This API uses **JWT (JSON Web Token) Bearer authentication**. Read-only
endpoints (`GET`) are public; write endpoints (`POST`, `PUT`, `DELETE`)
require a valid token.

## Flow

1. **Client logs in**
   `POST /api/auth/login` with `{ "username": "...", "password": "..." }`.
2. **Server validates credentials**
   The demo implementation checks against values in configuration
   (`Demo:Username` / `Demo:Password`). Swap this for a real user store
   (ASP.NET Identity, an external IdP, etc.) before production use.
3. **Server issues a signed JWT**
   The token is signed with `Jwt:Key` (HMAC-SHA256) and includes the
   username, an expiry (`Jwt:ExpiryMinutes`, default 60 min), issuer, and
   audience claims.
4. **Client stores the token** and attaches it to subsequent requests:
   ```
   Authorization: Bearer <token>
   ```
5. **Server validates the token on every protected request**
   The JWT middleware checks the signature, issuer, audience, and
   expiry automatically before the request reaches the controller.
6. **Access granted or denied**
   Valid token → request proceeds. Missing/expired/invalid token → `401
   Unauthorized`.

## Sequence

```
Client                         API
  |--- POST /api/auth/login -->|
  |                            |--- validate credentials
  |<-- 200 { token } ----------|
  |                            |
  |--- POST /api/products  --->|
  |    Authorization: Bearer T |--- validate JWT signature/expiry
  |<-- 201 Created -------------|
```

## Notes for production hardening

- Replace the hardcoded demo user with a real identity provider.
- Store `Jwt:Key` in a secrets manager, not in `appsettings.json`.
- Consider adding refresh tokens for longer-lived sessions.
- Enforce HTTPS so tokens are never sent over plain HTTP.
