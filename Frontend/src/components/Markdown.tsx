import type { ReactNode } from "react";

// Mali prikaz Markdown-a za odgovore modela: naslovi, liste, tabele, **podebljano**, `kod`.
// Namerno bez biblioteke i bez dangerouslySetInnerHTML (tekst modela se nikad ne tumaci kao HTML).

function linija(tekst: string, kljuc: string | number): ReactNode {
  const delovi = tekst.split(/(\*\*[^*]+\*\*|`[^`]+`)/g).filter(Boolean);
  return (
    <span key={kljuc}>
      {delovi.map((d, i) =>
        d.startsWith("**") && d.endsWith("**") ? (
          <strong key={i} className="font-semibold text-ink">
            {d.slice(2, -2)}
          </strong>
        ) : d.startsWith("`") && d.endsWith("`") ? (
          <code key={i} className="rounded bg-surface-2 px-1 py-0.5 text-[0.85em] text-lime">
            {d.slice(1, -1)}
          </code>
        ) : (
          d
        ),
      )}
    </span>
  );
}

const celije = (red: string) =>
  red
    .trim()
    .replace(/^\||\|$/g, "")
    .split("|")
    .map((c) => c.trim());

const jeRazdelnik = (red: string) => /^\s*\|?\s*:?-{2,}:?\s*(\|\s*:?-{2,}:?\s*)*\|?\s*$/.test(red);

export function Markdown({ tekst }: { tekst: string }) {
  const redovi = tekst.replace(/\r/g, "").split("\n");
  const blokovi: ReactNode[] = [];
  let i = 0;

  while (i < redovi.length) {
    const red = redovi[i];

    if (!red.trim()) {
      i++;
      continue;
    }

    // Tabela: red sa | pa red razdelnika
    if (red.includes("|") && i + 1 < redovi.length && jeRazdelnik(redovi[i + 1])) {
      const zaglavlje = celije(red);
      const telo: string[][] = [];
      i += 2;
      while (i < redovi.length && redovi[i].includes("|") && redovi[i].trim()) {
        telo.push(celije(redovi[i]));
        i++;
      }
      blokovi.push(
        <div key={blokovi.length} className="overflow-x-auto rounded-lg border border-line">
          <table className="w-full text-left text-sm">
            <thead className="bg-surface-2 text-xs uppercase tracking-wider text-muted">
              <tr>
                {zaglavlje.map((c, j) => (
                  <th key={j} className="px-3 py-2 font-medium">
                    {linija(c, j)}
                  </th>
                ))}
              </tr>
            </thead>
            <tbody>
              {telo.map((r, j) => (
                <tr key={j} className="border-t border-line">
                  {r.map((c, k) => (
                    <td key={k} className="px-3 py-2 align-top">
                      {linija(c, k)}
                    </td>
                  ))}
                </tr>
              ))}
            </tbody>
          </table>
        </div>,
      );
      continue;
    }

    // Naslov
    const naslov = red.match(/^#{1,6}\s+(.*)$/);
    if (naslov) {
      blokovi.push(
        <p key={blokovi.length} className="font-semibold text-ink">
          {linija(naslov[1], 0)}
        </p>,
      );
      i++;
      continue;
    }

    // Lista (- , * , 1.)
    if (/^\s*([-*•]|\d+[.)])\s+/.test(red)) {
      const numerisana = /^\s*\d+[.)]\s+/.test(red);
      const stavke: string[] = [];
      while (i < redovi.length && /^\s*([-*•]|\d+[.)])\s+/.test(redovi[i])) {
        stavke.push(redovi[i].replace(/^\s*([-*•]|\d+[.)])\s+/, ""));
        i++;
      }
      const Lista = numerisana ? "ol" : "ul";
      blokovi.push(
        <Lista key={blokovi.length} className={`space-y-1 pl-5 ${numerisana ? "list-decimal" : "list-disc"} marker:text-lime`}>
          {stavke.map((s, j) => (
            <li key={j}>{linija(s, j)}</li>
          ))}
        </Lista>,
      );
      continue;
    }

    // Obican pasus (spaja uzastopne redove)
    const pasus: string[] = [];
    while (
      i < redovi.length &&
      redovi[i].trim() &&
      !/^#{1,6}\s/.test(redovi[i]) &&
      !/^\s*([-*•]|\d+[.)])\s+/.test(redovi[i]) &&
      !(redovi[i].includes("|") && i + 1 < redovi.length && jeRazdelnik(redovi[i + 1]))
    ) {
      pasus.push(redovi[i]);
      i++;
    }
    blokovi.push(
      <p key={blokovi.length}>
        {pasus.map((p, j) => (
          <span key={j}>
            {j > 0 && <br />}
            {linija(p, j)}
          </span>
        ))}
      </p>,
    );
  }

  return <div className="space-y-3 leading-relaxed">{blokovi}</div>;
}
