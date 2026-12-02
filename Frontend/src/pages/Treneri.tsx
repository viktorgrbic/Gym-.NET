import { useCallback, useEffect, useState, type FormEvent } from "react";
import { Mail, Pencil, Plus, Trash2, UserRound } from "lucide-react";
import { api, type TrenerDto, type TrenerUlaz } from "../api";
import { useAuth } from "../auth";
import { inicijali } from "../format";
import {
  Dugme,
  GreskaPanel,
  Modal,
  Naslov,
  Oznaka,
  Polje,
  Potvrda,
  Prazno,
  Ucitavanje,
  Unos,
  useObavestenja,
} from "../components/ui";

export default function Treneri() {
  const { ima } = useAuth();
  const javi = useObavestenja();
  const jeAdmin = ima("Admin");

  const [lista, setLista] = useState<TrenerDto[] | null>(null);
  const [greska, setGreska] = useState<unknown>(null);
  const [forma, setForma] = useState<{ otvorena: boolean; trener?: TrenerDto }>({ otvorena: false });
  const [zaBrisanje, setZaBrisanje] = useState<TrenerDto | null>(null);

  const ucitaj = useCallback(async () => {
    setGreska(null);
    try {
      setLista(await api.treneri());
    } catch (g) {
      setGreska(g);
      setLista([]);
    }
  }, []);

  useEffect(() => {
    ucitaj();
  }, [ucitaj]);

  return (
    <>
      <Naslov
        nadnaslov="Tim"
        naslov="Treneri"
        opis="Treneri koji vode grupne treninge. Dodavanje, izmenu i brisanje radi administrator."
        akcija={
          jeAdmin && (
            <Dugme varijanta="primarno" onClick={() => setForma({ otvorena: true })}>
              <Plus className="size-4" /> Novi trener
            </Dugme>
          )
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
        <Prazno ikonica={<UserRound className="size-8" />} naslov="Nema trenera" />
      ) : (
        <div className="grid gap-4 sm:grid-cols-2 lg:grid-cols-3">
          {lista.map((t) => (
            <article
              key={t.id}
              className="group relative overflow-hidden rounded-2xl border border-line bg-surface p-6 transition-colors hover:border-line-strong"
            >
              <div className="pointer-events-none absolute -right-6 -top-10 font-display text-[9rem] font-extrabold leading-none text-surface-2 select-none">
                {inicijali(t.ime, t.prezime)}
              </div>
              <div className="relative">
                <div className="mb-5 flex items-start justify-between">
                  <span className="grid size-14 place-items-center rounded-2xl bg-lime font-display text-2xl font-extrabold text-bg">
                    {inicijali(t.ime, t.prezime)}
                  </span>
                  {jeAdmin && (
                    <div className="flex gap-1 opacity-100 transition-opacity md:opacity-0 md:group-hover:opacity-100">
                      <button
                        onClick={() => setForma({ otvorena: true, trener: t })}
                        className="rounded-md p-1.5 text-muted hover:bg-surface-2 hover:text-ink"
                        title="Izmeni"
                      >
                        <Pencil className="size-4" />
                      </button>
                      <button
                        onClick={() => setZaBrisanje(t)}
                        className="rounded-md p-1.5 text-muted hover:bg-danger/10 hover:text-danger"
                        title="Obriši"
                      >
                        <Trash2 className="size-4" />
                      </button>
                    </div>
                  )}
                </div>
                <h3 className="font-display text-3xl font-bold uppercase leading-none">
                  {t.ime}
                  <br />
                  {t.prezime}
                </h3>
                <div className="mt-3">
                  <Oznaka ton="lime">{t.specijalnost}</Oznaka>
                </div>
                <a
                  href={`mailto:${t.email}`}
                  className="mt-4 inline-flex items-center gap-1.5 text-sm text-muted hover:text-ink"
                >
                  <Mail className="size-3.5" />
                  {t.email}
                </a>
              </div>
            </article>
          ))}
        </div>
      )}

      <FormaTrenera
        otvorena={forma.otvorena}
        trener={forma.trener}
        zatvori={() => setForma({ otvorena: false })}
        sacuvano={(poruka) => {
          javi(poruka);
          setForma({ otvorena: false });
          ucitaj();
        }}
      />

      <Potvrda
        otvoren={zaBrisanje !== null}
        naslov="Brisanje trenera"
        poruka={
          <>
            Obrisati trenera{" "}
            <b className="text-ink">
              {zaBrisanje?.ime} {zaBrisanje?.prezime}
            </b>
            ? Trener koji vodi treninge ne može biti obrisan.
          </>
        }
        zatvori={() => setZaBrisanje(null)}
        potvrdi={async () => {
          if (!zaBrisanje) return;
          await api.obrisiTrenera(zaBrisanje.id);
          javi(`Trener ${zaBrisanje.ime} ${zaBrisanje.prezime} je obrisan.`);
          ucitaj();
        }}
      />
    </>
  );
}

const prazanTrener: TrenerUlaz = { ime: "", prezime: "", email: "", specijalnost: "" };

function FormaTrenera({
  otvorena,
  trener,
  zatvori,
  sacuvano,
}: {
  otvorena: boolean;
  trener?: TrenerDto;
  zatvori: () => void;
  sacuvano: (poruka: string) => void;
}) {
  const [podaci, setPodaci] = useState<TrenerUlaz>(prazanTrener);
  const [radi, setRadi] = useState(false);
  const [greska, setGreska] = useState<unknown>(null);

  useEffect(() => {
    if (!otvorena) return;
    setGreska(null);
    setPodaci(
      trener
        ? { ime: trener.ime, prezime: trener.prezime, email: trener.email, specijalnost: trener.specijalnost }
        : prazanTrener,
    );
  }, [otvorena, trener]);

  async function posalji(e: FormEvent) {
    e.preventDefault();
    setRadi(true);
    setGreska(null);
    try {
      if (trener) {
        await api.izmeniTrenera(trener.id, podaci);
        sacuvano(`Podaci trenera ${podaci.ime} ${podaci.prezime} su izmenjeni.`);
      } else {
        await api.kreirajTrenera(podaci);
        sacuvano(`Trener ${podaci.ime} ${podaci.prezime} je dodat.`);
      }
    } catch (g) {
      setGreska(g);
    } finally {
      setRadi(false);
    }
  }

  const polje = (k: keyof TrenerUlaz) => ({
    value: podaci[k],
    onChange: (e: React.ChangeEvent<HTMLInputElement>) => setPodaci({ ...podaci, [k]: e.target.value }),
  });

  return (
    <Modal otvoren={otvorena} naslov={trener ? "Izmena trenera" : "Novi trener"} zatvori={zatvori}>
      <form onSubmit={posalji} className="grid gap-4 sm:grid-cols-2">
        <Polje oznaka="Ime">
          <Unos required {...polje("ime")} />
        </Polje>
        <Polje oznaka="Prezime">
          <Unos required {...polje("prezime")} />
        </Polje>
        <div className="sm:col-span-2">
          <Polje oznaka="Email">
            <Unos type="email" required {...polje("email")} />
          </Polje>
        </div>
        <div className="sm:col-span-2">
          <Polje oznaka="Specijalnost">
            <Unos required placeholder="npr. Funkcionalni trening" {...polje("specijalnost")} />
          </Polje>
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
