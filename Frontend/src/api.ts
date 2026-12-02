// Tipovi odgovaraju DTO-ovima iz WebApi (System.Text.Json salje imena u camelCase)

export type TokenDto = { token: string; istice: string; email: string; uloge: string[] };
export type RegistracijaUlaz = { email: string; lozinka: string; ime: string; prezime: string; tipClanarine: string };

export type TrenerDto = { id: number; ime: string; prezime: string; email: string; specijalnost: string };
export type TrenerUlaz = Omit<TrenerDto, "id">;

export type TreningDto = {
  id: number;
  naziv: string;
  datumIVreme: string;
  trajanjeMin: number;
  kapacitet: number;
  trenerId: number;
};
export type TreningUlaz = Omit<TreningDto, "id">;
export type TreningPretragaDto = TreningDto & { slobodnaMesta: number; trener: string };

export type ClanDto = {
  id: number;
  ime: string;
  prezime: string;
  email: string;
  datumUclanjenja: string;
  tipClanarine: string;
};
export type KreirajClanUlaz = Omit<ClanDto, "id">;
export type IzmeniClanUlaz = Omit<ClanDto, "id" | "datumUclanjenja">;

export type RezervacijaDto = {
  clanId: number;
  treningId: number;
  nazivTreninga: string;
  datumIVremeTreninga: string;
  datumRezervacije: string;
  status: "Aktivna" | "Otkazana" | string;
};

export type PozivAlataDto = { alat: string; parametri: string };
export type AsistentOdgovorDto = { odgovor: string; pozvaniAlati: PozivAlataDto[]; trajanjeMs: number };

export type FilterPretrage = {
  naziv?: string;
  trenerId?: number;
  datumOd?: string;
  datumDo?: string;
  posleSata?: number;
  samoSlobodni?: boolean;
};

export const KLJUC_SESIJE = "teretana.sesija";
export const DOGADJAJ_ODJAVE = "teretana:odjava";

// Greska iz API-ja: status + poruka iz ProblemDetails (+ greske po poljima kod validacije)
export class ApiGreska extends Error {
  status: number;
  polja?: Record<string, string[]>;

  constructor(status: number, poruka: string, polja?: Record<string, string[]>) {
    super(poruka);
    this.status = status;
    this.polja = polja;
  }

  // Sve poruke u jednoj listi (za prikaz korisniku)
  get svePoruke(): string[] {
    if (!this.polja) return [this.message];
    return Object.values(this.polja).flat();
  }
}

function procitajToken(): string | null {
  try {
    const sirovo = localStorage.getItem(KLJUC_SESIJE);
    return sirovo ? (JSON.parse(sirovo) as TokenDto).token : null;
  } catch {
    return null;
  }
}

async function zahtev<T>(metod: string, putanja: string, telo?: unknown): Promise<T> {
  const zaglavlja: Record<string, string> = {};
  const token = procitajToken();
  if (token) zaglavlja.Authorization = `Bearer ${token}`;
  if (telo !== undefined) zaglavlja["Content-Type"] = "application/json";

  let odgovor: Response;
  try {
    odgovor = await fetch(putanja, {
      method: metod,
      headers: zaglavlja,
      body: telo !== undefined ? JSON.stringify(telo) : undefined,
    });
  } catch {
    throw new ApiGreska(0, "Server nije dostupan. Proverite da li je WebApi pokrenut (profil http).");
  }

  if (odgovor.status === 204) return undefined as T;

  const tekst = await odgovor.text();
  let podaci: any = null;
  if (tekst) {
    try {
      podaci = JSON.parse(tekst);
    } catch {
      podaci = null;
    }
  }

  if (!odgovor.ok) {
    // Istekao ili nevazeci token: aplikacija odjavljuje korisnika
    if (odgovor.status === 401 && token) window.dispatchEvent(new Event(DOGADJAJ_ODJAVE));

    let poruka: string;
    if (odgovor.status === 403) poruka = "Nemate dozvolu za ovu operaciju.";
    else if (odgovor.status === 401 && token) poruka = "Sesija je istekla. Prijavite se ponovo.";
    // Prazan odgovor 5xx dolazi od Vite proksija kada WebApi nije pokrenut
    else if (odgovor.status >= 500 && !podaci) poruka = "Server nije dostupan. Proverite da li je WebApi pokrenut (profil http).";
    else poruka = podaci?.detail ?? podaci?.title ?? `Greška ${odgovor.status}`;

    throw new ApiGreska(odgovor.status, poruka, podaci?.errors);
  }

  return podaci as T;
}

function upit(filter: FilterPretrage): string {
  const p = new URLSearchParams();
  if (filter.naziv) p.set("naziv", filter.naziv);
  if (filter.trenerId) p.set("trenerId", String(filter.trenerId));
  if (filter.datumOd) p.set("datumOd", filter.datumOd);
  if (filter.datumDo) p.set("datumDo", filter.datumDo);
  if (filter.posleSata !== undefined) p.set("posleSata", String(filter.posleSata));
  if (filter.samoSlobodni) p.set("samoSlobodni", "true");
  const s = p.toString();
  return s ? `?${s}` : "";
}

export const api = {
  // Nalozi
  prijava: (email: string, lozinka: string) => zahtev<TokenDto>("POST", "/api/auth/prijava", { email, lozinka }),
  registracija: (d: RegistracijaUlaz) => zahtev<TokenDto>("POST", "/api/auth/registracija", d),
  mojClan: () => zahtev<ClanDto>("GET", "/api/auth/ja/clan"),

  // Treneri
  treneri: () => zahtev<TrenerDto[]>("GET", "/api/treneri"),
  kreirajTrenera: (d: TrenerUlaz) => zahtev<TrenerDto>("POST", "/api/treneri", d),
  izmeniTrenera: (id: number, d: TrenerUlaz) => zahtev<TrenerDto>("PUT", `/api/treneri/${id}`, d),
  obrisiTrenera: (id: number) => zahtev<void>("DELETE", `/api/treneri/${id}`),

  // Treninzi
  pretraziTreninge: (f: FilterPretrage) => zahtev<TreningPretragaDto[]>("GET", `/api/treninzi/pretraga${upit(f)}`),
  kreirajTrening: (d: TreningUlaz) => zahtev<TreningDto>("POST", "/api/treninzi", d),
  izmeniTrening: (id: number, d: TreningUlaz) => zahtev<TreningDto>("PUT", `/api/treninzi/${id}`, d),
  obrisiTrening: (id: number) => zahtev<void>("DELETE", `/api/treninzi/${id}`),

  // Clanovi
  clanovi: () => zahtev<ClanDto[]>("GET", "/api/clanovi"),
  kreirajClana: (d: KreirajClanUlaz) => zahtev<ClanDto>("POST", "/api/clanovi", d),
  izmeniClana: (id: number, d: IzmeniClanUlaz) => zahtev<ClanDto>("PUT", `/api/clanovi/${id}`, d),
  obrisiClana: (id: number) => zahtev<void>("DELETE", `/api/clanovi/${id}`),

  // Rezervacije
  rezervacijeClana: (clanId: number) => zahtev<RezervacijaDto[]>("GET", `/api/rezervacije/clan/${clanId}`),
  rezervisi: (clanId: number, treningId: number) =>
    zahtev<RezervacijaDto>("POST", "/api/rezervacije", { clanId, treningId }),
  otkazi: (clanId: number, treningId: number) =>
    zahtev<RezervacijaDto>("PUT", `/api/rezervacije/${clanId}/${treningId}/otkazi`),

  // AI asistent
  pitaj: (pitanje: string, koristiAlate: boolean) =>
    zahtev<AsistentOdgovorDto>("POST", "/api/asistent", { pitanje, koristiAlate }),
};
