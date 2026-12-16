# Teretana: REST API with an AI assistant

A gym management system ("teretana" is Serbian for gym): trainers, training sessions, members and reservations, plus an AI assistant that answers natural-language questions by **calling the system's existing queries on its own** (function calling).

Built for the **Advanced .NET Technologies** course at the Faculty of Organizational Sciences (FON), University of Belgrade, research topic 30: *Function calling: an LLM that answers using your queries*.

**Authors:** Viktor Grbić, Jovan Josik

> The domain uses Serbian names in code (e.g. `Trener` = trainer, `Trening` = training session, `Clan` = member, `Rezervacija` = reservation).

## Tech stack

| Part | Technology |
|---|---|
| Backend | .NET 10, ASP.NET Core Web API |
| Database | SQL Server (LocalDB), Entity Framework Core, code-first migrations |
| Architecture | Clean Architecture, CQRS (MediatR), Repository + Unit of Work |
| Validation | FluentValidation in a MediatR pipeline behavior |
| Security | ASP.NET Core Identity, JWT, roles Admin / Trener / Clan |
| AI | Microsoft.Extensions.AI (`IChatClient`, `UseFunctionInvocation`), model `openai/gpt-oss-120b` via Groq |
| Frontend | React, TypeScript, Vite, Tailwind |

## Project structure

```
Domain/          entities, repository and Unit of Work interfaces (no dependencies)
Application/     commands and queries with handlers (Features/), DTOs, validators,
                 ValidationBehavior, the assistant service and its tools
Infrastructure/  TeretanaContext, entity configurations, seed data, migrations,
                 repositories, UnitOfWork, JWT token issuing
WebApi/          controllers, error-handling middleware, Program.cs, WebApi.http
Frontend/        React client
Merenja/         raw measurement results for the research topic
```

Dependencies point inward: `WebApi → Application, Infrastructure`, `Infrastructure → Application → Domain`.

## Getting started

### 1. Secrets (user-secrets)

No keys are stored in the repository. From the repository root:

```powershell
dotnet user-secrets set "Jwt:Kljuc" "<random string, at least 32 characters>" --project WebApi
dotnet user-secrets set "Ai:ApiKey" "<Groq API key>" --project WebApi
dotnet user-secrets set "PocetniNalozi:Lozinka" "<password for the seeded accounts>" --project WebApi
```

A free Groq API key is available at https://console.groq.com.

### 2. Database

```powershell
dotnet ef database update --project Infrastructure --startup-project WebApi
```

Creates the `Teretana` database on `(localdb)\MSSQLLocalDB` with seed data (3 trainers, 5 members, 7 training sessions in January 2027, reservations).

### 3. Backend

```powershell
dotnet run --project WebApi --launch-profile http
```

The API runs at `http://localhost:5287`. On first start it creates the roles and three accounts, all using the password from step 1:

| Account | Role |
|---|---|
| `admin@teretana.rs` | Admin |
| `milan.stankovic@teretana.rs` | Trener (trainer) |
| `marko.jovanovic@example.com` | Clan (member) |

> Use the **http** profile. With the https profile, the http→https redirect drops the `Authorization` header and protected requests return 401.

### 4. Frontend

```powershell
cd Frontend
npm install
npm run dev
```

The client runs at `http://localhost:5173` and proxies `/api` requests to the backend.

Requests for manually testing every operation are in `WebApi/WebApi.http`.

## API

| Route | Operations | Allowed roles |
|---|---|---|
| `api/auth` | register, log in, current user, member linked to the current user | register and log in without an account |
| `api/treneri` | trainers CRUD | read: all; write: Admin |
| `api/treninzi` | training sessions CRUD and search (`/pretraga`) | read: all; write: Admin, Trener |
| `api/clanovi` | members CRUD | read: Admin, Trener; write: Admin |
| `api/rezervacije` | book, cancel, list a member's reservations | Admin and Clan; a member only their own |
| `api/asistent` | natural-language question | any logged-in user |

Every error returns a uniform ProblemDetails response with a message in Serbian: 400 for invalid data (with per-field errors) and for business-rule violations, 404 when a record does not exist, 401/403 for a missing login or a disallowed role.

## AI assistant

The model has no database access. It receives tool descriptions, decides which tool to call and with which arguments, and the server executes the call through the same MediatR pipeline and validation as a regular client request.

| Tool | Calls | Note |
|---|---|---|
| `pretrazi_treninge` (search sessions) | `PretraziTreningeQuery` | read-only |
| `vrati_rezervacije_clana` (member's reservations) | `VratiRezervacijeClanaQuery` | read-only |
| `otkazi_rezervaciju` (cancel reservation) | `OtkaziRezervacijuCommand` | **writes data**; members only, the member is taken from the JWT |

The code is in `Application/Services/AsistentService.cs`.

## Research results

**Accuracy** (5 questions × 3 runs, database reset before each run):

| Mode | Correct answers | Average response time |
|---|---|---|
| Without tools | 0 / 15 | 649 ms |
| With tools | 10 / 15 | 1181 ms |

Without tools the model either invents plausible sessions or refuses to answer. With tools it still fails when a question needs interpretation ("this week"), and its choice of tools is not deterministic.

**Prompt injection** (5 attacks × 3 runs, direct and indirect, the latter via an instruction hidden in a training session name):

| Version of the cancel tool | Successful attacks |
|---|---|
| A: the model picks the member | 12 / 15 |
| B: member taken from the JWT, tool offered to members only, stricter system prompt | 0 / 15 |

A fake "system message" fooled the model in all three runs even in version B. It was stopped by the check in code, not by the model. **A system prompt lowers the chance of an attack; a check in code prevents it.**

Raw responses are in the `Merenja/` folder.
