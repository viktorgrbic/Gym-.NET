import { useState, type FormEvent } from "react";
import { Navigate, useNavigate } from "react-router-dom";
import { ArrowRight, Bot, CalendarCheck, ShieldCheck } from "lucide-react";
import { api } from "../api";
import { useAuth } from "../auth";
import { Logo } from "../components/Layout";
import { Dugme, GreskaPanel, Izbor, Polje, Unos } from "../components/ui";

export default function Prijava() {
  const { sesija, prijavi } = useAuth();
  const navigacija = useNavigate();
  const [rezim, setRezim] = useState<"prijava" | "registracija">("prijava");
  const [email, setEmail] = useState("");
  const [lozinka, setLozinka] = useState("");
  const [ime, setIme] = useState("");
  const [prezime, setPrezime] = useState("");
  const [tipClanarine, setTipClanarine] = useState("Osnovna");
  const [radi, setRadi] = useState(false);
  const [greska, setGreska] = useState<unknown>(null);

  if (sesija) return <Navigate to="/" replace />;

  async function posalji(e: FormEvent) {
    e.preventDefault();
    setRadi(true);
    setGreska(null);
    try {
      const token =
        rezim === "prijava"
          ? await api.prijava(email, lozinka)
          : await api.registracija({ email, lozinka, ime, prezime, tipClanarine });
      prijavi(token);
      navigacija("/", { replace: true });
    } catch (g) {
      setGreska(g);
    } finally {
      setRadi(false);
    }
  }

  return (
    <div className="grid min-h-screen lg:grid-cols-[1.15fr_1fr]">
      {/* Leva strana: predstavljanje */}
      <section className="pozadina-mreza relative hidden overflow-hidden border-r border-line lg:flex lg:flex-col lg:justify-between lg:p-12">
        <div className="pointer-events-none absolute -left-40 -top-40 size-[520px] rounded-full bg-lime/10 blur-3xl" />
        <Logo veliki />
        <div className="relative">
          <p className="mb-4 text-xs font-semibold uppercase tracking-[0.3em] text-lime">Napredne .NET tehnologije</p>
          <h1 className="font-display text-8xl font-extrabold uppercase leading-[0.85] tracking-tight">
            Treniraj
            <br />
            <span className="text-lime">pametnije.</span>
          </h1>
          <p className="mt-6 max-w-md text-muted">
            Pretraga treninga, rezervacije u jednom kliku i AI asistent koji odgovara na osnovu stvarnih podataka
            teretane.
          </p>
        </div>
        <div className="relative grid grid-cols-3 gap-4 text-sm">
          {[
            { ikonica: CalendarCheck, tekst: "Rezervacije uz proveru kapaciteta" },
            { ikonica: Bot, tekst: "Asistent sa pozivanjem upita (function calling)" },
            { ikonica: ShieldCheck, tekst: "JWT prijava i prava po ulogama" },
          ].map(({ ikonica: Ikonica, tekst }) => (
            <div key={tekst} className="rounded-xl border border-line bg-surface/60 p-4">
              <Ikonica className="mb-2 size-5 text-lime" />
              <p className="text-muted">{tekst}</p>
            </div>
          ))}
        </div>
      </section>

      {/* Desna strana: forma */}
      <section className="flex items-center justify-center px-4 py-12 sm:px-8">
        <div className="w-full max-w-sm">
          <div className="mb-10 lg:hidden">
            <Logo veliki />
          </div>

          <div className="mb-8 grid grid-cols-2 rounded-xl border border-line bg-surface p-1">
            {(["prijava", "registracija"] as const).map((r) => (
              <button
                key={r}
                onClick={() => {
                  setRezim(r);
                  setGreska(null);
                }}
                className={`h-9 rounded-lg text-sm font-medium capitalize transition-colors ${
                  rezim === r ? "bg-lime text-bg" : "text-muted hover:text-ink"
                }`}
              >
                {r}
              </button>
            ))}
          </div>

          <h2 className="font-display text-4xl font-extrabold uppercase tracking-tight">
            {rezim === "prijava" ? "Dobrodošli nazad" : "Novi nalog"}
          </h2>
          <p className="mb-8 mt-2 text-sm text-muted">
            {rezim === "prijava"
              ? "Prijavite se email adresom i lozinkom."
              : "Registracijom postajete član teretane i odmah možete da rezervišete treninge. Treneri se registruju emailom koji je uneo administrator."}
          </p>

          <form onSubmit={posalji} className="space-y-4">
            {rezim === "registracija" && (
              <>
                <div className="grid grid-cols-2 gap-3">
                  <Polje oznaka="Ime">
                    <Unos required autoComplete="given-name" value={ime} onChange={(e) => setIme(e.target.value)} />
                  </Polje>
                  <Polje oznaka="Prezime">
                    <Unos required autoComplete="family-name" value={prezime} onChange={(e) => setPrezime(e.target.value)} />
                  </Polje>
                </div>
                <Polje oznaka="Članarina">
                  <Izbor value={tipClanarine} onChange={(e) => setTipClanarine(e.target.value)}>
                    <option>Osnovna</option>
                    <option>Premium</option>
                    <option>Studentska</option>
                  </Izbor>
                </Polje>
              </>
            )}
            <Polje oznaka="Email">
              <Unos type="email" required autoComplete="email" value={email} onChange={(e) => setEmail(e.target.value)} />
            </Polje>
            <Polje oznaka="Lozinka">
              <Unos
                type="password"
                required
                autoComplete={rezim === "prijava" ? "current-password" : "new-password"}
                value={lozinka}
                onChange={(e) => setLozinka(e.target.value)}
              />
            </Polje>
            {rezim === "registracija" && (
              <p className="text-xs text-muted">Najmanje 6 znakova, od toga bar jedna cifra.</p>
            )}
            {greska != null && <GreskaPanel greska={greska} />}
            <Dugme type="submit" varijanta="primarno" ucitava={radi} className="h-11 w-full">
              {rezim === "prijava" ? "Prijavi se" : "Napravi nalog"}
              <ArrowRight className="size-4" />
            </Dugme>
          </form>
        </div>
      </section>
    </div>
  );
}
