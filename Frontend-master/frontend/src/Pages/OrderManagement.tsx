import { useEffect, useState } from 'react';
import { ordersService } from '../services/OrdersService';
import type { Order } from '../Types/Order';
import React from 'react';

const PAGE_SIZE = 50;

export default function OrderManagement() {
  const [orders, setOrders] = useState<Order[]>([]);
  const [expanded, setExpanded] = useState<number | null>(null);
  const [page, setPage] = useState(0);
  const [hasMore, setHasMore] = useState(true);
  const [orderIdInput, setOrderIdInput] = useState('');
  const [isSearchMode, setIsSearchMode] = useState(false);

  useEffect(() => {
    if (isSearchMode) return;

    let cancelled = false;

    const loadPage = async () => {
      const data = await ordersService.getPaged(page, PAGE_SIZE);
      if (!cancelled) {
        setOrders(data);
        setHasMore(data.length === PAGE_SIZE);
      }
    };

    loadPage();

    return () => {
      cancelled = true;
    };
  }, [page, isSearchMode]);

  const searchOrder = async () => {
    const id = Number(orderIdInput);
    if (!Number.isFinite(id)) {
      setOrders([]);
      setIsSearchMode(true);
      return;
    }
    try {
      const order = await ordersService.getByOutorder(id);
      setOrders([order]);
    } catch {
      setOrders([]);
    }

    setIsSearchMode(true);
  };

  const toggleExpand = async (outorder: number) => {
    if (expanded === outorder) {
      setExpanded(null);
      return;
    }

    setExpanded(outorder);

    const order = orders.find(o => o.outorder === outorder);
    if (order && order.rows.length === 0) {
      const rows = await ordersService.getRows(outorder);
      setOrders(prev =>
        prev.map(o => (o.outorder === outorder ? { ...o, rows } : o))
      );
    }
  };

  return (
    <div className="flex flex-col h-screen w-full overflow-hidden text-black">
      <div className="bg-stone-800 p-3 text-white text-xl">Orders</div>
      <div className="flex-1 flex flex-col container mx-auto px-6 pt-6 pb-4 overflow-hidden">

        {/* Search form - stays fixed at top */}
        <div className="mb-6 flex-shrink-0">
          <form
            onSubmit={e => {
              e.preventDefault();
              searchOrder();
            }}
            className="bg-white p-4 rounded-lg shadow w-full"
          >
            <div className="flex gap-4 items-end">
              <div className="flex-1">
                <label className="block text-sm font-medium mb-2 text-black">
                  Search By
                </label>
                <select
                  className="w-full border border-gray-300 rounded px-3 py-2 text-white"
                >
                  <option value="OrderId">ID</option>
                </select>
              </div>
              
              <div className="flex-1">
                <label className="block text-sm font-medium mb-2 text-black">
                  Search Text
                </label>
                <input
                  value={orderIdInput}
                  onChange={e => setOrderIdInput(e.target.value)}
                  placeholder="Enter search term..."
                  className="w-full border border-gray-300 rounded px-3 py-2 text-white"
                />
              </div>
              
              <button className="bg-green-600 text-white px-6 py-2 rounded hover:bg-green-700">
                Search
              </button>

              <button
                type="button"
                disabled={!isSearchMode}
                onClick={() => {
                  setIsSearchMode(false);
                  setOrders([]);
                  setPage(0);
                  setOrderIdInput("");
                }}
                className="bg-gray-600 hover:bg-gray-700 text-white px-6 py-2 rounded disabled:opacity-50 disabled:cursor-not-allowed disabled:hover:bg-gray-600"
              >
                Clear
              </button>
            </div>
          </form>
        </div>

        { orders.length === 0 && <div className="text-center py-8 text-gray-500 text-black flex-shrink-0">No orders found</div>}


        {/* Scrollable table container */}
        {orders.length > 0 && (
          <div className="flex-1 flex flex-col overflow-hidden">
            <div className="flex-1 overflow-auto border-t border-gray-300">
              <table className="min-w-full bg-white text-black">
                <thead className="bg-gray-100 sticky top-0">
                  <tr>
                    <th className="border-r border-l border-b border-gray-300 px-2 py-1 text-left text-sm font-semibold text-black">Order</th>
                    <th className="border-r border-l border-b border-gray-300 px-2 py-1 text-left text-sm font-semibold text-black">Customer</th>
                    <th className="border-r border-l border-b border-gray-300 px-2 py-1 text-left text-sm font-semibold text-black">Date</th>
                    <th className="border-r border-l border-b border-gray-300 px-2 py-1 text-left text-sm font-semibold text-black">Total</th>
                  </tr>
                </thead>

                <tbody>
                  {orders.map(o => (
                    <React.Fragment key={o.outorder}>
                      <tr
                        onClick={() => toggleExpand(o.outorder)}
                        className="cursor-pointer hover:bg-gray-50"
                      >
                        <td className="border px-4 py-1 text-sm">{o.outorder}</td>
                        <td className="border px-4 py-1 text-sm">{o.cust_id}</td>
                        <td className="border px-4 py-1 text-sm">{o.orderdate.split('T')[0]}</td>
                        <td className="border px-4 py-1 text-sm">{o.tot_value}</td>
                      </tr>

                      {expanded === o.outorder && (
                        <tr>
                          <td colSpan={4} className="bg-gray-50 p-3">
                            <table className="w-full border border-gray-300 text-black table-fixed">
                              <thead className="bg-gray-100">
                                <tr>
                                  <th className="border px-2 py-1 text-sm text-left font-semibold">Row</th>
                                  <th className="border px-2 py-1 text-sm text-left font-semibold">Article</th>
                                  <th className="border px-2 py-1 text-sm text-left font-semibold">Qty</th>
                                  <th className="border px-2 py-1 text-sm text-left font-semibold">Price</th>
                                </tr>
                              </thead>
                              <tbody>
                                {o.rows.map(r => (
                                  <tr key={r.outorderrow}>
                                    <td className="border px-2 py-1 text-sm">{r.outorderrow}</td>
                                    <td className="border px-2 py-1 text-sm">{r.art_id}</td>
                                    <td className="border px-2 py-1 text-sm">{r.qty}</td>
                                    <td className="border px-2 py-1 text-sm">{r.price_incvat}</td>
                                  </tr>
                                ))}
                              </tbody>
                            </table>
                          </td>
                        </tr>
                      )}
                    </React.Fragment>
                  ))}
                </tbody>
              </table>
            </div>

            {/* Pagination - stays fixed at bottom */}
            {!isSearchMode && (
              <div className="mt-4 flex justify-center w-full relative">
              <div className="text-sm text-gray-600 absolute left-0">
                Page {page + 1} (50 results)
              </div>
              <div className="flex gap-2">
                <button
                  disabled={page === 0}
                  onClick={() => setPage(p => p - 1)}
                  className="px-4 py-2 text-black border border-gray-300 rounded hover:bg-gray-300 disabled:opacity-50 disabled:cursor-not-allowed disabled:hover:bg-white"
                >
                  Previous
                </button>

                <span className="px-4 py-2 border border-gray-300 rounded bg-blue-600 text-white">
                  {page + 1}</span>

                <button
                  disabled={!hasMore}
                  onClick={() => setPage(p => p + 1)}
                  className="px-4 py-2 text-black border border-gray-300 rounded hover:bg-gray-300 disabled:opacity-50 disabled:cursor-not-allowed disabled:hover:bg-white"
                >
                  Next
                </button>
                </div>
              </div>
            )}
          </div>
        )}
      </div>
    </div>
  );
}