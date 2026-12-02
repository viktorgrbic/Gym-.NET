# Teretana: frontend

Klijentska aplikacija za Teretana REST API (React 19 + TypeScript + Vite + Tailwind CSS).

## Pokretanje

1. Pokrenuti **WebApi** sa profilom **http** (adresa `http://localhost:5287`).
   Profil https preusmerava zahtev i pri tome gubi zaglavlje `Authorization`.
2. U folderu `Frontend`:

   ```powershell
   npm install
   npm run dev
   ```

3. Otvoriti `http://localhost:5173`.

Vite prosleđuje sve zahteve `/api/...` na `http://localhost:5287` (podešeno u `vite.config.ts`),
pa na backendu nije potrebno podešavanje CORS-a.

Ostale komande: `npm run typecheck` (provera tipova) i `npm run build` (produkcioni build u `dist/`).

## Stranice i uloge

| Stranica | Ruta | Ko vidi | Šta radi |
|---|---|---|---|
| Prijava / registracija | `/prijava` | svi | JWT prijava; novi nalog dobija ulogu `Clan` |
| Treninzi | `/` | svi prijavljeni | pretraga (`GET api/treninzi/pretraga`), popunjenost; Član rezerviše i otkazuje; Admin i Trener dodaju, menjaju i brišu |
| Moje rezervacije | `/moje-rezervacije` | Član | predstojeće i ranije rezervacije, otkazivanje |
| AI asistent | `/asistent` | svi prijavljeni | pitanja sa alatima, bez alata ili uporedo (oba režima); prikaz pozvanih alata i trajanja |
| Treneri | `/treneri` | svi prijavljeni | pregled; Admin dodaje, menja i briše |
| Članovi | `/clanovi` | Admin, Trener | pretraga i pregled rezervacija člana; Admin dodaje, menja i briše članove i rezerviše u njihovo ime |

Nalog uloge `Clan` povezuje se sa članom teretane preko iste email adrese (ruta `GET api/auth/ja/clan`).

## Struktura

```
src/
  api.ts            tipovi DTO-ova i pozivi API-ja (token, greške, ProblemDetails)
  auth.tsx          sesija (token u localStorage), uloge, povezani član
  format.ts         prikaz datuma i vremena
  components/
    ui.tsx          dugmad, polja, modal, potvrda, obaveštenja
    Layout.tsx      zaglavlje i navigacija
    Markdown.tsx    prikaz odgovora modela (tabele, liste, podebljano)
  pages/            stranice iz tabele iznad
```
