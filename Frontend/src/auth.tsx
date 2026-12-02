import { createContext, useCallback, useContext, useEffect, useState, type ReactNode } from "react";
import { api, ApiGreska, DOGADJAJ_ODJAVE, KLJUC_SESIJE, type ClanDto, type TokenDto, type TrenerDto } from "./api";

type AuthStanje = {
  sesija: TokenDto | null;
  // undefined = jos se ucitava, null = nalog nije povezan sa clanom
  clan: ClanDto | null | undefined;
  // trener ciji email odgovara nalogu (samo za ulogu Trener)
  trener: TrenerDto | null;
  prijavi: (t: TokenDto) => void;
  odjavi: () => void;
  ima: (...uloge: string[]) => boolean;
};

const AuthKontekst = createContext<AuthStanje | null>(null);

function ucitajSesiju(): TokenDto | null {
  try {
    const sirovo = localStorage.getItem(KLJUC_SESIJE);
    if (!sirovo) return null;
    const t = JSON.parse(sirovo) as TokenDto;
    // Token koji je istekao odmah odbacujemo
    if (new Date(t.istice).getTime() <= Date.now()) {
      localStorage.removeItem(KLJUC_SESIJE);
      return null;
    }
    return t;
  } catch {
    return null;
  }
}

export function AuthProvider({ children }: { children: ReactNode }) {
  const [sesija, setSesija] = useState<TokenDto | null>(ucitajSesiju);
  const [clan, setClan] = useState<ClanDto | null | undefined>(undefined);

  const prijavi = useCallback((t: TokenDto) => {
    try {
      localStorage.setItem(KLJUC_SESIJE, JSON.stringify(t));
    } catch {
      /* privatni rezim: sesija traje dok je stranica otvorena */
    }
    setClan(undefined);
    setSesija(t);
  }, []);

  const odjavi = useCallback(() => {
    try {
      localStorage.removeItem(KLJUC_SESIJE);
    } catch {
      /* nista */
    }
    setSesija(null);
    setClan(undefined);
  }, []);

  // API javlja 401 (istekao token) -> odjava
  useEffect(() => {
    window.addEventListener(DOGADJAJ_ODJAVE, odjavi);
    return () => window.removeEventListener(DOGADJAJ_ODJAVE, odjavi);
  }, [odjavi]);

  // Clan iz tokena: po emailu trazimo njegov zapis clana (ruta ja/clan)
  useEffect(() => {
    if (!sesija || !sesija.uloge.includes("Clan")) {
      setClan(null);
      return;
    }
    let aktivan = true;
    api
      .mojClan()
      .then((c) => aktivan && setClan(c))
      .catch((g) => aktivan && setClan(g instanceof ApiGreska && g.status === 404 ? null : null));
    return () => {
      aktivan = false;
    };
  }, [sesija]);

  // Trener iz tokena: nalog i zapis trenera povezani su emailom
  const [trener, setTrener] = useState<TrenerDto | null>(null);
  useEffect(() => {
    if (!sesija || !sesija.uloge.includes("Trener")) {
      setTrener(null);
      return;
    }
    let aktivan = true;
    const email = sesija.email.toLowerCase();
    api
      .treneri()
      .then((lista) => aktivan && setTrener(lista.find((t) => t.email.toLowerCase() === email) ?? null))
      .catch(() => aktivan && setTrener(null));
    return () => {
      aktivan = false;
    };
  }, [sesija]);

  const ima = useCallback((...uloge: string[]) => !!sesija && uloge.some((u) => sesija.uloge.includes(u)), [sesija]);

  return <AuthKontekst.Provider value={{ sesija, clan, trener, prijavi, odjavi, ima }}>{children}</AuthKontekst.Provider>;
}

export function useAuth() {
  const k = useContext(AuthKontekst);
  if (!k) throw new Error("useAuth mora biti unutar AuthProvider");
  return k;
}
