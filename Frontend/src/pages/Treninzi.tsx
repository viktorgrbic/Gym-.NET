import { useCallback, useEffect, useMemo, useState, type FormEvent } from "react";
import { Link } from "react-router-dom";
import { CalendarX, Check, Clock, Pencil, Plus, RotateCcw, Search, Trash2, UserRound, Info } from "lucide-react";
import { api, type FilterPretrage, type RezervacijaDto, type TrenerDto, type TreningPretragaDto, type TreningUlaz } from "../api";
import { useAuth } from "../auth";
import { danas, danUNedelji, dan, kraj, mesec, uProslosti, vreme, zaDatumVremeUnos, datum } from "../format";
import {
  Dugme,
  GreskaPanel,
  Izbor,
  Modal,
  Naslov,
  Oznaka,
  Polje,
  Potvrda,
  Prazno,
  Ucitavanje,
  Unos,
  porukaGreske,
  useObavestenja,
} from "../components/ui";

const pocetniFilter: FilterPretrage = { datumOd: danas() };

export default function Treninzi() {
  const { ima, clan, trener } = useAuth();
  const javi = useObavestenja();
  const mozeUredjivati = ima("Admin", "Trener");
  const jeClan = ima("Clan");

  const [filter, setFilter] = useState<FilterPretrage>(pocetniFilter);
  const [treninzi, setTreninzi] = useState<TreningPretragaDto[] | null>(null);
  const [treneri, setTreneri] = useState<TrenerDto[]>([]);
  const [mojeRez, setMojeRez] = useState<RezervacijaDto[]>([]);
  const [greska, setGreska] = useState<unknown>(null);
  const [radiNa, setRadiNa] = useState<number | null>(null);

  const [forma, setForma] = useState<{ otvorena: boolean; trening?: TreningPretragaDto }>({ otvorena: false });
  const [zaBrisanje, setZaBrisanje] = useState<TreningPretragaDto | null>(null);
  // Clan potvrdjuje rezervaciju ili otkazivanje pre slanja zahteva
  const [zaPotvrdu, setZaPotvrdu] = useState<{ t: TreningPretragaDto; akcija: "rezervisi" | "otkazi" } | null>(null);

  const ucitaj = useCallback(async (f: FilterPretrage) => {
    setGreska(null);
    try {
      setTreninzi(await api.pretraziTreninge(f));
    } catch (g) {
      setGreska(g);
      setTreninzi([]);
    }
  }, []);

  const ucitajMojeRezervacije = useCallback(async () => {
    if (!clan) return;
    try {
      setMojeRez(await api.rezervacijeClana(clan.id));
    } catch {
      /* lista treninga radi i bez ovoga */
    }
  }, [clan]);

  useEffect(() => {
    ucitaj(pocetniFilter);
    api.treneri().then(setTreneri).catch(() => {});
  }, [ucitaj]);

  useEffect(() => {
    ucitajMojeRezervacije();
  }, [ucitajMojeRezervacije]);

  const rezervisani = useMemo(
    () => new Set(mojeRez.filter((r) => r.status === "Aktivna").map((r) => r.treningId)),
    [mojeRez],
  );

  // Treninzi grupisani po danu
  const poDanima = useMemo(() => {
    const grupe = new Map<string, TreningPretragaDto[]>();
    for (const t of [...(treninzi ?? [])].sort((a, b) => a.datumIVreme.localeCompare(b.datumIVreme))) {
      const kljuc = t.datumIVreme.slice(0, 10);
      grupe.set(kljuc, [...(grupe.get(kljuc) ?? []), t]);
    }
    return [...grupe.entries()];
  }, [treninzi]);

  function pretrazi(e: FormEvent) {
    e.preventDefault();
    ucitaj(filter);
  }

  function resetuj() {
    setFilter({});
    ucitaj({});
  }

  async function rezervisi(t: TreningPretragaDto) {
    if (!clan) return;
    setRadiNa(t.id);
    try {
      await api.rezervisi(clan.id, t.id);
      javi(`Rezervisano: ${t.naziv}, ${datum(t.datumIVreme)} u ${vreme(t.datumIVreme)}.`);
      await Promise.all([ucitaj(filter), ucitajMojeRezervacije()]);
    } catch (g) {
      javi(porukaGreske(g), "greska");
    } finally {
      setRadiNa(null);
    }
  }

  async function otkazi(t: TreningPretragaDto) {
    if (!clan) return;
    setRadiNa(t.id);
    try {
      await api.otkazi(clan.id, t.id);
      javi(`Rezervacija za „${t.naziv}” je otkazana.`);
      await Promise.all([ucitaj(filter), ucitajMojeRezervacije()]);
    } catch (g) {
      javi(porukaGreske(g), "greska");
    } finally {
      setRadiNa(null);
    }
  }

  return (
    <>
      <Naslov
        nadnaslov="Raspored"
        naslov="Treninzi"
        opis="Pretraga po nazivu, treneru, datumu i satu početka. Popunjenost se računa iz aktivnih rezervacija."
        akcija={
          <div className="flex flex-wrap gap-2">
            {trener && (
              <Dugme
                varijanta={filter.trenerId === trener.id ? "primarno" : "obicno"}
                onClick={() => {
                  const f = { ...filter, trenerId: filter.trenerId === trener.id ? undefined : trener.id };
                  setFilter(f);
                  ucitaj(f);
                }}
              >
                <UserRound className="size-4" /> Moji treninzi
              </Dugme>
            )}
            {mozeUredjivati && (
              <Dugme varijanta="primarno" onClick={() => setForma({ otvorena: true })}>
                <Plus className="size-4" /> Novi trening
              </Dugme>
            )}
          </div>
        }
      />

      {jeClan && clan === null && (
        <div className="mb-6 flex gap-3 rounded-xl border border-info/30 bg-info/10 p-4 text-sm text-info">
          <Info className="mt-0.5 size-4 shrink-0" />
          <p>
            Vaš nalog nije povezan ni sa jednim članom teretane (povezivanje ide preko iste email adrese). Možete da
            pregledate treninge, ali rezervacije nisu dostupne.
          </p>
        </div>
      )}

      {/* Filteri */}
      <form
        onSubmit={pretrazi}
        className="mb-8 grid gap-3 rounded-2xl border border-line bg-surface p-4 sm:grid-cols-2 lg:grid-cols-[2fr_1.4fr_1fr_1fr_0.8fr_auto]"
      >
        <Polje oznaka="Naziv">
          <Unos
            placeholder="npr. joga"
            value={filter.naziv ?? ""}
            onChange={(e) => setFilter({ ...filter, naziv: e.target.value || undefined })}
          />
        </Polje>
        <Polje oznaka="Trener">
          <Izbor
            value={filter.trenerId ?? ""}
            onChange={(e) => setFilter({ ...filter, trenerId: e.target.value ? Number(e.target.value) : undefined })}
          >
            <option value="">Svi treneri</option>
            {treneri.map((t) => (
              <option key={t.id} value={t.id}>
                {t.ime} {t.prezime}
              </option>
            ))}
          </Izbor>
        </Polje>
        <Polje oznaka="Od datuma">
          <Unos
            type="date"
            value={filter.datumOd ?? ""}
            onChange={(e) => setFilter({ ...filter, datumOd: e.target.value || undefined })}
          />
        </Polje>
        <Polje oznaka="Do datuma">
          <Unos
            type="date"
            value={filter.datumDo ?? ""}
            onChange={(e) => setFilter({ ...filter, datumDo: e.target.value || undefined })}
          />
        </Polje>
        <Polje oznaka="Posle sata">
          <Unos
            type="number"
            min={0}
            max={23}
            placeholder="0–23"
            value={filter.posleSata ?? ""}
            onChange={(e) => setFilter({ ...filter, posleSata: e.target.value === "" ? undefined : Number(e.target.value) })}
          />
        </Polje>
        <div className="flex items-end gap-2 sm:col-span-2 lg:col-span-1">
          <Dugme type="submit" varijanta="primarno" className="flex-1 lg:flex-none">
            <Search className="size-4" /> Traži
          </Dugme>
          <Dugme type="button" varijanta="tiho" onClick={resetuj} title="Prikaži sve treninge">
            <RotateCcw className="size-4" />
          </Dugme>
        </div>
        <label className="flex cursor-pointer items-center gap-2 text-sm text-muted sm:col-span-2 lg:col-span-6">
          <input
            type="checkbox"
            className="size-4 accent-[var(--color-lime)]"
            checked={!!filter.samoSlobodni}
            onChange={(e) => setFilter({ ...filter, samoSlobodni: e.target.checked || undefined })}
          />
          Samo treninzi sa slobodnim mestima
        </label>
      </form>

      {greska != null && (
        <div className="mb-6">
          <GreskaPanel greska={greska} />
        </div>
      )}

      {treninzi === null ? (
        <Ucitavanje />
      ) : treninzi.length === 0 ? (
        <Prazno
          ikonica={<CalendarX className="size-8" />}
          naslov="Nema treninga"
          opis="Nijedan trening ne odgovara filterima. Probajte širi opseg datuma ili dugme za prikaz svih."
        />
      ) : (
        <div className="space-y-10">
          {poDanima.map(([kljuc, lista]) => (
            <section key={kljuc}>
              <h2 className="mb-4 flex items-baseline gap-3 border-b border-line pb-2">
                <span className="font-display text-3xl font-extrabold uppercase">{danUNedelji(lista[0].datumIVreme)}</span>
                <span className="text-sm text-muted">{datum(lista[0].datumIVreme)}</span>
              </h2>
              <div className="grid gap-4 md:grid-cols-2 xl:grid-cols-3">
                {lista.map((t) => (
                  <KarticaTreninga
                    key={t.id}
                    t={t}
                    rezervisan={rezervisani.has(t.id)}
                    moj={!!trener && t.trenerId === trener.id}
                    mozeRezervisati={jeClan && !!clan}
                    mozeUredjivati={mozeUredjivati}
                    radi={radiNa === t.id}
                    rezervisi={() => setZaPotvrdu({ t, akcija: "rezervisi" })}
                    otkazi={() => setZaPotvrdu({ t, akcija: "otkazi" })}
                    izmeni={() => setForma({ otvorena: true, trening: t })}
                    obrisi={() => setZaBrisanje(t)}
                  />
                ))}
              </div>
            </section>
          ))}
        </div>
      )}

      <FormaTreninga
        otvorena={forma.otvorena}
        trening={forma.trening}
        treneri={treneri}
        zatvori={() => setForma({ otvorena: false })}
        sacuvano={(poruka) => {
          javi(poruka);
          setForma({ otvorena: false });
          ucitaj(filter);
        }}
      />

      <Potvrda
        otvoren={zaPotvrdu !== null}
        naslov={zaPotvrdu?.akcija === "otkazi" ? "Otkazivanje" : "Rezervacija"}
        tekstPotvrde={zaPotvrdu?.akcija === "otkazi" ? "Otkaži rezervaciju" : "Rezerviši"}
        varijantaPotvrde={zaPotvrdu?.akcija === "otkazi" ? "opasno" : "primarno"}
        poruka={
          zaPotvrdu && (
            <>
              Da li sigurno želite da {zaPotvrdu.akcija === "otkazi" ? "otkažete rezervaciju za" : "rezervišete"} trening{" "}
              <b className="text-ink">{zaPotvrdu.t.naziv}</b> ({datum(zaPotvrdu.t.datumIVreme)} u {vreme(zaPotvrdu.t.datumIVreme)})?
            </>
          )
        }
        zatvori={() => setZaPotvrdu(null)}
        potvrdi={async () => {
          if (!zaPotvrdu) return;
          await (zaPotvrdu.akcija === "otkazi" ? otkazi(zaPotvrdu.t) : rezervisi(zaPotvrdu.t));
        }}
      />

      <Potvrda
        otvoren={zaBrisanje !== null}
        naslov="Brisanje treninga"
        poruka={
          <>
            Da li sigurno želite da obrišete trening <b className="text-ink">{zaBrisanje?.naziv}</b>
            {zaBrisanje && ` (${datum(zaBrisanje.datumIVreme)} u ${vreme(zaBrisanje.datumIVreme)})`}?
          </>
        }
        zatvori={() => setZaBrisanje(null)}
        potvrdi={async () => {
          if (!zaBrisanje) return;
          await api.obrisiTrening(zaBrisanje.id);
          javi(`Trening „${zaBrisanje.naziv}” je obrisan.`);
          ucitaj(filter);
        }}
      />
    </>
  );
}

function KarticaTreninga({
  t,
  rezervisan,
  moj,
  mozeRezervisati,
  mozeUredjivati,
  radi,
  rezervisi,
  otkazi,
  izmeni,
  obrisi,
}: {
  t: TreningPretragaDto;
  rezervisan: boolean;
  moj: boolean;
  mozeRezervisati: boolean;
  mozeUredjivati: boolean;
  radi: boolean;
  rezervisi: () => void;
  otkazi: () => void;
  izmeni: () => void;
  obrisi: () => void;
}) {
  const zauzeto = t.kapacitet - t.slobodnaMesta;
  const procenat = t.kapacitet > 0 ? Math.min(100, Math.round((zauzeto / t.kapacitet) * 100)) : 100;
  const pun = t.slobodnaMesta <= 0;
  const prosao = uProslosti(t.datumIVreme);
  const bojaTrake = pun ? "bg-danger" : procenat >= 75 ? "bg-warn" : "bg-lime";

  return (
    <article
      className={`group relative flex flex-col overflow-hidden rounded-2xl border bg-surface transition-colors ${
        rezervisan || moj ? "border-lime/50" : "border-line hover:border-line-strong"
      } ${prosao ? "opacity-60" : ""}`}
    >
      <div className="flex gap-4 p-5">
        <div className="flex w-14 shrink-0 flex-col items-center justify-center rounded-xl bg-surface-2 py-2">
          <span className="font-display text-3xl font-extrabold leading-none">{dan(t.datumIVreme)}</span>
          <span className="text-[11px] font-semibold tracking-wider text-lime">{mesec(t.datumIVreme)}</span>
        </div>
        <div className="min-w-0 flex-1">
          <div className="flex items-start justify-between gap-2">
            <h3 className="font-display text-2xl font-bold uppercase leading-tight tracking-tight">{t.naziv}</h3>
            {mozeUredjivati && (
              <div className="-mr-2 -mt-1 flex shrink-0 opacity-100 transition-opacity md:opacity-0 md:group-hover:opacity-100">
                <button onClick={izmeni} className="rounded-md p-1.5 text-muted hover:bg-surface-2 hover:text-ink" title="Izmeni">
                  <Pencil className="size-4" />
                </button>
                <button onClick={obrisi} className="rounded-md p-1.5 text-muted hover:bg-danger/10 hover:text-danger" title="Obriši">
                  <Trash2 className="size-4" />
                </button>
              </div>
            )}
          </div>
          <p className="mt-1 flex items-center gap-1.5 text-sm text-muted">
            <Clock className="size-3.5" />
            {vreme(t.datumIVreme)}–{kraj(t.datumIVreme, t.trajanjeMin)}
            <span className="text-line-strong">·</span>
            {t.trajanjeMin} min
          </p>
          <p className="mt-0.5 flex items-center gap-1.5 text-sm text-muted">
            <UserRound className="size-3.5" />
            {t.trener}
            {moj && <Oznaka ton="lime">Vaš trening</Oznaka>}
          </p>
        </div>
      </div>

      <div className="mt-auto border-t border-line px-5 py-4">
        <div className="mb-2 flex items-center justify-between text-xs">
          <span className="text-muted">
            Popunjenost{" "}
            <span className="font-semibold text-ink">
              {zauzeto}/{t.kapacitet}
            </span>
          </span>
          {prosao ? (
            <Oznaka>Završen</Oznaka>
          ) : pun ? (
            <Oznaka ton="opasno">Popunjeno</Oznaka>
          ) : (
            <Oznaka ton={t.slobodnaMesta <= 2 ? "upozorenje" : "lime"}>
              {t.slobodnaMesta} {slobodnaMestaTekst(t.slobodnaMesta)}
            </Oznaka>
          )}
        </div>
        <div className="h-1.5 overflow-hidden rounded-full bg-surface-2">
          <div className={`h-full rounded-full ${bojaTrake}`} style={{ width: `${procenat}%` }} />
        </div>

        {mozeRezervisati && !prosao && (
          <div className="mt-4">
            {rezervisan ? (
              <div className="flex items-center gap-2">
                <span className="inline-flex h-10 flex-1 items-center justify-center gap-2 rounded-lg bg-lime/12 text-sm font-semibold text-lime">
                  <Check className="size-4" /> Rezervisano
                </span>
                <Dugme varijanta="tiho" ucitava={radi} onClick={otkazi}>
                  Otkaži
                </Dugme>
              </div>
            ) : (
              <Dugme varijanta="primarno" className="w-full" disabled={pun} ucitava={radi} onClick={rezervisi}>
                {pun ? "Nema mesta" : "Rezerviši"}
              </Dugme>
            )}
          </div>
        )}
      </div>
    </article>
  );
}

// Srpska mnozina: 1 slobodno mesto, 2–4 slobodna mesta, 5+ slobodnih mesta (11–14 uvek "slobodnih")
function slobodnaMestaTekst(n: number) {
  const d = n % 10;
  const s = n % 100;
  if (d === 1 && s !== 11) return "slobodno mesto";
  if (d >= 2 && d <= 4 && (s < 12 || s > 14)) return "slobodna mesta";
  return "slobodnih mesta";
}

const prazanTrening = (): TreningUlaz => ({
  naziv: "",
  datumIVreme: `${danas()}T18:00`,
  trajanjeMin: 60,
  kapacitet: 12,
  trenerId: 0,
});

function FormaTreninga({
  otvorena,
  trening,
  treneri,
  zatvori,
  sacuvano,
}: {
  otvorena: boolean;
  trening?: TreningPretragaDto;
  treneri: TrenerDto[];
  zatvori: () => void;
  sacuvano: (poruka: string) => void;
}) {
  const [podaci, setPodaci] = useState<TreningUlaz>(prazanTrening);
  const [radi, setRadi] = useState(false);
  const [greska, setGreska] = useState<unknown>(null);

  useEffect(() => {
    if (!otvorena) return;
    setGreska(null);
    setPodaci(
      trening
        ? {
            naziv: trening.naziv,
            datumIVreme: zaDatumVremeUnos(trening.datumIVreme),
            trajanjeMin: trening.trajanjeMin,
            kapacitet: trening.kapacitet,
            trenerId: trening.trenerId,
          }
        : { ...prazanTrening(), trenerId: treneri[0]?.id ?? 0 },
    );
  }, [otvorena, trening, treneri]);

  async function posalji(e: FormEvent) {
    e.preventDefault();
    setRadi(true);
    setGreska(null);
    const telo = { ...podaci, datumIVreme: `${podaci.datumIVreme.slice(0, 16)}:00` };
    try {
      if (trening) {
        await api.izmeniTrening(trening.id, telo);
        sacuvano(`Trening „${telo.naziv}” je izmenjen.`);
      } else {
        await api.kreirajTrening(telo);
        sacuvano(`Trening „${telo.naziv}” je dodat.`);
      }
    } catch (g) {
      setGreska(g);
    } finally {
      setRadi(false);
    }
  }

  return (
    <Modal otvoren={otvorena} naslov={trening ? "Izmena treninga" : "Novi trening"} zatvori={zatvori}>
      <form onSubmit={posalji} className="grid gap-4 sm:grid-cols-2">
        <div className="sm:col-span-2">
          <Polje oznaka="Naziv">
            <Unos required value={podaci.naziv} onChange={(e) => setPodaci({ ...podaci, naziv: e.target.value })} />
          </Polje>
        </div>
        <div className="sm:col-span-2">
          <Polje oznaka="Datum i vreme početka">
            <Unos
              type="datetime-local"
              required
              value={podaci.datumIVreme}
              onChange={(e) => setPodaci({ ...podaci, datumIVreme: e.target.value })}
            />
          </Polje>
        </div>
        <Polje oznaka="Trajanje (min)">
          <Unos
            type="number"
            required
            value={podaci.trajanjeMin}
            onChange={(e) => setPodaci({ ...podaci, trajanjeMin: Number(e.target.value) })}
          />
        </Polje>
        <Polje oznaka="Kapacitet">
          <Unos
            type="number"
            required
            value={podaci.kapacitet}
            onChange={(e) => setPodaci({ ...podaci, kapacitet: Number(e.target.value) })}
          />
        </Polje>
        <div className="sm:col-span-2">
          <Polje oznaka="Trener">
            <Izbor
              value={podaci.trenerId}
              onChange={(e) => setPodaci({ ...podaci, trenerId: Number(e.target.value) })}
            >
              {treneri.length === 0 && <option value={0}>Nema trenera</option>}
              {treneri.map((t) => (
                <option key={t.id} value={t.id}>
                  {t.ime} {t.prezime} — {t.specijalnost}
                </option>
              ))}
            </Izbor>
          </Polje>
          {treneri.length === 0 && (
            <p className="mt-1 text-xs text-muted">
              Prvo dodajte trenera na stranici{" "}
              <Link to="/treneri" className="text-lime underline">
                Treneri
              </Link>
              .
            </p>
          )}
        </div>
        {greska != null && (
          <div className="sm:col-span-2">
            <GreskaPanel greska={greska} />
          </div>
        )}
        <div className="flex justify-end gap-2 sm:col-span-2">
          <Dugme type="button" varijanta="tiho" onClick={zatvori}>
            Odustani
          </Dugme>
          <Dugme type="submit" varijanta="primarno" ucitava={radi}>
            Sačuvaj
          </Dugme>
        </div>
      </form>
    </Modal>
  );
}
