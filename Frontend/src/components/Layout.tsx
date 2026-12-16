import { useState } from "react";
import { NavLink, Outlet } from "react-router-dom";
import { CalendarCheck, Dumbbell, LogOut, Sparkles, UserRound, Users } from "lucide-react";
import { useAuth } from "../auth";
import { Potvrda } from "./ui";

export function Logo({ veliki = false, samoZnak = false }: { veliki?: boolean; samoZnak?: boolean }) {
  return (
    <span className="inline-flex items-center gap-2">
      <span className="grid size-8 place-items-center rounded-lg bg-lime text-bg">
        <Dumbbell className="size-5" strokeWidth={2.5} />
      </span>
      {!samoZnak && (
        <span className={`font-display font-extrabold uppercase tracking-tight ${veliki ? "text-3xl" : "text-2xl"}`}>
          Teretana
        </span>
      )}
    </span>
  );
}

const ulogaNaziv: Record<string, string> = { Admin: "Administrator", Trener: "Trener", Clan: "Član" };

export function Layout() {
  const { sesija, odjavi, ima } = useAuth();
  const [pitajOdjavu, setPitajOdjavu] = useState(false);

  const stavke = [
    { do: "/", tekst: "Treninzi", ikonica: Dumbbell, vidi: true },
    { do: "/moje-rezervacije", tekst: "Moje rezervacije", ikonica: CalendarCheck, vidi: ima("Clan") },
    { do: "/asistent", tekst: "AI asistent", ikonica: Sparkles, vidi: true },
    { do: "/treneri", tekst: "Treneri", ikonica: UserRound, vidi: true },
    { do: "/clanovi", tekst: "Članovi", ikonica: Users, vidi: ima("Admin", "Trener") },
  ].filter((s) => s.vidi);

  return (
    <div className="min-h-screen">
      <header className="sticky top-0 z-40 border-b border-line bg-bg/85 backdrop-blur-md">
        <div className="mx-auto flex h-16 max-w-7xl items-center gap-2 px-4 sm:gap-6 sm:px-6">
          <NavLink to="/" className="shrink-0">
            <span className="sm:hidden">
              <Logo samoZnak />
            </span>
            <span className="hidden sm:inline">
              <Logo />
            </span>
          </NavLink>

          <nav className="-mx-1 flex flex-1 gap-1 overflow-x-auto px-1 [scrollbar-width:none]">
            {stavke.map(({ do: putanja, tekst, ikonica: Ikonica }) => (
              <NavLink
                key={putanja}
                to={putanja}
                end={putanja === "/"}
                className={({ isActive }) =>
                  `inline-flex h-9 shrink-0 items-center gap-2 rounded-lg px-3 text-sm transition-colors ${
                    isActive ? "bg-lime/12 text-lime" : "text-muted hover:bg-surface-2 hover:text-ink"
                  }`
                }
              >
                <Ikonica className="size-4" />
                <span className="hidden md:inline">{tekst}</span>
              </NavLink>
            ))}
          </nav>

          {sesija && (
            <div className="flex shrink-0 items-center gap-3">
              <div className="hidden text-right leading-tight lg:block">
                <p className="text-sm">{sesija.email}</p>
                <p className="text-xs text-lime">{sesija.uloge.map((u) => ulogaNaziv[u] ?? u).join(", ")}</p>
              </div>
              <button
                onClick={() => setPitajOdjavu(true)}
                className="inline-flex h-9 items-center gap-2 rounded-lg border border-line px-3 text-sm text-muted hover:border-line-strong hover:text-ink"
                title="Odjava"
              >
                <LogOut className="size-4" />
                <span className="hidden sm:inline">Odjava</span>
              </button>
            </div>
          )}
        </div>
      </header>

      <main className="mx-auto max-w-7xl px-4 py-10 sm:px-6">
        <Outlet />
      </main>

      <Potvrda
        otvoren={pitajOdjavu}
        naslov="Odjava"
        poruka="Da li sigurno želite da se odjavite?"
        tekstPotvrde="Odjavi se"
        zatvori={() => setPitajOdjavu(false)}
        potvrdi={async () => odjavi()}
      />
    </div>
  );
}
