import type { ReactNode } from "react";
import { Navigate, Route, Routes } from "react-router-dom";
import { useAuth } from "./auth";
import { Layout } from "./components/Layout";
import Prijava from "./pages/Prijava";
import Treninzi from "./pages/Treninzi";
import MojeRezervacije from "./pages/MojeRezervacije";
import Asistent from "./pages/Asistent";
import Treneri from "./pages/Treneri";
import Clanovi from "./pages/Clanovi";

// Stranica dostupna samo prijavljenom korisniku (i po potrebi samo nekim ulogama)
function Zasticeno({ uloge, children }: { uloge?: string[]; children: ReactNode }) {
  const { sesija, ima } = useAuth();
  if (!sesija) return <Navigate to="/prijava" replace />;
  if (uloge && !ima(...uloge)) return <Navigate to="/" replace />;
  return <>{children}</>;
}

export default function App() {
  return (
    <Routes>
      <Route path="/prijava" element={<Prijava />} />
      <Route
        element={
          <Zasticeno>
            <Layout />
          </Zasticeno>
        }
      >
        <Route path="/" element={<Treninzi />} />
        <Route
          path="/moje-rezervacije"
          element={
            <Zasticeno uloge={["Clan"]}>
              <MojeRezervacije />
            </Zasticeno>
          }
        />
        <Route path="/asistent" element={<Asistent />} />
        <Route path="/treneri" element={<Treneri />} />
        <Route
          path="/clanovi"
          element={
            <Zasticeno uloge={["Admin", "Trener"]}>
              <Clanovi />
            </Zasticeno>
          }
        />
      </Route>
      <Route path="*" element={<Navigate to="/" replace />} />
    </Routes>
  );
}
