import { useEffect, useRef, useState, type FormEvent, type KeyboardEvent } from "react";
import { ArrowUp, Bot, Columns2, Loader2, Timer, Trash2, Wrench, WrenchIcon } from "lucide-react";
import { api, type AsistentOdgovorDto, type PozivAlataDto } from "../api";
import { useAuth } from "../auth";
import { Markdown } from "../components/Markdown";
import { Naslov, Oznaka, porukaGreske } from "../components/ui";

type Rezim = "sa" | "bez" | "uporedi";
type Odgovor = { saAlatima: boolean; podaci?: AsistentOdgovorDto; greska?: string };
type Razmena = { id: number; pitanje: string; odgovori: Odgovor[]; ceka: boolean };

const MAKS_DUZINA = 500;

const primeri = [
  { oznaka: "P1", tekst: "Koji treninzi posle 18h imaju slobodnih mesta?" },
  { oznaka: "P2", tekst: "Koje treninge vodi trener Dušan Nikolić?" },
  { oznaka: "P3", tekst: "Na koje treninge je prijavljen član sa id 4?" },
  { oznaka: "P4", tekst: "Koji trener ima najviše treninga ove nedelje?" },
  { oznaka: "P5", tekst: "Koliko članova ima Premium članarinu?" },
];

export default function Asistent() {
  const { clan } = useAuth();
  const [rezim, setRezim] = useState<Rezim>("sa");
  const [pitanje, setPitanje] = useState("");
  const [razmene, setRazmene] = useState<Razmena[]>([]);
  const dno = useRef<HTMLDivElement>(null);
  const ceka = razmene.some((r) => r.ceka);

  useEffect(() => {
    dno.current?.scrollIntoView({ behavior: "smooth", block: "end" });
  }, [razmene]);

  async function posalji(tekst: string) {
    const p = tekst.trim();
    if (!p || ceka) return;
    setPitanje("");

    const id = Date.now();
    const modovi = rezim === "uporedi" ? [true, false] : [rezim === "sa"];
    setRazmene((r) => [...r, { id, pitanje: p, odgovori: modovi.map((saAlatima) => ({ saAlatima })), ceka: true }]);

    const odgovori = await Promise.all(
      modovi.map(async (saAlatima): Promise<Odgovor> => {
        try {
          return { saAlatima, podaci: await api.pitaj(p, saAlatima) };
        } catch (g) {
          return { saAlatima, greska: porukaGreske(g) };
        }
      }),
    );
    setRazmene((r) => r.map((x) => (x.id === id ? { ...x, odgovori, ceka: false } : x)));
  }

  function naSlanje(e: FormEvent) {
    e.preventDefault();
    posalji(pitanje);
  }

  function naTaster(e: KeyboardEvent<HTMLTextAreaElement>) {
    if (e.key === "Enter" && !e.shiftKey) {
      e.preventDefault();
      posalji(pitanje);
    }
  }

  const sviPrimeri = clan
    ? [...primeri, { oznaka: "Ja", tekst: `Na koje treninge je prijavljen član sa id ${clan.id}?` }]
    : primeri;

  return (
    <div className="flex min-h-[calc(100vh-9rem)] flex-col">
      <Naslov
        nadnaslov="Function calling"
        naslov="AI asistent"
        opis="Sa alatima model sam bira i poziva upite nad bazom (pretraga treninga, rezervacije člana) i odgovara na osnovu stvarnih podataka. Bez alata odgovara samo iz opšteg znanja."
        akcija={
          razmene.length > 0 && (
            <button
              onClick={() => setRazmene([])}
              disabled={ceka}
              className="inline-flex items-center gap-2 text-sm text-muted hover:text-ink disabled:opacity-40"
            >
              <Trash2 className="size-4" /> Očisti razgovor
            </button>
          )
        }
      />

      {/* Razgovor */}
      <div className="flex-1 space-y-8 pb-6">
        {razmene.length === 0 && (
          <div className="rounded-2xl border border-dashed border-line p-6 sm:p-8">
            <div className="mb-5 flex items-center gap-3">
              <span className="grid size-10 place-items-center rounded-xl bg-lime/12 text-lime">
                <Bot className="size-5" />
              </span>
              <div>
                <p className="font-display text-2xl font-bold uppercase">Probajte pitanja iz merenja</p>
                <p className="text-sm text-muted">Isti skup pitanja (P1–P5) korišćen je za poređenje sa i bez alata.</p>
              </div>
            </div>
            <div className="grid gap-2 sm:grid-cols-2">
              {sviPrimeri.map((p) => (
                <button
                  key={p.oznaka}
                  onClick={() => posalji(p.tekst)}
                  className="flex items-start gap-3 rounded-xl border border-line bg-surface p-3 text-left text-sm transition-colors hover:border-lime/50"
                >
                  <span className="font-display text-lg font-extrabold leading-none text-lime">{p.oznaka}</span>
                  <span>{p.tekst}</span>
                </button>
              ))}
            </div>
          </div>
        )}

        {razmene.map((r) => (
          <div key={r.id} className="space-y-4">
            <div className="flex justify-end">
              <p className="max-w-[85%] rounded-2xl rounded-br-md bg-lime px-4 py-2.5 text-sm font-medium text-bg">
                {r.pitanje}
              </p>
            </div>
            <div className={`grid gap-4 ${r.odgovori.length > 1 ? "lg:grid-cols-2" : ""}`}>
              {r.odgovori.map((o) => (
                <KarticaOdgovora key={String(o.saAlatima)} o={o} ceka={r.ceka} uporedo={r.odgovori.length > 1} />
              ))}
            </div>
          </div>
        ))}
        <div ref={dno} />
      </div>

      {/* Unos */}
      <div className="sticky bottom-0 -mx-4 border-t border-line bg-bg/90 px-4 pb-4 pt-3 backdrop-blur-md sm:mx-0 sm:rounded-t-2xl sm:border-x sm:px-4">
        <div className="mb-3 flex flex-wrap items-center gap-2">
          <div className="inline-flex rounded-lg border border-line bg-surface p-0.5 text-xs">
            {(
              [
                { r: "sa", tekst: "Sa alatima", ikonica: Wrench },
                { r: "bez", tekst: "Bez alata", ikonica: Bot },
                { r: "uporedi", tekst: "Uporedi", ikonica: Columns2 },
              ] as const
            ).map(({ r, tekst, ikonica: Ikonica }) => (
              <button
                key={r}
                type="button"
                onClick={() => setRezim(r)}
                className={`inline-flex h-7 items-center gap-1.5 rounded-md px-2.5 font-medium transition-colors ${
                  rezim === r ? "bg-lime text-bg" : "text-muted hover:text-ink"
                }`}
              >
                <Ikonica className="size-3.5" />
                {tekst}
              </button>
            ))}
          </div>
          <span className="text-xs text-muted">
            {rezim === "uporedi" ? "Isto pitanje šalje se u oba režima istovremeno." : "Enter šalje, Shift+Enter novi red."}
          </span>
        </div>
        <form onSubmit={naSlanje} className="flex items-end gap-2">
          <textarea
            value={pitanje}
            onChange={(e) => setPitanje(e.target.value.slice(0, MAKS_DUZINA))}
            onKeyDown={naTaster}
            rows={1}
            placeholder="Pitajte nešto o treninzima, trenerima ili rezervacijama…"
            className="max-h-40 min-h-11 flex-1 resize-y rounded-xl border border-line bg-surface px-4 py-2.5 text-sm placeholder:text-muted/60 focus:border-lime focus:outline-none focus:ring-1 focus:ring-lime"
          />
          <button
            type="submit"
            disabled={!pitanje.trim() || ceka}
            className="grid size-11 shrink-0 place-items-center rounded-xl bg-lime text-bg transition-colors hover:bg-lime-dim disabled:opacity-30"
            aria-label="Pošalji"
          >
            {ceka ? <Loader2 className="size-5 animate-spin" /> : <ArrowUp className="size-5" strokeWidth={2.5} />}
          </button>
        </form>
        <p className="mt-1 text-right text-[11px] text-muted">
          {pitanje.length}/{MAKS_DUZINA}
        </p>
      </div>
    </div>
  );
}

function KarticaOdgovora({ o, ceka, uporedo }: { o: Odgovor; ceka: boolean; uporedo: boolean }) {
  return (
    <div
      className={`rounded-2xl border bg-surface p-5 ${
        o.greska ? "border-danger/40" : o.saAlatima ? "border-lime/30" : "border-line"
      }`}
    >
      <div className="mb-3 flex flex-wrap items-center gap-2">
        <span className="grid size-7 place-items-center rounded-lg bg-surface-2 text-lime">
          <Bot className="size-4" />
        </span>
        {(uporedo || !ceka) && (
          <Oznaka ton={o.saAlatima ? "lime" : "siva"}>{o.saAlatima ? "Sa alatima" : "Bez alata"}</Oznaka>
        )}
        {o.podaci && (
          <span className="ml-auto inline-flex items-center gap-1 text-xs text-muted">
            <Timer className="size-3.5" />
            {(o.podaci.trajanjeMs / 1000).toFixed(1)} s
          </span>
        )}
      </div>

      {ceka && !o.podaci && !o.greska ? (
        <div className="flex items-center gap-2 py-2 text-sm text-muted">
          <Loader2 className="size-4 animate-spin text-lime" />
          {o.saAlatima ? "Model bira alate i čita podatke…" : "Model razmišlja…"}
        </div>
      ) : o.greska ? (
        <p className="text-sm text-danger">{o.greska}</p>
      ) : o.podaci ? (
        <>
          <div className="text-sm text-ink/90">
            <Markdown tekst={o.podaci.odgovor || "(prazan odgovor)"} />
          </div>
          {o.saAlatima && <PoziviAlata pozivi={o.podaci.pozvaniAlati} />}
        </>
      ) : null}
    </div>
  );
}

function PoziviAlata({ pozivi }: { pozivi: PozivAlataDto[] }) {
  return (
    <div className="mt-4 border-t border-line pt-3">
      <p className="mb-2 flex items-center gap-1.5 text-xs font-medium uppercase tracking-wider text-muted">
        <WrenchIcon className="size-3.5" />
        Pozvani alati ({pozivi.length})
      </p>
      {pozivi.length === 0 ? (
        <p className="text-xs text-muted">Model nije pozvao nijedan alat.</p>
      ) : (
        <div className="space-y-2">
          {pozivi.map((p, i) => (
            <div key={i} className="rounded-lg bg-bg px-3 py-2 font-mono text-xs">
              <span className="text-lime">{p.alat}</span>
              <span className="text-muted">(</span>
              {parametri(p.parametri).map(([k, v], j, niz) => (
                <span key={k}>
                  <span className="text-info">{k}</span>
                  <span className="text-muted">: </span>
                  <span className="text-warn">{v}</span>
                  {j < niz.length - 1 && <span className="text-muted">, </span>}
                </span>
              ))}
              <span className="text-muted">)</span>
            </div>
          ))}
        </div>
      )}
    </div>
  );
}

// Parametri stizu kao JSON tekst; prikazujemo samo one koje je model zaista postavio
function parametri(sirovo: string): [string, string][] {
  try {
    const objekat = JSON.parse(sirovo) as Record<string, unknown>;
    return Object.entries(objekat)
      .filter(([, v]) => v !== null && v !== undefined)
      .map(([k, v]) => [k, typeof v === "string" ? `"${v}"` : String(v)]);
  } catch {
    return sirovo ? [["args", sirovo]] : [];
  }
}
