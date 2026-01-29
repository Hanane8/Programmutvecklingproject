import React, { useState, useEffect } from "react";
import { useLocation } from "react-router-dom";
import { campaignsService } from "../services/CampaignsService";

const Campaigns: React.FC = () => {
  const location = useLocation();
  const [priceReduction, setPriceReduction] = useState<number>(0);
  const [priceChangePercentage, setPriceChangePercentage] = useState<number>(0);
  const [campaignName, setCampaignName] = useState<string>("");
  const [campaignDescription, setCampaignDescription] = useState<string>("");
  const [campaignCode, setCampaignCode] = useState<string>("");
  const [startDate, setStartDate] = useState<string>(""); 
  const [endDate, setEndDate] = useState<string>("");     


// url parameters
  useEffect(() => {
    const params = new URLSearchParams(location.search);

    const pr = params.get("pred");
    const name = params.get("name");
    const code = params.get("code");
    const desc = params.get("desc");
    const start = params.get("startdate");
    const end = params.get("enddate");
    const id = setTimeout(() => {
      if (pr) {
        const num = Number(pr);
        if (!isNaN(num)) setPriceChangePercentage(-Math.abs(num)); // convert to negative
      }

      if (name) setCampaignName(name);
      if (code) setCampaignCode(code);

      if (desc) {
        const formattedDesc = desc.replace(/-/g, " ");
        setCampaignDescription(formattedDesc);
      }

      if (start) setStartDate(start);
      if (end) setEndDate(end);
    }, 0);

    return () => clearTimeout(id);
  }, [location.search]);

  const handleSubmit = async (e: React.FormEvent) => {
  e.preventDefault();

  try {
    await campaignsService.create({
      campId: 0, 
      campName: campaignName,
      campCode: campaignCode,
      startdate: startDate,
      enddate: endDate,
      campDesc: campaignDescription,
      reducedPrice:
        priceReduction !== 0 ? priceReduction : null,
      reducedPricePercentage:
        priceChangePercentage !== 0 ? priceChangePercentage : null,
    });

    alert(
      `Sucesfully created campaign "${campaignName}" with code "${campaignCode}", price reduction ${priceReduction}, change price percentage ${priceChangePercentage}  and description "${campaignDescription}"`
    );
    setCampaignName("");
    setCampaignCode("");
    setCampaignDescription("");
    setPriceReduction(0);
    setPriceChangePercentage(0);
    setStartDate("");
    setEndDate("");
  } catch (err) {
    console.error(err);
    alert("Failed to create campaign.");
  }
};


  return (
    <div className="flex flex-col h-full w-full">
      <div className="bg-stone-800 p-3 text-white text-xl">Campaigns</div>
      <div className="flex-1 p-4 bg-gray-100">
        <form
          onSubmit={handleSubmit}
          className="flex flex-col space-y-4 max-w-md"
          aria-label="form"
        >
          <div className="flex flex-1 grid grid-cols-1 sm:grid-cols-2 gap-4">
          <div>
            <label className="block text-zinc-950 font-semibold mb-1">
              Campaign Name
            </label>
            <input
              data-testid="campaign-name-input"
              type="text"
              value={campaignName}
              onChange={(e) => setCampaignName(e.target.value)}
              className="w-full p-2 border border-gray-300 rounded"
              placeholder="Enter campaign name"
            />
          </div>
          <div>
            <label className="block text-zinc-950 font-semibold mb-1">
              Campaign Code
            </label>
            <input
              data-testid="campaign-code-input"
              type="text"
              value={campaignCode}
              onChange={(e) => setCampaignCode(e.target.value)}
              className="w-full p-2 border border-gray-300 rounded"
              placeholder="Enter campaign Code"
            />
          </div>
                    <div>
            <label className="block text-zinc-950 font-semibold mb-1">
              Start Date
            </label>
            <input
              data-testid="start-date-input"
              type="date"
              value={startDate}
              onChange={(e) => setStartDate(e.target.value)} 
              className="w-full p-2 border border-gray-300 rounded"
              placeholder="Enter price reduction"
            />

          </div>
                    <div>
            <label className="block text-zinc-950 font-semibold mb-1">
              End Date
            </label>
            <input
              data-testid="end-date-input"
              type="date"
              value={endDate}
              onChange={(e) => setEndDate(e.target.value)} 
              className="w-full p-2 border border-gray-300 rounded"
              placeholder="Enter price reduction"
            />
          </div>
          </div> 
          <div>
            <div>
            <label className="block text-zinc-950 font-semibold mb-1">
              Campaign Description
            </label>
            <input
              data-testid="campaign-desc-input"
              type="text"
              value={campaignDescription}
              onChange={(e) => setCampaignDescription(e.target.value)}
              className="w-full p-2 border border-gray-300 rounded"
              placeholder="Enter campaign description"
            />
          </div>
          <div>
            <label className="block text-zinc-950 font-semibold mb-1">
              Price Change
            </label>
            <input
              data-testid="price-change-input"
              type="number"
              value={priceReduction}
              onChange={(e) => setPriceReduction(Number(e.target.value))}
              className="w-full p-2 border border-gray-300 rounded"
              placeholder="Enter price reduction"
            />
            <p className="text-sm text-gray-600 mt-1">
              Negative values indicate a reduction.
            </p>
          </div>
          <div>
            <label className="block text-zinc-950 font-semibold mb-1">
              Change Price Percentage
            </label>
              <input
                data-testid="price-change-percentage-input"
                type="number"
                step="0.01"
                value={priceChangePercentage}
                onChange={(e) => setPriceChangePercentage(Number(e.target.value))}
                className="w-full p-2 border border-gray-300 rounded"
                placeholder="Enter price percentage"
              />
        </div>
          <button
            type="submit"
            className="bg-stone-800 text-white px-4 py-2 rounded hover:bg-stone-700"
          >
            Submit
          </button>
          </div>
        </form>
      </div>
    </div>
  );
};

export default Campaigns;
