# CLAUDE.md

This file provides guidance to Claude Code (claude.ai/code) when working with code in this repository.

## How I want to work

- This is a learning project. Explain what you are about to do and why
  before you write code, and wait for my approval.
- Work in small steps. One small piece at a time, never a whole slice.
- You may commit after each step that works and passes its tests. Use a
  short, clear commit message. You do not need to show it to me first.
- Never push. I push myself, once per slice.
- Never work on the main branch. Each slice has its own branch.
- Use only generated test data. Never real member information.
- Business rules go in the domain layer, never in controllers.
- Every change needs a test.
- If a decision has more than one reasonable option, stop and ask me,
  then record it in docs/decisions.

## Current state

Finds mismatches between an agency's member list (CSV) and a carrier's 834 enrollment file, and tracks each one until it is resolved.

Only the skeleton exists so far: an API with a `/health` endpoint, its test project, and an Aspire AppHost that starts the API. There are no features, database, queue, Worker or web app yet.

`docs/01` to `docs/05` and `docs/decisions/` are the source of truth for the design. Read the relevant one before implementing something, and update it when a design changes.

## Commands

Run these from the repository root. They need the .NET 10 SDK, which `global.json` pins.

```bash
dotnet build
dotnet test
dotnet test --filter-method "*Health_returns_200*"   # one test
dotnet test --filter-class "*HealthEndpointTests"    # one test class
dotnet run --project src/EnrollmentReconciliation.AppHost   # everything, with the dashboard
dotnet run --project src/EnrollmentReconciliation.Api --launch-profile http   # only the API, on http://localhost:5042
```

- The AppHost prints a dashboard link with a login token that changes on each run.
- Tests use xUnit v3 on Microsoft.Testing.Platform (set in `global.json`).
- No separate lint command is set up.
- CI (`.github/workflows/ci.yml`) runs on pull requests and pushes to main. It builds with `-warnaserror`, so a warning fails it.
- The AppHost has no automated test yet. This was agreed, to be revisited when it starts more than the API. Until then, check AppHost changes by running it.

## Architecture (decided, mostly not built)

- Web app: React, TypeScript. Contains no business rules.
- API: ASP.NET Core
- Worker: .NET worker service
- Queue: RabbitMQ
- Database: PostgreSQL (mismatches and history)
- File storage: Azure Blob Storage (raw uploads)
- Cache: Redis (dashboard summary numbers only)
- Local development: the Aspire AppHost starts the parts together (decision 004). Add .NET projects with `AddDotnetProject`; many online examples use the older `AddProject`.

**The API never does slow work.** On upload it saves the file to blob storage, publishes a message and replies. The Worker parses files and runs comparisons. Peak load is about 5x the average because most agencies upload in the same morning hours; the queue absorbs that.

**It is a modular monolith.** The modules are Files, Comparisons and Mismatches. The API and Worker are separate programs that share this code. A module must not reach into another module's tables; decision 001 expects a test to enforce this.

## Constraints that affect most code

- **Tenancy:** agencies are separated by PostgreSQL row-level security, not only by query filters. Every table has an agency ID, and every connection must declare its agency before querying. If it doesn't, queries return no rows, so check this first when results are unexpectedly empty. The Worker serves many agencies and must switch agency between jobs.
- **Idempotency:** queue messages can be delivered twice, users can upload the same file twice, and interrupted processing must resume where it stopped. None of these may lose or duplicate a mismatch.
- **Files:** a file is accepted or rejected as a whole, and a rejection names the bad line. Files never change after upload; a correction is a new file.
- **Volume:** stream files and write in batches. Never load a whole file or insert row by row. The targets are 100,000 members compared in under 5 minutes, and files of up to about 500,000 members.
- **Mismatch states:** only Open → Assigned, Assigned → Resolved (note required) and Resolved → Assigned (reopened) are allowed. Every move is written to history, which is append-only.
- **Privacy:** never write member details to logs. The Admin role cannot see member data.

The full list of domain rules is in `docs/04-domain.md`.

## Vocabulary

Use the terms in `docs/04-domain.md` (Agency, User, Member, File, Comparison, Mismatch) identically in code, database and docs. A Member is a person in a file who never logs in; a User is a person who works at an agency.

## Scope

Anything not in `docs/02-requirements.md` is out of scope for version one. Requirements 1 to 5 are built before 6 to 10. In particular:

- Version one reads a simplified 834 format, not the full standard.
- There is no connection to carriers. A person uploads the 834 file.
- Ideas in `docs/later.md` (microservices, SignalR, AKS, Bicep, dead-letter queue and others) wait until the first version works.

## Open questions

These are undecided. Ask instead of choosing silently when work depends on one:

- How to match a person across files when the member ID is missing or different.
- How to recognise the same mismatch across comparisons. The current leaning is one mismatch, found again.
- Whether a new comparison closes old mismatches that no longer appear.
- How long to keep uploaded files. The estimates assume 90 days, but the requirements leave it open.
- How to stop one very large agency from occupying the workers (more workers plus a per-agency limit is the idea so far).

## Documentation conventions

- Decision records are `docs/decisions/NNN-slug.md` with the sections Problem, Options, Decision, Why and Cost.
- Docs are written in plain, first-person English, wrapped at about 72 characters.
- The diagrams are PNGs with no editable source in the repository. If a change makes one outdated, say so.
