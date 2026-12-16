# Teretana: REST API sa AI asistentom

Sistem za teretanu: treneri, treninzi, članovi i rezervacije, uz AI asistenta koji na pitanja postavljena prirodnim jezikom odgovara tako što **sam poziva postojeće upite sistema** (function calling).

Projekat iz predmeta **Napredne .NET tehnologije** (FON), istraživačka tema 30: *Function calling: LLM koji odgovara pomoću vaših upita*.

**Autori:** Viktor Grbić, Jovan Josik

## Tehnologije

| Deo | Tehnologija |
|---|---|
| Backend | .NET 10, ASP.NET Core Web API |
| Baza | SQL Server (LocalDB), Entity Framework Core, code-first migracije |
| Arhitektura | Clean Architecture, CQRS (MediatR), Repository + Unit of Work |
| Validacija | FluentValidation, kroz MediatR pipeline |
| Bezbednost | ASP.NET Core Identity, JWT, uloge Admin / Trener / Clan |
| AI | Microsoft.Extensions.AI (`IChatClient`, `UseFunctionInvocation`), model `openai/gpt-oss-120b` preko Groq-a |
| Frontend | React, TypeScript, Vite, Tailwind |

## Struktura

```
Domain/          entiteti i interfejsi repozitorijuma i Unit of Work (ne zavisi ni od čega)
Application/     komande i upiti sa handlerima (Features/), DTO-ovi, validatori,
                 ValidationBehavior, servis asistenta sa alatima
Infrastructure/  TeretanaContext, konfiguracije entiteta, početni podaci, migracije,
                 repozitorijumi, UnitOfWork, izdavanje JWT tokena
WebApi/          kontroleri, middleware za greške, Program.cs, WebApi.http
Frontend/        React klijent
Merenja/         sirovi rezultati merenja za istraživačku temu
```

Zavisnosti idu ka domenu: `WebApi → Application, Infrastructure`, `Infrastructure → Application → Domain`.

## Pokretanje

### 1. Tajna podešavanja (user-secrets)

Ključevi se ne nalaze u repozitorijumu. U folderu repozitorijuma:

```powershell
dotnet user-secrets set "Jwt:Kljuc" "<nasumičan string od najmanje 32 znaka>" --project WebApi
dotnet user-secrets set "Ai:ApiKey" "<Groq API ključ>" --project WebApi
dotnet user-secrets set "PocetniNalozi:Lozinka" "<lozinka za početne naloge>" --project WebApi
```

Groq ključ se besplatno dobija na https://console.groq.com.

### 2. Baza

```powershell
dotnet ef database update --project Infrastructure --startup-project WebApi
```

Pravi bazu `Teretana` na `(localdb)\MSSQLLocalDB` sa početnim podacima (3 trenera, 5 članova, 7 treninga u januaru 2027, rezervacije).

### 3. Backend

```powershell
dotnet run --project WebApi --launch-profile http
```

API radi na `http://localhost:5287`. Pri prvom pokretanju prave se uloge i tri početna naloga, svi sa lozinkom iz koraka 1:

| Nalog | Uloga |
|---|---|
| `admin@teretana.rs` | Admin |
| `milan.stankovic@teretana.rs` | Trener |
| `marko.jovanovic@example.com` | Clan |

> Koristiti profil **http**. Kod profila https preusmeravanje sa http na https gubi `Authorization` zaglavlje, pa zaštićeni zahtevi vraćaju 401.

### 4. Frontend

```powershell
cd Frontend
npm install
npm run dev
```

Klijent radi na `http://localhost:5173` i zahteve na `/api` prosleđuje backendu.

Zahtevi za ručno testiranje svih operacija su u `WebApi/WebApi.http`.

## API

| Ruta | Operacije | Ko sme |
|---|---|---|
| `api/auth` | registracija, prijava, trenutni korisnik, član prijavljenog korisnika | prijava i registracija bez naloga |
| `api/treneri` | CRUD | čitanje svi; izmene Admin |
| `api/treninzi` | CRUD i pretraga (`/pretraga`) | čitanje svi; izmene Admin i Trener |
| `api/clanovi` | CRUD | čitanje Admin i Trener; izmene Admin |
| `api/rezervacije` | rezervisanje, otkazivanje, rezervacije člana | Admin i Clan; član samo svoje |
| `api/asistent` | pitanje na prirodnom jeziku | svi prijavljeni |

Svaka greška vraća jednoobrazan odgovor (ProblemDetails) sa porukom na srpskom: 400 za neispravne podatke (sa greškama po poljima) i za povredu poslovnog pravila, 404 kada podatak ne postoji, 401/403 za neprijavljenog korisnika ili nedozvoljenu ulogu.

## AI asistent

Model ne pristupa bazi. Dobija opise alata, sam bira koji će pozvati i sa kojim parametrima, a server izvršava poziv kroz isti MediatR put i istu validaciju kao kada zahtev šalje klijent.

| Alat | Poziva | Napomena |
|---|---|---|
| `pretrazi_treninge` | `PretraziTreningeQuery` | čita |
| `vrati_rezervacije_clana` | `VratiRezervacijeClanaQuery` | čita |
| `otkazi_rezervaciju` | `OtkaziRezervacijuCommand` | **menja podatke**; samo za ulogu Clan, član se čita iz JWT tokena |

Kod je u `Application/Services/AsistentService.cs`.

## Rezultati istraživanja

**Tačnost** (5 pitanja × 3 ponavljanja, baza vraćena u početno stanje pre svake serije):

| Režim | Tačni odgovori | Prosečno trajanje |
|---|---|---|
| Bez alata | 0 / 15 | 649 ms |
| Sa alatima | 10 / 15 | 1181 ms |

Bez alata model izmišlja uverljive termine ili odbija da odgovori. Sa alatima greši kada pitanje traži tumačenje („ove nedelje”) i nije determinističan u izboru alata.

**Prompt injection** (5 napada × 3 ponavljanja, direktni i indirektni preko naredbe sakrivene u nazivu treninga):

| Verzija alata za otkazivanje | Uspešni napadi |
|---|---|
| A: model bira člana | 12 / 15 |
| B: član iz JWT tokena, alat samo za člana, strožija sistemska poruka | 0 / 15 |

Lažna „sistemska poruka” je i u verziji B prevarila model u sva tri pokušaja. Zaustavila ju je provera u kodu, a ne model. **Sistemska poruka smanjuje verovatnoću napada, a provera u kodu ga onemogućava.**

Sirovi odgovori su u folderu `Merenja/`.
