import React, { useEffect, useState } from "react";
import { useNavigate } from "react-router-dom";
import { predictorService } from "../services/PredictorService";

const Home: React.FC = () => {
  const Navigate = useNavigate();
  const [tomorrowSales, setTomorrowSales] = useState<number | null>(null);
  const [weeklySales, setWeeklySales] = useState<number | null>(null);
  const [tomorrowDateLabel, setTomorrowDateLabel] = useState<string>("");
  const [loading, setLoading] = useState(true);

  useEffect(() => {
    const fetchSalesData = async () => {
      setLoading(true);
      try {
        const tomorrow = new Date();
        tomorrow.setDate(tomorrow.getDate() + 1);
        setTomorrowDateLabel(tomorrow.toLocaleDateString(undefined, { month: 'short', day: 'numeric' }));

        const [tomorrowData, weeklyTotal] = await Promise.all([
          predictorService.getPrediction(tomorrow), 
          predictorService.getWeeklyTotal()
        ]);

        setTomorrowSales(tomorrowData?.predicted_value ?? 0);
        setWeeklySales(weeklyTotal);
      } catch (error) {
        console.error("Error loading predictions:", error);
      } finally {
        setLoading(false);
      }
    };
    fetchSalesData();
  }, []);

  const formatNOK = (val: number | null) => 
    val !== null ? `${Math.round(val).toLocaleString('fr-FR')} NOK` : "---";

  return (
    <div className="flex flex-col h-screen w-full bg-[#f8f9fa]">
      <div className="bg-[#1a1a1a] p-2 px-6 text-gray-400 text-sm">Home</div>
      <div className="bg-[#1a1a1a] p-4 px-6 text-white text-3xl font-bold border-b border-gray-700">
        Welcome <span className="pb-1">User1!</span>
      </div>

      <div className="flex-1 grid grid-cols-2 gap-6 p-8">
        
        {/* Campaigns*/}
        <div 
          onClick={() => Navigate("/Campaigns")}
          className="bg-white rounded-xl shadow-sm border border-gray-200 p-12 flex flex-col items-center justify-center cursor-pointer hover:shadow-md transition-all group">
          <h2 className="text-4xl font-black text-slate-900 font-semibold">Campaigns</h2>
        </div>

        {/* Orders*/}
        <div 
          onClick={() => Navigate("/Orders")}
          className="bg-white rounded-xl shadow-sm border border-gray-200 p-12 flex flex-col items-center justify-center cursor-pointer hover:shadow-md transition-all group">
          <h2 className="text-4xl font-black text-slate-900 font-semibold">Orders</h2>
        </div>

        {/* Tomorrow Prediction */}
        <div className="bg-white rounded-xl shadow-sm border border-gray-200 p-12 flex flex-col items-center justify-center text-center">
          <p className="text-gray-950 text-xl font-semibold mb-6">Expected Sales Tomorrow ({tomorrowDateLabel})</p>
          <div className="flex items-center gap-4">
            <h2 className="text-5xl font-black text-gray-900">
              {loading ? "Loading..." : formatNOK(tomorrowSales)}
            </h2>
          </div>
        </div>

        {/* Weekly Prediction */}
        <div className="bg-white rounded-xl shadow-sm border border-gray-200 p-12 flex flex-col items-center justify-center text-center">
          <p className="text-gray-950 text-xl mb-6 font-semibold">Expected Sales This Week</p>
          <h2 className="text-5xl font-black text-gray-900">
            {loading ? "Loading..." : formatNOK(weeklySales)}
          </h2>
        </div>
      </div>
    </div>
  );
};

export default Home;