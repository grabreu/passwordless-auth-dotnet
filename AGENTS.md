# AGENTS.md

Guidelines for AI coding agents working in this repository.
Humans: see [README.md](README.md).

## Project context

Spike: passwordless authentication in .NET. Built so far: Identity with SQL Server and the e-mail sending flow (console only). Planned: e-mail code sign-in and Google sign-in. It is not deployed, has no infrastructure and is not published.

| Path                          | What                                | Stack                                      |
| ----------------------------- | ----------------------------------- | ------------------------------------------ |
| `src/Sandbox.Api`             | API host                            | ASP.NET Core                               |
| `src/Sandbox.Users`           | Sign-in and users                   | ASP.NET Core Identity, EF Core, SQL Server |
| `src/Sandbox.Users.Contracts` | Events other modules may use        | .NET                                       |
| `src/Sandbox.Email`           | E-mail sending                      | .NET                                       |
| `tests`                       | One test project per source project | xUnit                                      |
| `docs/adr`                    | Decision records                    | Markdown                                   |
| `docs/runbooks`               | Manual procedures                   | Markdown                                   |

## Before you start

1. Read the README.
2. Check `docs/adr` for decisions related to your change.

## Ground rules

- **Language:** all code, comments, docs, commit messages and PR descriptions in English.
- **Secrets:** never commit secrets, tokens or OAuth client secrets.
- **Dependencies:** do not add new packages without a clear reason stated in the PR.
- **Decisions:** add an ADR for a new pattern.

## Do not

- Push directly to `main`, force-push, or rewrite history.
- Edit accepted ADRs. Supersede them with a new ADR instead.

## Verifying changes

Run the checks in the README (`Commands`).

## Conventions

- Commits: [Conventional Commits](https://www.conventionalcommits.org), e.g. `docs: update readme`.
- Branches: `<type>/<short-description>`, e.g. `docs/update-readme`.
- Docs: update the README when behavior, commands or configuration change.
