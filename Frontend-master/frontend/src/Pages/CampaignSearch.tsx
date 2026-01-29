import { useEffect, useState } from "react";
import { campaignsService } from "../services/CampaignsService";
import type { Campaign } from "../Types/Campaign";

const PAGE_SIZE = 50;
type SearchField = "id" | "name" | "code" | "startdate" | "enddate";

export default function CampaignSearch() {
  const [campaigns, setCampaigns] = useState<Campaign[]>([]);
  const [page, setPage] = useState(0);
  const [hasMore, setHasMore] = useState(true);
  const [searchInput, setSearchInput] = useState("");
  const [searchField, setSearchField] = useState<SearchField>("id");
  const [isSearchMode, setIsSearchMode] = useState(false);

  useEffect(() => {
    if (isSearchMode) return;
    let cancelled = false;
    const loadPage = async () => {
      try {
        const data = await campaignsService.getPaged(page, PAGE_SIZE);
        if (!cancelled) {
          setCampaigns(data);
          setHasMore(data.length === PAGE_SIZE);
        }
      } catch {
        setCampaigns([]);
        setHasMore(false);
      }
    };
    loadPage();
    return () => { cancelled = true; };
  }, [page, isSearchMode]);

  const searchCampaigns = async () => {
    const term = searchInput.trim().toLowerCase();
    if (!term) {
      setCampaigns([]);
      setIsSearchMode(true);
      return;
    }
    try {
      const all = await campaignsService.getAll();
      const filtered = all.filter((c) => {
        switch (searchField) {
          case "id": return Number(term) === c.campId;
          case "name": return c.campName?.toLowerCase().includes(term);
          case "code": return c.campCode?.toLowerCase().includes(term);
          case "startdate": return c.startdate?.startsWith(term);
          case "enddate": return c.enddate?.startsWith(term);
          default: return false;
        }
      });
      setCampaigns(filtered);
      setIsSearchMode(true);
    } catch {
      setCampaigns([]);
      setIsSearchMode(true);
    }
  };

  return (
    <div className="flex flex-col h-screen w-full overflow-hidden text-black bg-gray-50">
      <div className="bg-stone-800 p-3 text-white text-xl">Search Campaigns</div>

      <div className="flex-1 flex flex-col container mx-auto px-6 pt-6 pb-4 overflow-hidden">
        <div className="mb-6 flex-shrink-0">
          <form onSubmit={(e) => { e.preventDefault(); searchCampaigns(); }} className="bg-white p-4 rounded-lg shadow w-full">
            <div className="flex gap-4 items-end">
              <div className="w-48 flex-1">
                <label className="block text-sm font-medium mb-2">Search By</label>
                <select value={searchField} onChange={(e) => setSearchField(e.target.value as SearchField)} className="w-full border border-gray-300 rounded px-3 py-2 text-white">
                  <option value="id">ID</option>
                  <option value="name">Name</option>
                  <option value="code">Code</option>
                  <option value="startdate">Start Date</option>
                  <option value="enddate">End Date</option>
                </select>
              </div>
              <div className="flex-1">
                <label className="block text-sm font-medium mb-2">Search Text</label>
                <input value={searchInput} onChange={(e) => setSearchInput(e.target.value)} className="w-full border border-gray-300 rounded px-3 py-2 text-white" placeholder="Enter search term..." />
              </div>
              <button className="bg-green-600 text-white px-6 py-2 rounded hover:bg-green-700">Search</button>
              <button type="button" disabled={!isSearchMode} onClick={() => { setIsSearchMode(false); setCampaigns([]); setPage(0); setSearchInput(""); }} className="bg-gray-600 hover:bg-gray-700 text-white px-6 py-2 rounded disabled:opacity-50">Clear</button>
            </div>
          </form>
        </div>

        { campaigns.length === 0 && <div className="text-center py-8 text-gray-500 text-black flex-shrink-0">No campaigns found</div>}
        {campaigns.length > 0 && (
          <div className="flex-1 flex flex-col overflow-hidden bg-white rounded-lg shadow">
            <div className="flex-1 overflow-auto">
              <table className="min-w-full">
              <thead className="bg-gray-100 sticky top-0 z-10">
                <tr>
                  <th className="border-r border-l border-b border-gray-300 px-4 py-1 text-left text-sm font-semibold text-black">ID</th>
                  <th className="border-r border-l border-b border-gray-300 px-4 py-1 text-left text-sm font-semibold text-black">Name</th>
                  <th className="border-r border-l border-b border-gray-300 px-4 py-1 text-left text-sm font-semibold text-black">Code</th>
                  <th className="border-r border-l border-b border-gray-300 px-4 py-1 text-left text-sm font-semibold text-black">Start</th>
                  <th className="border-r border-l border-b border-gray-300 px-4 py-1 text-left text-sm font-semibold text-black">End</th>
                  <th className="border-r border-l border-b border-gray-300 px-4 py-1 text-left text-sm font-semibold text-black">Description</th>
                </tr>
              </thead>
                <tbody className="divide-y divide-gray-200">
                  {campaigns.map((c) => (
                    <tr key={c.campId} className="hover:bg-blue-50 transition-colors">
                      <td className="border border-gray-300 px-2 py-1 text-sm text-black">{c.campId}</td>
                      <td className="border border-gray-300 px-2 py-1 text-sm text-black">{c.campName}</td>
                      <td className="border border-gray-300 px-2 py-1 text-sm text-black">{c.campCode}</td>
                      <td className="border border-gray-300 px-2 py-1 text-sm text-black">{c.startdate?.split("T")[0]}</td>
                      <td className="border border-gray-300 px-2 py-1 text-sm text-black">{c.enddate?.split("T")[0]}</td>
                      <td className="border border-gray-300 px-2 py-1 text-sm text-black">{c.campDesc}</td>
                    </tr>
                  ))}
                </tbody>
              </table>
            </div>
            
            
        </div>
        )}
        {!isSearchMode && campaigns.length > 0 && (
            /* Pagination Controls */
            <div className="mt-4 flex justify-center w-full relative flex-shrink-0">
            {/* Left-aligned text */}
            <div className="text-sm text-gray-600 absolute left-0 flex items-center h-full">
            Page {page + 1}
            </div>

            {/* Centered buttons */}
            <div className="flex gap-2">
              <button
                onClick={() => setPage((p) => p - 1)}
                disabled={page === 0}
                className="px-4 py-2 text-black border border-gray-300 rounded hover:bg-gray-300 disabled:opacity-50 disabled:cursor-not-allowed disabled:hover:bg-white"
              >
              Previous
              </button>

            {/* Current Page Indicator */}
            <span className="px-4 py-2 border border-gray-300 rounded bg-blue-600 text-white font-medium">
              {page + 1}
            </span>

            <button
              onClick={() => setPage((p) => p + 1)}
              disabled={!hasMore}
              className="px-4 py-2 text-black border border-gray-300 rounded hover:bg-gray-300 disabled:opacity-50 disabled:cursor-not-allowed disabled:hover:bg-white"
            >
             Next
            </button>
          </div>
        </div>
        )}
      </div>
    </div>
  );
}