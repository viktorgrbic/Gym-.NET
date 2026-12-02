// Pomocne funkcije za prikaz datuma (API salje lokalno vreme bez zone, npr. 2027-01-14T07:00:00)

const LOKAL = "sr-Latn-RS";

export const dan = (iso: string) => new Date(iso).getDate();

export const mesec = (iso: string) =>
  new Date(iso).toLocaleDateString(LOKAL, { month: "short" }).replace(".", "").toUpperCase();

export const danUNedelji = (iso: string) =>
  new Date(iso).toLocaleDateString(LOKAL, { weekday: "short" }).replace(".", "");

export const vreme = (iso: string | Date) =>
  new Date(iso).toLocaleTimeString(LOKAL, { hour: "2-digit", minute: "2-digit" });

export const datum = (iso: string) =>
  new Date(iso).toLocaleDateString(LOKAL, { day: "numeric", month: "numeric", year: "numeric" });

export const datumIVreme = (iso: string) => `${datum(iso)} u ${vreme(iso)}`;

export const kraj = (iso: string, trajanjeMin: number) =>
  vreme(new Date(new Date(iso).getTime() + trajanjeMin * 60000));

export const uProslosti = (iso: string) => new Date(iso).getTime() < Date.now();

// Vrednost za <input type="datetime-local"> i <input type="date">
export const zaDatumVremeUnos = (iso: string) => iso.slice(0, 16);
export const zaDatumUnos = (iso: string) => iso.slice(0, 10);

export const danas = () => {
  const d = new Date();
  const p = (n: number) => String(n).padStart(2, "0");
  return `${d.getFullYear()}-${p(d.getMonth() + 1)}-${p(d.getDate())}`;
};

export const inicijali = (ime: string, prezime: string) => `${ime[0] ?? ""}${prezime[0] ?? ""}`.toUpperCase();
