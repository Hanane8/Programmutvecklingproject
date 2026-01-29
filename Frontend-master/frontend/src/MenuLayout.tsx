import React, { useState, useEffect } from "react";
import type { ReactNode } from "react";
import { useNavigate, useLocation } from "react-router-dom";

type SidebarItem = {
  label: string;
  path: string;
  children?: SidebarItem[];
  disabled?: boolean;
};
//list shown in the menu
const sidebarItems: SidebarItem[] = [
  { label: "Home", path: "/" },
  {
    label: "Products", path: "/products"
  },
  { label: " Campaigns", path: "/campaigns/search",
        children: [
      { label: "Create Campaigns", path: "/campaigns" },
      { label: "Update Campaigns", path: "/campaigns/update" },
    ],
   },
  { label: "Orders", path: "/orders" },
  { label: "Customers", path: "/customers" },
  { label: "Web", path: "/web", disabled: true },
  { label: "In-store", path: "/in-store", disabled: true },
  { label: "Finance", path: "/finance", disabled: true },
  { label: "Warehouse", path: "/warehouse", disabled: true },
  { label: "Configuration", path: "/configuration", disabled: true },
  { label: "Admin", path: "/admin", disabled: true },
  { label: "Developer", path: "/developer", disabled: true },
];

type MenuLayoutProps = {
  children: ReactNode;
};

const MenuLayout: React.FC<MenuLayoutProps> = ({ children }) => {
  const navigate = useNavigate();
  const location = useLocation();

  const [selectedItem, setSelectedItem] = useState<string>("Home");
  const [search, setSearch] = useState<string>("");
  const [expandedItems, setExpandedItems] = useState<Set<string>>(new Set());

  // Sync selectedItem with current URL
  useEffect(() => {
    const flatten = (items: SidebarItem[]): SidebarItem[] =>
      items.flatMap(item => [item, ...(item.children || [])]);
    const current = flatten(sidebarItems).find(item => item.path === location.pathname);
    if (current) {setTimeout(() => setSelectedItem(current.label), 0);}
  }, [location.pathname]);

  // Toggle expansion for collapsible menus
  const toggleExpand = (label: string) => {
    setExpandedItems(prev => {
      const newSet = new Set(prev);
      if (newSet.has(label)) newSet.delete(label);
      else newSet.add(label);
      return newSet;
    });
  };
//Search function
const filterItems = (items: SidebarItem[]): SidebarItem[] => {
  return items.flatMap(item => {
    const filteredChildren = item.children ? filterItems(item.children) : undefined;

    if (
      item.label.toLowerCase().includes(search.toLowerCase()) ||
      (filteredChildren && filteredChildren.length > 0)
    ) {
      return [{ ...item, children: filteredChildren }];
    }

    return []; // return empty array instead of null
  });
};


  const filteredItems = filterItems(sidebarItems);

  // Recursive render function
  const renderItem = (item: SidebarItem, level = 0) => {
  const hasChildren = item.children && item.children.length > 0;
  const isExpanded = expandedItems.has(item.label);
  const isDisabled = item.disabled;

  return (
    <div key={item.label}>
      <div
        className={`p-1 hover:bg-zinc-700 rounded cursor-pointer flex justify-between items-center${
          item.label === selectedItem ? " bg-zinc-700" : ""
        } ${isDisabled ? " text-gray-400" : ""}`}
        style={{ paddingLeft: level * 32 + 8, margin: 1 }}
        onClick={() => {
          if (isDisabled) return;           // gör inget om menyposten är inaktiverad

          setSelectedItem(item.label);
          navigate(item.path);              // NAVIGERA ALLTID till path

          if (hasChildren) {
            toggleExpand(item.label);       // och fäll ut/ihop om den har barn
          }
        }}
      >
        <span>{item.label}</span>
        {hasChildren && <span>{isExpanded ? "▾" : "▸"}</span>}
      </div>

      {hasChildren &&
        isExpanded &&
        item.children!.map((child) => renderItem(child, level + 1))}
    </div>
  );
};


  return (
    <div className="grid grid-cols-[15%_85%] min-h-screen min-w-screen">
      {/* Sidebar */}
      <aside className="bg-black text-white p-4 flex flex-col space-y-4 overflow-auto">
        <div className="text-2xl font-bold mb-10 mt-4 text-center">V/</div>

        {/* Search input */}
        <input
          type="text"
          placeholder="Search..."
          value={search}
          onChange={(e) => setSearch(e.target.value)}
          className="p-2 rounded bg-gray-800 text-white placeholder-gray-400 focus:outline-none"
        />

        {/* Sidebar items */}
        {filteredItems.length > 0 ? (
          filteredItems.map(item => renderItem(item))
        ) : (
          <div className="text-gray-400 p-2">No results found</div>
        )}
      </aside>

      {/* Content area */}
      <main className="flex-1 bg-gray-100 min-h-screen">{children}</main>
    </div>
  );
};

export default MenuLayout;
