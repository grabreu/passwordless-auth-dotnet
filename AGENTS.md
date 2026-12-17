# AGENTS.md

Guidelines for AI coding agents working in this repository.
Humans: see [README.md](README.md).

## Project context

Spike: passwordless authentication in .NET with an e-mail code and Google sign-in. It is not deployed, has no infrastructure and is not published.

| Path            | What              | Stack    |
| --------------- | ----------------- | -------- |
| `docs/adr`      | Decision records  | Markdown |
| `docs/runbooks` | Manual procedures | Markdown |

TODO: add the code paths when the projects exist.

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

TODO: add the checks when there is code.

## Conventions

- Commits: [Conventional Commits](https://www.conventionalcommits.org), e.g. `docs: update readme`.
- Branches: `<type>/<short-description>`, e.g. `docs/update-readme`.
- Docs: update the README when behavior, commands or configuration change.
