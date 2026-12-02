import { StrictMode } from "react";
import { createRoot } from "react-dom/client";
import { BrowserRouter } from "react-router-dom";
import "@fontsource-variable/inter";
import "@fontsource/barlow-condensed/600.css";
import "@fontsource/barlow-condensed/700.css";
import "@fontsource/barlow-condensed/800.css";
import "./index.css";
import App from "./App";
import { AuthProvider } from "./auth";
import { ObavestenjaProvider } from "./components/ui";

createRoot(document.getElementById("root")!).render(
  <StrictMode>
    <BrowserRouter>
      <AuthProvider>
        <ObavestenjaProvider>
          <App />
        </ObavestenjaProvider>
      </AuthProvider>
    </BrowserRouter>
  </StrictMode>,
);
