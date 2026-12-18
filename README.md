# passwordless-auth-dotnet

[![pipeline](https://github.com/grabreu/passwordless-auth-dotnet/actions/workflows/pipeline.yml/badge.svg?branch=main)](https://github.com/grabreu/passwordless-auth-dotnet/actions/workflows/pipeline.yml)
[![License](https://img.shields.io/github/license/grabreu/passwordless-auth-dotnet)](LICENSE)

Spike: passwordless authentication in .NET. E-mail code sign-in with JWT is built; Google sign-in is planned.

Docs: [`adr`](docs/adr), [`runbooks`](docs/runbooks).

## Run

Requires the .NET SDK in [`global.json`](global.json) and SQL Server LocalDB (installed with Visual Studio). The tests require Docker: they run SQL Server in containers.

Once:

```bash
dotnet tool restore
dotnet user-secrets set "Jwt:SigningKey" "<random string, at least 32 characters>" --project src/Sandbox.Api
```

Then:

```bash
dotnet run --project src/Sandbox.Api
```

In Development the API applies the Users migrations on startup and writes e-mails, including the sign-in code, to the console. Local URL: <http://localhost:5115> (API reference at `/scalar`).

## Commands

```bash
# checks
dotnet format --verify-no-changes
dotnet build
dotnet test

# new migration (Users)
dotnet ef migrations add <Name> --project src/Sandbox.Users --startup-project src/Sandbox.Api --output-dir Persistence/Migrations

# update packages without major bumps
dotnet outdated --upgrade --version-lock Major
```

## Deploy

Not deployed. The pipeline only builds and tests on pull requests and on `main`.

## License

Licensed under the [MIT License](LICENSE).
