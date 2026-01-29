
import React from "react";
import { Routes, Route } from "react-router-dom";
import MenuLayout from "./MenuLayout";
import Home from "./Pages/Home";
import Products from "./Pages/Products";
import Customers from "./Pages/Customers";
import Web from "./Pages/Web";
import Finance from "./Pages/Finance";
import Configuration from "./Pages/Configuration";
import Admin from "./Pages/Admin";
import Developer from "./Pages/Developer";
import Orders from "./Pages/OrderManagement";
import InStore from "./Pages/InStore";
import Warehouse from "./Pages/Warehouse";
import Campaigns from "./Pages/Campaigns";
import CampaignSearch from "./Pages/CampaignSearch";
import CampaignUpdate from "./Pages/CampaignUpdate";

const App: React.FC = () => {
  return (
    <MenuLayout>
        <Routes>
          <Route path="/" element={<Home />} />
          <Route path="/products" element={<Products />} />
          <Route path="/web" element={<Web />} />
          <Route path="/customers" element={<Customers />} />
          <Route path="/finance" element={<Finance />} />
          <Route path="/configuration" element={<Configuration />} />
          <Route path="/admin" element={<Admin />} />
          <Route path="/developer" element={<Developer />} />
          <Route path="/orders" element={<Orders/>} />
          <Route path="/in-store" element={<InStore />} />
          <Route path="/warehouse" element={<Warehouse />} />
          <Route path="/campaigns" element={<Campaigns />} />
          <Route path="/campaigns/search" element={<CampaignSearch />} />
          <Route path="/campaigns/update" element={<CampaignUpdate />} />
          <Route path="*" element={<div className="text-zinc-950">Page not found</div>} />
        </Routes>
    </MenuLayout>
  );
};

export default App;