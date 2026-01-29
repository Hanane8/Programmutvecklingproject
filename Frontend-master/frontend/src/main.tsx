import React from "react";
import ReactDOM from "react-dom/client";
import App from "./App";
import "./index.css";
import ViskAnna from "./ViskAnna";
import { BrowserRouter } from "react-router-dom";


const root = ReactDOM.createRoot(document.getElementById("root")!);

root.render(
  <React.StrictMode>
    <BrowserRouter>
      <App />
      <ViskAnna/>
    </BrowserRouter>
  </React.StrictMode>
);
