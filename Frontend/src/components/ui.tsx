import {
  createContext,
  useCallback,
  useContext,
  useEffect,
  useState,
  type ButtonHTMLAttributes,
  type InputHTMLAttributes,
  type ReactNode,
  type SelectHTMLAttributes,
} from "react";
import { AlertTriangle, CheckCircle2, Loader2, X } from "lucide-react";
import { ApiGreska } from "../api";

const spoji = (...k: (string | false | undefined | null)[]) => k.filter(Boolean).join(" ");

// ---------- Dugme ----------
type Varijanta = "primarno" | "obicno" | "opasno" | "tiho";

export function Dugme({
  varijanta = "obicno",
  ucitava,
  className,
  children,
  ...ostalo
}: ButtonHTMLAttributes<HTMLButtonElement> & { varijanta?: Varijanta; ucitava?: boolean }) {
  const stil: Record<Varijanta, string> = {
    primarno: "bg-lime text-bg hover:bg-lime-dim font-semibold",
    obicno: "bg-surface-2 text-ink border border-line hover:border-line-strong",
    opasno: "bg-danger/10 text-danger border border-danger/30 hover:bg-danger/20",
    tiho: "text-muted hover:text-ink hover:bg-surface-2",
  };
  return (
    <button
      {...ostalo}
      disabled={ostalo.disabled || ucitava}
      className={spoji(
        "inline-flex items-center justify-center gap-2 rounded-lg px-4 h-10 text-sm transition-colors",
        "disabled:opacity-40 disabled:cursor-not-allowed focus-visible:outline-2 focus-visible:outline-lime focus-visible:outline-offset-2",
        stil[varijanta],
        className,
      )}
    >
      {ucitava && <Loader2 className="size-4 animate-spin" />}
      {children}
    </button>
  );
}

// ---------- Polja forme ----------
export function Polje({ oznaka, greska, children }: { oznaka: string; greska?: string; children: ReactNode }) {
  return (
    <label className="block">
      <span className="mb-1.5 block text-xs font-medium uppercase tracking-wider text-muted">{oznaka}</span>
      {children}
      {greska && <span className="mt-1 block text-xs text-danger">{greska}</span>}
    </label>
  );
}

const stilUnosa =
  "w-full h-10 rounded-lg bg-bg border border-line px-3 text-sm text-ink placeholder:text-muted/60 " +
  "focus:outline-none focus:border-lime focus:ring-1 focus:ring-lime transition-colors";

export function Unos(props: InputHTMLAttributes<HTMLInputElement>) {
  return <input {...props} className={spoji(stilUnosa, props.className)} />;
}

export function Izbor(props: SelectHTMLAttributes<HTMLSelectElement>) {
  return <select {...props} className={spoji(stilUnosa, "pr-8", props.className)} />;
}

// ---------- Oznaka (badge) ----------
type Ton = "lime" | "siva" | "upozorenje" | "opasno" | "info";
export function Oznaka({ ton = "siva", children }: { ton?: Ton; children: ReactNode }) {
  const stil: Record<Ton, string> = {
    lime: "bg-lime/12 text-lime border-lime/25",
    siva: "bg-surface-2 text-muted border-line",
    upozorenje: "bg-warn/10 text-warn border-warn/25",
    opasno: "bg-danger/10 text-danger border-danger/25",
    info: "bg-info/10 text-info border-info/25",
  };
  return (
    <span
      className={spoji(
        "inline-flex items-center gap-1 rounded-md border px-2 py-0.5 text-xs font-medium whitespace-nowrap",
        stil[ton],
      )}
    >
      {children}
    </span>
  );
}

// ---------- Zaglavlje stranice ----------
export function Naslov({
  nadnaslov,
  naslov,
  opis,
  akcija,
}: {
  nadnaslov?: string;
  naslov: string;
  opis?: string;
  akcija?: ReactNode;
}) {
  return (
    <div className="mb-8 flex flex-col gap-4 sm:flex-row sm:items-end sm:justify-between">
      <div>
        {nadnaslov && <p className="mb-1 text-xs font-semibold uppercase tracking-[0.2em] text-lime">{nadnaslov}</p>}
        <h1 className="font-display text-5xl font-extrabold uppercase leading-none tracking-tight sm:text-6xl">
          {naslov}
        </h1>
        {opis && <p className="mt-3 max-w-2xl text-sm text-muted">{opis}</p>}
      </div>
      {akcija}
    </div>
  );
}

// ---------- Stanja: ucitavanje, prazno, greska ----------
export function Ucitavanje({ tekst = "Učitavanje…" }: { tekst?: string }) {
  return (
    <div className="flex items-center justify-center gap-3 py-20 text-muted">
      <Loader2 className="size-5 animate-spin text-lime" />
      {tekst}
    </div>
  );
}

export function Prazno({ ikonica, naslov, opis }: { ikonica: ReactNode; naslov: string; opis?: string }) {
  return (
    <div className="flex flex-col items-center justify-center rounded-2xl border border-dashed border-line py-16 text-center">
      <div className="mb-3 text-muted">{ikonica}</div>
      <p className="font-display text-2xl font-bold uppercase">{naslov}</p>
      {opis && <p className="mt-1 max-w-sm text-sm text-muted">{opis}</p>}
    </div>
  );
}

export function GreskaPanel({ greska }: { greska: unknown }) {
  const poruke = greska instanceof ApiGreska ? greska.svePoruke : [String((greska as Error)?.message ?? greska)];
  return (
    <div className="flex gap-3 rounded-xl border border-danger/30 bg-danger/10 p-4 text-sm text-danger">
      <AlertTriangle className="mt-0.5 size-4 shrink-0" />
      <ul className="space-y-1">
        {poruke.map((p, i) => (
          <li key={i}>{p}</li>
        ))}
      </ul>
    </div>
  );
}

// ---------- Modalni prozor ----------
export function Modal({
  otvoren,
  naslov,
  zatvori,
  children,
  sirina = "max-w-lg",
}: {
  otvoren: boolean;
  naslov: string;
  zatvori: () => void;
  children: ReactNode;
  sirina?: string;
}) {
  useEffect(() => {
    if (!otvoren) return;
    const naEsc = (e: KeyboardEvent) => e.key === "Escape" && zatvori();
    window.addEventListener("keydown", naEsc);
    return () => window.removeEventListener("keydown", naEsc);
  }, [otvoren, zatvori]);

  if (!otvoren) return null;
  return (
    <div className="fixed inset-0 z-50 flex items-end justify-center bg-black/70 p-0 backdrop-blur-sm sm:items-center sm:p-4">
      <div className="absolute inset-0" onClick={zatvori} />
      <div
        role="dialog"
        aria-modal="true"
        className={spoji(
          "relative w-full rounded-t-2xl border border-line bg-surface shadow-2xl sm:rounded-2xl",
          "max-h-[92vh] overflow-y-auto",
          sirina,
        )}
      >
        <div className="sticky top-0 flex items-center justify-between border-b border-line bg-surface px-6 py-4">
          <h2 className="font-display text-2xl font-bold uppercase tracking-tight">{naslov}</h2>
          <button onClick={zatvori} className="rounded-lg p-1.5 text-muted hover:bg-surface-2 hover:text-ink" aria-label="Zatvori">
            <X className="size-5" />
          </button>
        </div>
        <div className="p-6">{children}</div>
      </div>
    </div>
  );
}

export function Potvrda({
  otvoren,
  naslov,
  poruka,
  potvrdi,
  zatvori,
  tekstPotvrde = "Obriši",
  varijantaPotvrde = "opasno",
}: {
  otvoren: boolean;
  naslov: string;
  poruka: ReactNode;
  potvrdi: () => Promise<void>;
  zatvori: () => void;
  tekstPotvrde?: string;
  varijantaPotvrde?: Varijanta;
}) {
  const [radi, setRadi] = useState(false);
  const [greska, setGreska] = useState<unknown>(null);

  useEffect(() => {
    if (otvoren) setGreska(null);
  }, [otvoren]);

  return (
    <Modal otvoren={otvoren} naslov={naslov} zatvori={zatvori} sirina="max-w-md">
      <div className="space-y-5">
        <p className="text-sm text-muted">{poruka}</p>
        {greska != null && <GreskaPanel greska={greska} />}
        <div className="flex justify-end gap-2">
          <Dugme varijanta="tiho" onClick={zatvori}>
            Odustani
          </Dugme>
          <Dugme
            varijanta={varijantaPotvrde}
            ucitava={radi}
            onClick={async () => {
              setRadi(true);
              setGreska(null);
              try {
                await potvrdi();
                zatvori();
              } catch (g) {
                setGreska(g);
              } finally {
                setRadi(false);
              }
            }}
          >
            {tekstPotvrde}
          </Dugme>
        </div>
      </div>
    </Modal>
  );
}

// ---------- Obavestenja (toast) ----------
type Obavestenje = { id: number; tekst: string; vrsta: "uspeh" | "greska" };
const ObavestenjaKontekst = createContext<(tekst: string, vrsta?: Obavestenje["vrsta"]) => void>(() => {});

export function ObavestenjaProvider({ children }: { children: ReactNode }) {
  const [lista, setLista] = useState<Obavestenje[]>([]);

  const javi = useCallback((tekst: string, vrsta: Obavestenje["vrsta"] = "uspeh") => {
    const id = Date.now() + Math.random();
    setLista((l) => [...l, { id, tekst, vrsta }]);
    setTimeout(() => setLista((l) => l.filter((o) => o.id !== id)), 4000);
  }, []);

  return (
    <ObavestenjaKontekst.Provider value={javi}>
      {children}
      <div className="pointer-events-none fixed bottom-4 left-1/2 z-[60] flex w-[calc(100%-2rem)] max-w-sm -translate-x-1/2 flex-col gap-2 sm:left-auto sm:right-4 sm:translate-x-0">
        {lista.map((o) => (
          <div
            key={o.id}
            className={spoji(
              "pointer-events-auto flex items-start gap-3 rounded-xl border bg-surface px-4 py-3 text-sm shadow-2xl",
              o.vrsta === "uspeh" ? "border-lime/40" : "border-danger/40",
            )}
          >
            {o.vrsta === "uspeh" ? (
              <CheckCircle2 className="mt-0.5 size-4 shrink-0 text-lime" />
            ) : (
              <AlertTriangle className="mt-0.5 size-4 shrink-0 text-danger" />
            )}
            <span>{o.tekst}</span>
          </div>
        ))}
      </div>
    </ObavestenjaKontekst.Provider>
  );
}

export const useObavestenja = () => useContext(ObavestenjaKontekst);

export const porukaGreske = (g: unknown) =>
  g instanceof ApiGreska ? g.svePoruke.join(" ") : "Došlo je do neočekivane greške.";
