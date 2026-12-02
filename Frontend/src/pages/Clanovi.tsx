import { useCallback, useEffect, useMemo, useState, type FormEvent } from "react";
import { CalendarPlus, ChevronRight, Pencil, Plus, Search, Trash2, Users } from "lucide-react";
import { api, type ClanDto, type RezervacijaDto, type TreningPretragaDto } from "../api";
import { useAuth } from "../auth";
import { danas, datum, datumIVreme, inicijali, uProslosti, vreme, zaDatumUnos } from "../format";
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

const TIPOVI = ["Osnovna", "Premium", "Studentska"];
const tonTipa = (tip: string) => (tip === "Premium" ? "lime" : tip === "Studentska" ? "info" : "siva");

export default function Clanovi() {
  const { ima } = useAuth();
  const javi = useObavestenja();
  const jeAdmin = ima("Admin");

  const [lista, setLista] = useState<ClanDto[] | null>(null);
  const [greska, setGreska] = useState<unknown>(null);
  const [trazi, setTrazi] = useState("");
  const [tip, setTip] = useState("");
  const [forma, setForma] = useState<{ otvorena: boolean; clan?: ClanDto }>({ otvorena: false });
  const [zaBrisanje, setZaBrisanje] = useState<ClanDto | null>(null);
  const [izabran, setIzabran] = useState<ClanDto | null>(null);

  const ucitaj = useCallback(async () => {
    setGreska(null);
    try {
      setLista(await api.clanovi());
    } catch (g) {
      setGreska(g);
      setLista([]);
    }
  }, []);

  useEffect(() => {
    ucitaj();
  }, [ucitaj]);

  const prikazani = useMemo(() => {
    const t = trazi.trim().toLowerCase();
    return (lista ?? []).filter(
      (c) =>
        (!tip || c.tipClanarine === tip) &&
        (!t || `${c.ime} ${c.prezime} ${c.email}`.toLowerCase().includes(t)),
    );
  }, [lista, trazi, tip]);

  const brojPoTipu = useMemo(() => {
    const m: Record<string, number> = {};
    for (const c of lista ?? []) m[c.tipClanarine] = (m[c.tipClanarine] ?? 0) + 1;
    return m;
  }, [lista]);

  return (
    <>
      <Naslov
        nadnaslov="Evidencija"
        naslov="Članovi"
        opis="Klik na člana otvara njegove rezervacije. Administrator može da dodaje, menja i briše članove i da rezerviše u njihovo ime."
        akcija={
          jeAdmin && (
            <Dugme varijanta="primarno" onClick={() => setForma({ otvorena: true })}>
              <Plus className="size-4" /> Novi član
            </Dugme>
          )
        }
      />

      {/* Brojke */}
      {lista && lista.length > 0 && (
        <div className="mb-6 grid grid-cols-2 gap-3 sm:grid-cols-4">
          <Statistika oznaka="Ukupno" vrednost={lista.length} istaknuto />
          {TIPOVI.map((t) => (
            <Statistika key={t} oznaka={t} vrednost={brojPoTipu[t] ?? 0} />
          ))}
        </div>
      )}

      <div className="mb-4 flex flex-col gap-3 sm:flex-row">
        <div className="relative flex-1">
          <Search className="pointer-events-none absolute left-3 top-1/2 size-4 -translate-y-1/2 text-muted" />
          <Unos className="pl-9" placeholder="Pretraga po imenu, prezimenu ili emailu" value={trazi} onChange={(e) => setTrazi(e.target.value)} />
        </div>
        <Izbor className="sm:w-48" value={tip} onChange={(e) => setTip(e.target.value)}>
          <option value="">Sve članarine</option>
          {TIPOVI.map((t) => (
            <option key={t}>{t}</option>
          ))}
        </Izbor>
      </div>

      {greska != null && (
        <div className="mb-6">
          <GreskaPanel greska={greska} />
        </div>
      )}

      {lista === null ? (
        <Ucitavanje />
      ) : prikazani.length === 0 ? (
        <Prazno ikonica={<Users className="size-8" />} naslov="Nema članova" opis={lista.length ? "Nijedan član ne odgovara pretrazi." : undefined} />
      ) : (
        <div className="overflow-hidden rounded-2xl border border-line">
          <table className="w-full text-left text-sm">
            <thead className="hidden bg-surface-2 text-xs uppercase tracking-wider text-muted sm:table-header-group">
              <tr>
                <th className="px-4 py-3 font-medium">Član</th>
                <th className="hidden px-4 py-3 font-medium md:table-cell">Email</th>
                <th className="hidden px-4 py-3 font-medium sm:table-cell">Članarina</th>
                <th className="hidden px-4 py-3 font-medium lg:table-cell">Učlanjen</th>
                <th className="px-4 py-3" />
              </tr>
            </thead>
            <tbody>
              {prikazani.map((c) => (
                <tr
                  key={c.id}
                  onClick={() => setIzabran(c)}
                  className="group cursor-pointer border-t border-line bg-surface transition-colors first:border-t-0 hover:bg-surface-2 sm:first:border-t"
                >
                  <td className="w-full max-w-0 px-4 py-3">
                    <div className="flex items-center gap-3">
                      <span className="grid size-9 shrink-0 place-items-center rounded-full bg-surface-2 text-xs font-bold text-lime group-hover:bg-bg">
                        {inicijali(c.ime, c.prezime)}
                      </span>
                      <div className="min-w-0">
                        <p className="truncate font-medium">
                          {c.ime} {c.prezime}
                        </p>
                        <p className="truncate text-xs text-muted md:hidden">
                          <span className="sm:hidden">{c.tipClanarine} · </span>
                          {c.email}
                        </p>
                      </div>
                    </div>
                  </td>
                  <td className="hidden px-4 py-3 text-muted md:table-cell">{c.email}</td>
                  <td className="hidden px-4 py-3 sm:table-cell">
                    <Oznaka ton={tonTipa(c.tipClanarine)}>{c.tipClanarine}</Oznaka>
                  </td>
                  <td className="hidden px-4 py-3 text-muted lg:table-cell">{datum(c.datumUclanjenja)}</td>
                  <td className="px-4 py-3">
                    <div className="flex items-center justify-end gap-1" onClick={(e) => e.stopPropagation()}>
                      {jeAdmin && (
                        <>
                          <button
                            onClick={() => setForma({ otvorena: true, clan: c })}
                            className="rounded-md p-1.5 text-muted hover:bg-bg hover:text-ink"
                            title="Izmeni"
                          >
                            <Pencil className="size-4" />
                          </button>
                          <button
                            onClick={() => setZaBrisanje(c)}
                            className="rounded-md p-1.5 text-muted hover:bg-danger/10 hover:text-danger"
                            title="Obriši"
                          >
                            <Trash2 className="size-4" />
                          </button>
                        </>
                      )}
                      <button onClick={() => setIzabran(c)} className="rounded-md p-1.5 text-muted hover:text-lime" title="Rezervacije">
                        <ChevronRight className="size-4" />
                      </button>
                    </div>
                  </td>
                </tr>
              ))}
            </tbody>
          </table>
        </div>
      )}

      <FormaClana
        otvorena={forma.otvorena}
        clan={forma.clan}
        zatvori={() => setForma({ otvorena: false })}
        sacuvano={(poruka) => {
          javi(poruka);
          setForma({ otvorena: false });
          ucitaj();
        }}
      />

      <Potvrda
        otvoren={zaBrisanje !== null}
        naslov="Brisanje člana"
        poruka={
          <>
            Obrisati člana{" "}
            <b className="text-ink">
              {zaBrisanje?.ime} {zaBrisanje?.prezime}
            </b>
            ?
          </>
        }
        zatvori={() => setZaBrisanje(null)}
        potvrdi={async () => {
          if (!zaBrisanje) return;
          await api.obrisiClana(zaBrisanje.id);
          javi(`Član ${zaBrisanje.ime} ${zaBrisanje.prezime} je obrisan.`);
          ucitaj();
        }}
      />

      <RezervacijeClana clan={izabran} mozeMenjati={jeAdmin} zatvori={() => setIzabran(null)} />
    </>
  );
}

function Statistika({ oznaka, vrednost, istaknuto }: { oznaka: string; vrednost: number; istaknuto?: boolean }) {
  return (
    <div className={`rounded-xl border p-4 ${istaknuto ? "border-lime/40 bg-lime/5" : "border-line bg-surface"}`}>
      <p className="text-xs uppercase tracking-wider text-muted">{oznaka}</p>
      <p className={`font-display text-4xl font-extrabold leading-tight ${istaknuto ? "text-lime" : ""}`}>{vrednost}</p>
    </div>
  );
}

// ---------- Rezervacije izabranog clana ----------
function RezervacijeClana({ clan, mozeMenjati, zatvori }: { clan: ClanDto | null; mozeMenjati: boolean; zatvori: () => void }) {
  const javi = useObavestenja();
  const [lista, setLista] = useState<RezervacijaDto[] | null>(null);
  const [greska, setGreska] = useState<unknown>(null);
  const [slobodni, setSlobodni] = useState<TreningPretragaDto[]>([]);
  const [treningId, setTreningId] = useState("");
  const [radi, setRadi] = useState<string | null>(null);

  const ucitaj = useCallback(async (c: ClanDto) => {
    setGreska(null);
    try {
      setLista(await api.rezervacijeClana(c.id));
    } catch (g) {
      setGreska(g);
      setLista([]);
    }
  }, []);

  const ucitajSlobodne = useCallback(async () => {
    try {
      setSlobodni(await api.pretraziTreninge({ datumOd: danas(), samoSlobodni: true }));
    } catch {
      setSlobodni([]);
    }
  }, []);

  useEffect(() => {
    if (!clan) return;
    setLista(null);
    setTreningId("");
    ucitaj(clan);
    if (mozeMenjati) ucitajSlobodne();
  }, [clan, mozeMenjati, ucitaj, ucitajSlobodne]);

  const aktivni = new Set((lista ?? []).filter((r) => r.status === "Aktivna").map((r) => r.treningId));
  const ponuda = slobodni.filter((t) => !aktivni.has(t.id) && !uProslosti(t.datumIVreme));
  const sortirano = [...(lista ?? [])].sort((a, b) => b.datumIVremeTreninga.localeCompare(a.datumIVremeTreninga));

  async function rezervisi(e: FormEvent) {
    e.preventDefault();
    if (!clan || !treningId) return;
    setRadi("nova");
    try {
      await api.rezervisi(clan.id, Number(treningId));
      javi(`Rezervacija za ${clan.ime} ${clan.prezime} je napravljena.`);
      setTreningId("");
      await Promise.all([ucitaj(clan), ucitajSlobodne()]);
    } catch (g) {
      javi(porukaGreske(g), "greska");
    } finally {
      setRadi(null);
    }
  }

  async function otkazi(r: RezervacijaDto) {
    if (!clan) return;
    setRadi(String(r.treningId));
    try {
      await api.otkazi(clan.id, r.treningId);
      javi(`Rezervacija za „${r.nazivTreninga}” je otkazana.`);
      await Promise.all([ucitaj(clan), ucitajSlobodne()]);
    } catch (g) {
      javi(porukaGreske(g), "greska");
    } finally {
      setRadi(null);
    }
  }

  return (
    <Modal otvoren={clan !== null} naslov={clan ? `${clan.ime} ${clan.prezime}` : ""} zatvori={zatvori} sirina="max-w-2xl">
      {clan && (
        <div className="space-y-6">
          <div className="flex flex-wrap items-center gap-2 text-sm text-muted">
            <Oznaka ton={tonTipa(clan.tipClanarine)}>{clan.tipClanarine}</Oznaka>
            <span>{clan.email}</span>
            <span className="text-line-strong">·</span>
            <span>član od {datum(clan.datumUclanjenja)}</span>
          </div>

          {mozeMenjati && (
            <form onSubmit={rezervisi} className="flex flex-col gap-2 rounded-xl border border-line bg-bg p-3 sm:flex-row">
              <Izbor value={treningId} onChange={(e) => setTreningId(e.target.value)} className="flex-1">
                <option value="">
                  {ponuda.length ? "Izaberite trening sa slobodnim mestima…" : "Nema dostupnih treninga"}
                </option>
                {ponuda.map((t) => (
                  <option key={t.id} value={t.id}>
                    {t.naziv} — {datum(t.datumIVreme)} {vreme(t.datumIVreme)} ({t.slobodnaMesta} slob.)
                  </option>
                ))}
              </Izbor>
              <Dugme type="submit" varijanta="primarno" disabled={!treningId} ucitava={radi === "nova"}>
                <CalendarPlus className="size-4" /> Rezerviši
              </Dugme>
            </form>
          )}

          {greska != null && <GreskaPanel greska={greska} />}

          {lista === null ? (
            <Ucitavanje />
          ) : sortirano.length === 0 ? (
            <p className="py-6 text-center text-sm text-muted">Član nema nijednu rezervaciju.</p>
          ) : (
            <div className="overflow-hidden rounded-xl border border-line">
              {sortirano.map((r) => {
                const aktivna = r.status === "Aktivna";
                const prosla = uProslosti(r.datumIVremeTreninga);
                return (
                  <div key={r.treningId} className="flex items-center justify-between gap-3 border-b border-line px-4 py-3 last:border-b-0">
                    <div className="min-w-0">
                      <p className="truncate font-medium">{r.nazivTreninga}</p>
                      <p className="text-xs text-muted">
                        {datumIVreme(r.datumIVremeTreninga)} · rezervisano {datum(r.datumRezervacije)}
                      </p>
                    </div>
                    <div className="flex shrink-0 items-center gap-2">
                      {!aktivna ? (
                        <Oznaka ton="opasno">Otkazana</Oznaka>
                      ) : prosla ? (
                        <Oznaka>Održan</Oznaka>
                      ) : (
                        <Oznaka ton="lime">Aktivna</Oznaka>
                      )}
                      {mozeMenjati && aktivna && !prosla && (
                        <Dugme varijanta="tiho" className="h-8 px-2.5" ucitava={radi === String(r.treningId)} onClick={() => otkazi(r)}>
                          Otkaži
                        </Dugme>
                      )}
                    </div>
                  </div>
                );
              })}
            </div>
          )}
        </div>
      )}
    </Modal>
  );
}

// ---------- Forma za dodavanje/izmenu clana ----------
type PodaciClana = { ime: string; prezime: string; email: string; datumUclanjenja: string; tipClanarine: string };
const prazanClan = (): PodaciClana => ({ ime: "", prezime: "", email: "", datumUclanjenja: danas(), tipClanarine: "Osnovna" });

function FormaClana({
  otvorena,
  clan,
  zatvori,
  sacuvano,
}: {
  otvorena: boolean;
  clan?: ClanDto;
  zatvori: () => void;
  sacuvano: (poruka: string) => void;
}) {
  const [podaci, setPodaci] = useState<PodaciClana>(prazanClan);
  const [radi, setRadi] = useState(false);
  const [greska, setGreska] = useState<unknown>(null);

  useEffect(() => {
    if (!otvorena) return;
    setGreska(null);
    setPodaci(
      clan
        ? {
            ime: clan.ime,
            prezime: clan.prezime,
            email: clan.email,
            datumUclanjenja: zaDatumUnos(clan.datumUclanjenja),
            tipClanarine: clan.tipClanarine,
          }
        : prazanClan(),
    );
  }, [otvorena, clan]);

  async function posalji(e: FormEvent) {
    e.preventDefault();
    setRadi(true);
    setGreska(null);
    try {
      if (clan) {
        const { ime, prezime, email, tipClanarine } = podaci;
        await api.izmeniClana(clan.id, { ime, prezime, email, tipClanarine });
        sacuvano(`Podaci člana ${ime} ${prezime} su izmenjeni.`);
      } else {
        await api.kreirajClana({ ...podaci, datumUclanjenja: `${podaci.datumUclanjenja}T00:00:00` });
        sacuvano(`Član ${podaci.ime} ${podaci.prezime} je dodat.`);
      }
    } catch (g) {
      setGreska(g);
    } finally {
      setRadi(false);
    }
  }

  const tekst = (k: keyof PodaciClana) => ({
    value: podaci[k],
    onChange: (e: React.ChangeEvent<HTMLInputElement>) => setPodaci({ ...podaci, [k]: e.target.value }),
  });

  return (
    <Modal otvoren={otvorena} naslov={clan ? "Izmena člana" : "Novi član"} zatvori={zatvori}>
      <form onSubmit={posalji} className="grid gap-4 sm:grid-cols-2">
        <Polje oznaka="Ime">
          <Unos required {...tekst("ime")} />
        </Polje>
        <Polje oznaka="Prezime">
          <Unos required {...tekst("prezime")} />
        </Polje>
        <div className="sm:col-span-2">
          <Polje oznaka="Email">
            <Unos type="email" required {...tekst("email")} />
          </Polje>
          <p className="mt-1 text-xs text-muted">Nalog sa istim emailom se automatski povezuje sa ovim članom.</p>
        </div>
        <Polje oznaka="Datum učlanjenja">
          <Unos type="date" required disabled={!!clan} {...tekst("datumUclanjenja")} />
        </Polje>
        <Polje oznaka="Članarina">
          <Izbor value={podaci.tipClanarine} onChange={(e) => setPodaci({ ...podaci, tipClanarine: e.target.value })}>
            {TIPOVI.map((t) => (
              <option key={t}>{t}</option>
            ))}
          </Izbor>
        </Polje>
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
