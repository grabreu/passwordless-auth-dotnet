# passwordless-auth-dotnet

[![pipeline](https://github.com/grabreu/passwordless-auth-dotnet/actions/workflows/pipeline.yml/badge.svg?branch=main)](https://github.com/grabreu/passwordless-auth-dotnet/actions/workflows/pipeline.yml)
[![License](https://img.shields.io/github/license/grabreu/passwordless-auth-dotnet)](LICENSE)

Spike: passwordless authentication in .NET. E-mail code sign-in with JWT is built; Google sign-in is planned.

Docs: [`adr`](docs/adr), [`runbooks`](docs/runbooks).

## Run

Requires the .NET 11 SDK and Docker.

Once, after setting the password in `.env` (from `.env.example`):

```bash
dotnet tool restore
dotnet user-secrets set "ConnectionStrings:SqlServer" "Server=127.0.0.1;Database=Sandbox;User Id=sa;Password=<password>;TrustServerCertificate=True" -p src/Sandbox.Api
dotnet user-secrets set "Jwt:SigningKey" "<random string, at least 32 characters>" -p src/Sandbox.Api
```

Then:

```bash
docker compose up -d --wait
dotnet ef database update -c UsersDbContext -p src/Sandbox.Users -s src/Sandbox.Api
dotnet ef database update -c EmailDbContext -p src/Sandbox.Email -s src/Sandbox.Api
dotnet run --project src/Sandbox.Api
```

At most 50 e-mails are sent per UTC day (`Email:DailyLimit`). Past the limit, the sign-in request returns `503`.

API reference: <http://localhost:5115>. E-mails sent locally: <http://localhost:8025>.

## Commands

```bash
# checks
dotnet format --verify-no-changes
dotnet build
dotnet test

# new migration
dotnet ef migrations add <Name> -c UsersDbContext -p src/Sandbox.Users -s src/Sandbox.Api
dotnet ef migrations add <Name> -c EmailDbContext -p src/Sandbox.Email -s src/Sandbox.Api

# update packages without major bumps
dotnet outdated -u -vl Major
```

## Deploy

Not deployed. The pipeline only builds and tests on pull requests and on `main`.

## License

Licensed under the [MIT License](LICENSE).
