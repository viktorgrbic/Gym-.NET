import { useCallback, useEffect, useMemo, useState } from "react";
import { useNavigate } from "react-router-dom";
import { CalendarCheck, Clock, UserX } from "lucide-react";
import { api, type RezervacijaDto } from "../api";
import { useAuth } from "../auth";
import { dan, datum, datumIVreme, mesec, uProslosti, vreme } from "../format";
import { Dugme, GreskaPanel, Naslov, Oznaka, Potvrda, Prazno, Ucitavanje, useObavestenja } from "../components/ui";

export default function MojeRezervacije() {
  const { clan } = useAuth();
  const javi = useObavestenja();
  const navigacija = useNavigate();
  const [lista, setLista] = useState<RezervacijaDto[] | null>(null);
  const [greska, setGreska] = useState<unknown>(null);
  const [zaOtkaz, setZaOtkaz] = useState<RezervacijaDto | null>(null);

  const ucitaj = useCallback(async () => {
    if (!clan) return;
    setGreska(null);
    try {
      setLista(await api.rezervacijeClana(clan.id));
    } catch (g) {
      setGreska(g);
      setLista([]);
    }
  }, [clan]);

  useEffect(() => {
    ucitaj();
  }, [ucitaj]);

  const [predstojece, ostale] = useMemo(() => {
    const sortirano = [...(lista ?? [])].sort((a, b) => a.datumIVremeTreninga.localeCompare(b.datumIVremeTreninga));
    const jeAktivnaBuduca = (r: RezervacijaDto) => r.status === "Aktivna" && !uProslosti(r.datumIVremeTreninga);
    return [sortirano.filter(jeAktivnaBuduca), sortirano.filter((r) => !jeAktivnaBuduca(r)).reverse()];
  }, [lista]);

  if (clan === undefined) return <Ucitavanje />;

  if (clan === null)
    return (
      <>
        <Naslov nadnaslov="Član" naslov="Moje rezervacije" />
        <Prazno
          ikonica={<UserX className="size-8" />}
          naslov="Nalog nije povezan"
          opis="Nalog se povezuje sa članom teretane preko iste email adrese. Obratite se administratoru."
        />
      </>
    );

  return (
    <>
      <Naslov
        nadnaslov={`${clan.ime} ${clan.prezime} · ${clan.tipClanarine}`}
        naslov="Moje rezervacije"
        opis="Aktivne rezervacije za buduće treninge možete otkazati. Otkazano mesto odmah postaje slobodno za druge."
        akcija={
          <Dugme varijanta="primarno" onClick={() => navigacija("/")}>
            <CalendarCheck className="size-4" /> Rezerviši trening
          </Dugme>
        }
      />

      {greska != null && (
        <div className="mb-6">
          <GreskaPanel greska={greska} />
        </div>
      )}

      {lista === null ? (
        <Ucitavanje />
      ) : lista.length === 0 ? (
        <Prazno
          ikonica={<CalendarCheck className="size-8" />}
          naslov="Još nema rezervacija"
          opis="Izaberite trening u rasporedu i rezervišite mesto jednim klikom."
        />
      ) : (
        <div className="space-y-12">
          <section>
            <h2 className="mb-4 font-display text-3xl font-extrabold uppercase">
              Predstojeće <span className="text-lime">{predstojece.length}</span>
            </h2>
            {predstojece.length === 0 ? (
              <p className="text-sm text-muted">Nemate aktivnih rezervacija za predstojeće treninge.</p>
            ) : (
              <div className="grid gap-4 md:grid-cols-2">
                {predstojece.map((r) => (
                  <article
                    key={r.treningId}
                    className="flex items-center gap-4 rounded-2xl border border-lime/40 bg-surface p-5"
                  >
                    <div className="flex w-16 shrink-0 flex-col items-center rounded-xl bg-lime py-2 text-bg">
                      <span className="font-display text-3xl font-extrabold leading-none">{dan(r.datumIVremeTreninga)}</span>
                      <span className="text-[11px] font-bold tracking-wider">{mesec(r.datumIVremeTreninga)}</span>
                    </div>
                    <div className="min-w-0 flex-1">
                      <h3 className="truncate font-display text-2xl font-bold uppercase">{r.nazivTreninga}</h3>
                      <p className="flex items-center gap-1.5 text-sm text-muted">
                        <Clock className="size-3.5" /> {vreme(r.datumIVremeTreninga)}
                      </p>
                      <p className="mt-0.5 text-xs text-muted">Rezervisano {datum(r.datumRezervacije)}</p>
                    </div>
                    <Dugme varijanta="opasno" onClick={() => setZaOtkaz(r)}>
                      Otkaži
                    </Dugme>
                  </article>
                ))}
              </div>
            )}
          </section>

          {ostale.length > 0 && (
            <section>
              <h2 className="mb-4 font-display text-3xl font-extrabold uppercase text-muted">Istorija</h2>
              <div className="overflow-hidden rounded-2xl border border-line">
                {ostale.map((r) => (
                  <div
                    key={r.treningId}
                    className="flex items-center justify-between gap-4 border-b border-line bg-surface px-5 py-3 last:border-b-0"
                  >
                    <div className="min-w-0">
                      <p className="truncate font-medium">{r.nazivTreninga}</p>
                      <p className="text-xs text-muted">{datumIVreme(r.datumIVremeTreninga)}</p>
                    </div>
                    {r.status === "Otkazana" ? <Oznaka ton="opasno">Otkazana</Oznaka> : <Oznaka>Održan</Oznaka>}
                  </div>
                ))}
              </div>
            </section>
          )}
        </div>
      )}

      <Potvrda
        otvoren={zaOtkaz !== null}
        naslov="Otkazivanje"
        tekstPotvrde="Otkaži rezervaciju"
        poruka={
          zaOtkaz && (
            <>
              Otkazati rezervaciju za <b className="text-ink">{zaOtkaz.nazivTreninga}</b>,{" "}
              {datumIVreme(zaOtkaz.datumIVremeTreninga)}?
            </>
          )
        }
        zatvori={() => setZaOtkaz(null)}
        potvrdi={async () => {
          if (!zaOtkaz || !clan) return;
          await api.otkazi(clan.id, zaOtkaz.treningId);
          javi(`Rezervacija za „${zaOtkaz.nazivTreninga}” je otkazana.`);
          await ucitaj();
        }}
      />
    </>
  );
}
