import { useEffect, useState, useCallback } from 'react';
import { customerService } from '../services/CustomersService';
import type { Customer } from '../Types/Customer';

export default function CustomersPage() {
  const [customers, setCustomers] = useState<Customer[]>([]);
  const [error, setError] = useState<string | null>(null);
  const [currentPage, setCurrentPage] = useState(0);
  const [searchText, setSearchText] = useState('');
  const [searchAttribute, setSearchAttribute] = useState('CustId');
  const [hasMore, setHasMore] = useState(true);
  const [validationError, setValidationError] = useState<string | null>(null);
  const [editingCustomers, setEditingCustomers] = useState<{ [key: number]: Customer }>({});

  // State to track the actual search query being used
  const [activeSearchText, setActiveSearchText] = useState('');
  const [activeSearchAttribute, setActiveSearchAttribute] = useState('CustId');

  const fetchCustomers = useCallback(async () => {
    try {
      setError(null);
      const data = await customerService.searchAndChunk({
        attribute: activeSearchAttribute,
        searchText: activeSearchText,
        page: currentPage,
      });
      setHasMore(data.length > 50);
      setCustomers(data.slice(0, 50));
      setEditingCustomers({});
    } catch (err) {
      setCustomers([]);
      console.error('Error fetching customers:', err);
    }
  }, [activeSearchAttribute, activeSearchText, currentPage]);

  useEffect(() => {
    const id = setTimeout(() => {
      void fetchCustomers();
    }, 0);

    return () => clearTimeout(id);
  }, [fetchCustomers]);

  const handleDelete = async (id: number) => {
    if (!confirm('Are you sure you want to delete this customer?')) return;

    try {
      await customerService.delete(id);
      await fetchCustomers();
    } catch (err) {
      alert('Failed to delete customer: ' + (err instanceof Error ? err.message : 'Unknown error'));
    }
  };

  const handleUpdate = async (customer: Customer) => {
    try {
      await customerService.update(customer);
      const updatedEditingCustomers = { ...editingCustomers };
      delete updatedEditingCustomers[customer.custId];
      setEditingCustomers(updatedEditingCustomers);
      setCustomers(prev => 
        prev.map(c => c.custId === customer.custId ? customer : c)
      );
    } catch (err) {
      alert('Failed to update customer: ' + (err instanceof Error ? err.message : 'Unknown error'));
    }
  };

  const handleFieldChange = (custId: number, field: keyof Customer, value: string) => {
    setEditingCustomers(prev => ({
      ...prev,
      [custId]: {
        ...(prev[custId] || customers.find(c => c.custId === custId)!),
        [field]: value
      }
    }));
  };

  const getCustomerData = (customer: Customer): Customer => {
    return editingCustomers[customer.custId] || customer;
  };

  const hasChanges = (customer: Customer): boolean => {
    const edited = editingCustomers[customer.custId];
    if (!edited) return false;
    
    return (
      edited.custDesc1 !== customer.custDesc1 ||
      edited.custDesc2 !== customer.custDesc2 ||
      edited.invAdress !== customer.invAdress ||
      edited.invZipcode !== customer.invZipcode ||
      edited.invCity !== customer.invCity
    );
  };

  const validateSearchInput = (attribute: string, text: string): string | null => {
    if (!text.trim()) return null;
    
    const numericFields = ['CustId', 'inv_zipcode'];
    const textFields = ['cust_desc1', 'cust_desc2', 'inv_city', 'inv_adress'];
    
    if (numericFields.includes(attribute)) {
      if (!/^\d+$/.test(text.trim())) {
        return 'This field only accepts numbers';
      }
    }
    
    if (textFields.includes(attribute)) {
      if (/\d/.test(text)) {
        return 'This field should not contain numbers';
      }
    }
    
    return null;
  };

  const handleSearchTextChange = (value: string) => {
    setSearchText(value);
    const error = validateSearchInput(searchAttribute, value);
    setValidationError(error);
  };

  const handleSearchAttributeChange = (value: string) => {
    setSearchAttribute(value);
    const error = validateSearchInput(value, searchText);
    setValidationError(error);
  };

  const handleSearch = (e: React.FormEvent) => {
    e.preventDefault();
    
    const error = validateSearchInput(searchAttribute, searchText);
    if (error) {
      setValidationError(error);
      return;
    }
    
    setValidationError(null);
    
    // Update the active search parameters which will trigger the fetch
    setActiveSearchText(searchText);
    setActiveSearchAttribute(searchAttribute);
    setCurrentPage(0);
  };

  const handlePageChange = (newPage: number) => {
    if (newPage >= 0) {
      setCurrentPage(newPage);
    }
  };

  const handleClearSearch = () => {
    setSearchText('');
    setValidationError(null);
    setActiveSearchText('');
    setCurrentPage(0);
  };

  if (error) {
    return (
      <div className="flex justify-center items-center min-h-screen">
        <div className="text-xl text-red-600">Error: {error}</div>
      </div>
    );
  }

  return (
    <div className="flex flex-col h-screen w-full overflow-hidden">
      
      {/* FIXED HEADER */}
      <div className="bg-stone-800 p-3 text-white text-xl">Customers</div>
      
      {/* MAIN CONTENT AREA */}
      <div className="flex-1 flex flex-col container mx-auto px-6 pt-6 pb-4 overflow-hidden">
        
        {/* STATIC TOP SECTION, Search Form */}
        <div className="mb-6 flex-shrink-0">
          <form onSubmit={handleSearch} className="bg-white p-4 rounded-lg shadow">
            <div className="flex gap-4 items-end">
              {/* Search By Select */}
              <div className="flex-1">
                <label htmlFor="searchAttribute" className="block text-sm font-medium mb-2 text-black">
                  Search By
                </label>
                <select
                  id="searchAttribute"
                  value={searchAttribute}
                  onChange={(e) => handleSearchAttributeChange(e.target.value)}
                  className="w-full border border-gray-300 rounded px-3 py-2 text-white"
                >
                  <option value="CustId">ID</option>
                  <option value="cust_desc2">Firstname</option>
                  <option value="cust_desc1">Lastname</option>
                  <option value="inv_city">City</option>
                  <option value="inv_zipcode">Zipcode</option>
                  <option value="inv_adress">Address</option>
                </select>
              </div>
              
              {/* Search Text Input */}
              <div className="flex-1">
                <div className="flex justify-between items-center mb-2">
                  <label htmlFor="searchText" className="text-sm font-medium text-black">
                    Search Text
                  </label>
                  {validationError && (
                    <p className="text-red-500 text-sm mr-16">{validationError}</p>
                  )}
                </div>
                <input
                  id="searchText"
                  type="text"
                  value={searchText}
                  onChange={(e) => handleSearchTextChange(e.target.value)}
                  placeholder="Enter search term..."
                  className={`w-full border rounded px-3 py-2 ${
                    validationError ? 'border-red-500' : 'border-gray-300'
                  }`}
                />
              </div>
              
              {/* Search/Clear Buttons */}
              <button
                type="submit"
                disabled={!!validationError}
                className="px-6 py-2 bg-green-600 text-white rounded hover:bg-green-700 disabled:opacity-50 disabled:cursor-not-allowed disabled:hover:bg-green-600"
              >
                Search
              </button>
              <button
                type="button"
                onClick={handleClearSearch}
                disabled={activeSearchText == ""}
                className="px-6 py-2 bg-gray-600 text-white rounded hover:bg-gray-700 disabled:opacity-50 disabled:cursor-not-allowed disabled:hover:bg-gray-600"
              >
                Clear
              </button>
            </div>
          </form>
        </div>         

        {customers.length === 0 ? (
          <div className="text-center py-8 text-gray-500 text-black flex-shrink-0">
            No customers found
          </div>
        ) : (
          <div className="flex-1 flex flex-col overflow-hidden">
            {/* Table */}
            <div className="flex-1 overflow-auto border-t border-gray-300">
              <table className="min-w-full bg-white table-fixed">
                <colgroup>
                  <col style={{ width: '12%' }} />
                  <col style={{ width: '8%' }} />
                  <col style={{ width: '16%' }} />
                  <col style={{ width: '24%' }} />
                  <col style={{ width: '7%' }} />
                  <col style={{ width: '14%' }} />
                  <col style={{ width: '12%' }} />
                </colgroup>
                <thead className="bg-gray-100 sticky top-0">
                  <tr>
                    <th className="border-r border-l border-b border-gray-300 px-4 py-1 text-left text-sm font-semibold text-black">
                      Customer ID
                    </th>
                    <th className="border-r border-l border-b border-gray-300 px-4 py-1 text-left text-sm font-semibold text-black">
                      Firstname
                    </th>
                    <th className="border-r border-l border-b border-gray-300 px-4 py-1 text-left text-sm font-semibold text-black">
                      Lastname
                    </th>
                    <th className="border-r border-l border-b border-gray-300 px-4 py-1 text-left text-sm font-semibold text-black">
                      Address
                    </th>
                    <th className="border-r border-l border-b border-gray-300 px-4 py-1 text-left text-sm font-semibold text-black">
                      Zipcode
                    </th>
                    <th className="border-r border-l border-b border-gray-300 px-4 py-1 text-left text-sm font-semibold text-black">
                      City
                    </th>
                    <th className="border-r border-l border-b border-gray-300 px-4 py-1 text-center text-sm font-semibold text-black">
                      Actions
                    </th>
                  </tr>
                </thead>
                <tbody>
                  {customers.map((customer) => {
                    const currentData = getCustomerData(customer);
                    const isModified = hasChanges(customer);
                    return (
                      <tr key={customer.custId}>
                        <td className="border border-gray-300 px-4 text-sm text-black">
                          {customer.custId}
                        </td>
                        <td className="border border-gray-300 px-2 text-sm text-black">
                          <input
                            type="text"
                            value={currentData.custDesc2 || ''}
                            onChange={(e) => handleFieldChange(customer.custId, 'custDesc2', e.target.value)}
                            className="w-full px-2 py-0 rounded focus:outline-none focus:border-blue-500 bg-white"
                          />
                        </td>
                        <td className="border border-gray-300 px-2 text-sm text-black">
                          <input
                            type="text"
                            value={currentData.custDesc1 || ''}
                            onChange={(e) => handleFieldChange(customer.custId, 'custDesc1', e.target.value)}
                            className="w-full px-2 py-1 bg-white rounded focus:outline-none focus:border-blue-500"
                          />
                        </td>
                        <td className="border border-gray-300 px-2 text-sm text-black">
                          <input
                            type="text"
                            value={currentData.invAdress || ''}
                            onChange={(e) => handleFieldChange(customer.custId, 'invAdress', e.target.value)}
                            className="w-full px-2 py-1 bg-white rounded focus:outline-none focus:border-blue-500"
                          />
                        </td>
                        <td className="border border-gray-300 px-2 text-sm text-black">
                          <input
                            type="text"
                            value={currentData.invZipcode || ''}
                            onChange={(e) => handleFieldChange(customer.custId, 'invZipcode', e.target.value)}
                            className="w-full px-2 py-1 bg-white rounded focus:outline-none focus:border-blue-500"
                          />
                        </td>
                        <td className="border border-gray-300 px-2 text-sm text-black">
                          <input
                            type="text"
                            value={currentData.invCity || ''}
                            onChange={(e) => handleFieldChange(customer.custId, 'invCity', e.target.value)}
                            className="w-full px-2 py-1 bg-white rounded focus:outline-none focus:border-blue-500"
                          />
                        </td>
                        <td className="border border-gray-300 px-4 text-sm text-center">
                          <div className="flex gap-2 justify-center">
                            <button
                              onClick={() => handleUpdate(currentData)}
                              disabled={!isModified}
                              className="bg-blue-600 text-white px-1.5 rounded-[3px] disabled:bg-blue-200 hover:enabled:bg-blue-800"
                            >
                              Update
                            </button>
                            <button
                              onClick={() => handleDelete(customer.custId)}
                              className="bg-red-600 text-white hover:bg-red-800 px-1.5 rounded-[3px]"
                            >
                              Delete
                            </button>
                          </div>
                        </td>
                      </tr>
                    );
                  })}
                </tbody>
              </table>
            </div>

            {/* Pagination Controls */}
            <div className="mt-4 flex justify-center w-full relative flex-shrink-0">
              {/* Left-aligned text */}
              <div className="text-sm text-gray-600 absolute left-0">
                Page {currentPage + 1} {customers.length > 0 && `(${customers.length} results)`}
              </div>

              {/* Centered buttons */}
              <div className="flex gap-2">
                <button
                  onClick={() => handlePageChange(currentPage - 1)}
                  disabled={currentPage === 0}
                  className="px-4 py-2 text-black border border-gray-300 rounded hover:bg-gray-300 disabled:opacity-50 disabled:cursor-not-allowed disabled:hover:bg-white"
                >
                  Previous
                </button>
                <span className="px-4 py-2 border border-gray-300 rounded bg-blue-600 text-white">
                  {currentPage + 1}
                </span>
                <button
                  onClick={() => handlePageChange(currentPage + 1)}
                  disabled={!hasMore || customers.length === 0}
                  className="px-4 py-2 text-black border border-gray-300 rounded hover:bg-gray-300 disabled:opacity-50 disabled:cursor-not-allowed disabled:hover:bg-white"
                >
                  Next
                </button>
              </div>
            </div>
          </div>
        )}
      </div>
    </div>
  );
}