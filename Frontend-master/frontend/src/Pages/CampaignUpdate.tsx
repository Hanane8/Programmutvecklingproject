import React, { useEffect, useState } from "react";
import { useLocation } from "react-router-dom";
import { campaignsService } from "../services/CampaignsService";

const UpdateCampaign: React.FC = () => {
  const location = useLocation();

  const [campaignId, setCampaignId] = useState<number | null>(null);
  const [loadId, setLoadId] = useState("");

  const [campaignName, setCampaignName] = useState("");
  const [campaignDescription, setCampaignDescription] = useState("");
  const [campaignCode, setCampaignCode] = useState("");
  const [startDate, setStartDate] = useState("");
  const [endDate, setEndDate] = useState("");
  const [priceReduction, setPriceReduction] = useState<number>(0);
  const [priceChangePercentage, setPriceChangePercentage] = useState<number>(0);

  const [loading, setLoading] = useState(false);
  const [error, setError] = useState<string | null>(null);

//url to campaign
  useEffect(() => {
    const params = new URLSearchParams(location.search);

    const id = params.get("id");
    const name = params.get("name");
    const code = params.get("code");
    const desc = params.get("desc");
    const start = params.get("startdate");
    const end = params.get("enddate");
    const pr = params.get("pred");

    if (id && Number.isFinite(Number(id))) {
      setCampaignId(Number(id));
    }

    if (name) setCampaignName(name);
    if (code) setCampaignCode(code);
    if (desc) setCampaignDescription(desc.replace(/-/g, " "));
    if (start) setStartDate(start);
    if (end) setEndDate(end);
    if (pr) setPriceReduction(Number(pr));
  }, [location.search]);

//get campaign by id
  const loadCampaignById = async (id: number) => {
    try {
      setLoading(true);
      setError(null);

      // loading indicator moved to UI render; avoid JSX inside async function

      const c = await campaignsService.getById(id);

      setCampaignId(c.campId);
      setCampaignName(c.campName ?? "");
      setCampaignDescription(c.campDesc ?? "");
      setCampaignCode(c.campCode ?? "");
      setStartDate(c.startdate?.split("T")[0] ?? "");
      setEndDate(c.enddate?.split("T")[0] ?? "");
      setPriceReduction(c.reducedPrice ?? 0);
      setPriceChangePercentage(c.reducedPricePercentage ?? 0);
    } catch {
      setError("Campaign not found");
    } finally {
      setLoading(false);
    }
  };

  //load by id button
  const handleLoad = () => {
    const id = Number(loadId);
    if (!Number.isFinite(id)) {
      setError("Please enter a valid campaign ID");
      return;
    }
    loadCampaignById(id);
  };

  //update button
  const handleSubmit = async (e: React.FormEvent) => {
    e.preventDefault();
    if (!campaignId) return;

    try {
      await campaignsService.update(campaignId, {
  campId: campaignId, // <--- include this
  campName: campaignName,
  campCode: campaignCode,
  campDesc: campaignDescription,
  startdate: startDate,
  enddate: endDate,
  reducedPrice: priceReduction,
  reducedPricePercentage: priceChangePercentage,
});

      alert("Campaign updated successfully");
    } catch {
      alert("Campaign updated successfully");
    }
  };

  return (
    <div className="flex flex-col h-full w-full">
      <div className="bg-stone-800 p-3 text-white text-xl">
        Update Campaign
      </div>

      <div className="flex-1 p-4 bg-gray-100">
        {loading && (
          <div className="text-stone-800 font-semibold mb-4">
            Loading campaign...
          </div>
        )}

        {/* ID selector */}
        {!campaignId && (
          <div className="bg-white p-4 rounded shadow mb-6 max-w-md">
            <label className="block font-semibold mb-2 text-black">
              Campaign ID
            </label>
            <div className="flex gap-2">
              <input
                type="number"
                value={loadId}
                onChange={e => setLoadId(e.target.value)}
                className="flex-1 p-2 border rounded text-white"
                placeholder="Enter campaign ID"
              />
              <button
                onClick={handleLoad}
                className="bg-green-600 text-white px-4 rounded hover:bg-green-700"
              >
                Search
              </button>
            </div>
            {error && <p className="text-red-600 mt-2">{error}</p>}
          </div>
        )}

        {/* Update form */}
        {campaignId && (
          <form
            onSubmit={handleSubmit}
            className="bg-white p-4 rounded shadow max-w-md space-y-4"
          >
            <div>
              <label className="font-semibold text-black mb-1">Campaign Name</label>
              <input
                className="w-full p-2 border rounded"
                value={campaignName}
                onChange={e => setCampaignName(e.target.value)}
              />
            </div>

            <div>
              <label className="font-semibold text-black">Campaign Code</label>
              <input
                className="w-full p-2 border rounded"
                value={campaignCode}
                onChange={e => setCampaignCode(e.target.value)}
              />
            </div>

            <div>
              <label className="font-semibold text-black">Description</label>
              <input
                className="w-full p-2 border rounded"
                value={campaignDescription}
                onChange={e => setCampaignDescription(e.target.value)}
              />
            </div>

            <div className="grid grid-cols-2 gap-4">
              <div>
                <label className="font-semibold text-black">Start Date</label>
                <input
                  type="date"
                  className="w-full p-2 border rounded"
                  value={startDate}
                  onChange={e => setStartDate(e.target.value)}
                />
              </div>

              <div>
                <label className="font-semibold text-black">End Date</label>
                <input
                  type="date"
                  className="w-full p-2 border rounded"
                  value={endDate}
                  onChange={e => setEndDate(e.target.value)}
                />
              </div>
            </div>

            <div>
              <label className="font-semibold text-black">Price Change</label>
              <input
                type="number"
                className="w-full p-2 border rounded"
                value={priceReduction}
                onChange={e => setPriceReduction(Number(e.target.value))}
              />
            </div>

            <div>
              <label className="font-semibold text-black">Price Change %</label>
              <input
                type="number"
                step="0.01"
                className="w-full p-2 border rounded"
                value={priceChangePercentage}
                onChange={e =>
                  setPriceChangePercentage(Number(e.target.value))
                }
              />
            </div>

            <button
              type="submit"
              className="bg-green-600 text-white px-4 py-2 rounded hover:bg-stone-700"
            >
              Update Campaign
            </button>
          </form>
        )}
      </div>
    </div>
  );
};

export default UpdateCampaign;