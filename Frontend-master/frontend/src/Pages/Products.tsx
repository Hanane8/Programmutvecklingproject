import { useEffect, useState, useCallback } from 'react';
import { productService } from '../services/ProductsService';
import type { Product } from '../Types/Product';

export default function ProductsPage() {
  const [products, setProducts] = useState<Product[]>([]);
  const [error, setError] = useState<string | null>(null);
  const [currentPage, setCurrentPage] = useState(0);
  const [searchText, setSearchText] = useState('');
  const [searchAttribute, setSearchAttribute] = useState('prod_id');
  const [hasMore, setHasMore] = useState(true);
  const [validationError, setValidationError] = useState<string | null>(null);
  const [editingProducts, setEditingProducts] = useState<{ [key: number]: Product }>({});

  // State to track the actual search query being used
  const [activeSearchText, setActiveSearchText] = useState('');
  const [activeSearchAttribute, setActiveSearchAttribute] = useState('prod_id');

  const fetchProducts = useCallback(async () => {
    try {
      setError(null);
      const data = await productService.searchAndChunk({
        attribute: activeSearchAttribute,
        searchText: activeSearchText,
        page: currentPage,
      });
      setHasMore(data.length > 50);
      setProducts(data.slice(0, 50));
      setEditingProducts({});
    } catch (err) {
      setProducts([]);
      console.error('Error fetching products:', err);
    }
  }, [currentPage, activeSearchAttribute, activeSearchText]);

  useEffect(() => {
    const id = setTimeout(() => {
      void fetchProducts();
    }, 0);

    return () => clearTimeout(id);
  }, [fetchProducts]);

  const handleDelete = async (id: number) => {
    if (!confirm('Are you sure you want to delete this product?')) return;

    try {
      await productService.delete(id);
      await fetchProducts();
    } catch (err) {
      alert('Failed to delete product: ' + (err instanceof Error ? err.message : 'Unknown error'));
    }
  };

  const handleUpdate = async (product: Product) => {
    try {
      await productService.update(product.prod_id, product);
      const updatedEditingProducts = { ...editingProducts };
      delete updatedEditingProducts[product.prod_id];
      setEditingProducts(updatedEditingProducts);
      setProducts(prev => 
        prev.map(p => p.prod_id === product.prod_id ? product : p)
      );
    } catch (err) {
      alert('Failed to update product: ' + (err instanceof Error ? err.message : 'Unknown error'));
    }
  };

  const handleFieldChange = (prodId: number, field: keyof Product, value: string | number) => {
    setEditingProducts(prev => ({
      ...prev,
      [prodId]: {
        ...(prev[prodId] || products.find(p => p.prod_id === prodId)!),
        [field]: value
      }
    }));
  };

  const getProductData = (product: Product): Product => {
    return editingProducts[product.prod_id] || product;
  };

  const hasChanges = (product: Product): boolean => {
    const edited = editingProducts[product.prod_id];
    if (!edited) return false;
    
    return (
      edited.artname !== product.artname ||
      edited.attr1_code !== product.attr1_code ||
      edited.attr1_desc !== product.attr1_desc ||
      edited.price_sales !== product.price_sales ||
      edited.current_price !== product.current_price ||
      edited.vat !== product.vat
    );
  };

  const validateSearchInput = (attribute: string, text: string): string | null => {
    if (!text.trim()) return null;

    const numericFields = ['prod_id', 'art_id', 'price_sales', 'current_price', 'vat'];
    const textFields = ['artname', 'attr1_code', 'attr1_desc'];
    
    if (numericFields.includes(attribute)) {
      if (!/^\d+(\.\d+)?$/.test(text.trim())) {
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

  const handleSearch = () => {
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
    setSearchAttribute('prod_id');
    setValidationError(null);
    setActiveSearchText('');
    setActiveSearchAttribute('prod_id');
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
      <div className="bg-stone-800 p-3 text-white text-xl">Products</div>
      
      <div className="flex-1 flex flex-col container mx-auto px-6 pt-6 pb-4 overflow-hidden">
        
        {/* Search Form */}
        <div className="mb-6 flex-shrink-0">
          <div className="bg-white p-4 rounded-lg shadow">
            <div className="flex gap-4 items-end">
              <div className="flex-1">
                <label htmlFor="searchAttribute" className="block text-sm font-medium mb-2 text-black">
                  Search By
                </label>
                <select
                  id="searchAttribute"
                  value={searchAttribute}
                  onChange={(e) => handleSearchAttributeChange(e.target.value)}
                  className="w-full border border-gray-300 rounded px-3 py-2"
                >
                  <option value="prod_id">Product ID</option>
                  <option value="art_id">Article ID</option>
                  <option value="artname">Name</option>
                  <option value="attr1_code">Attribute Code</option>
                  <option value="attr1_desc">Description</option>
                  <option value="price_sales">Sales Price</option>
                </select>
              </div>
              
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
                  onKeyDown={(e) => e.key === 'Enter' && handleSearch()}
                  placeholder="Enter search term..."
                  className={`w-full border rounded px-3 py-2 ${
                    validationError ? 'border-red-500' : 'border-gray-300'
                  }`}
                />
              </div>
              
              <button
                onClick={handleSearch}
                disabled={!!validationError}
                className="px-6 py-2 bg-green-600 text-white rounded hover:bg-green-700 disabled:opacity-50 disabled:cursor-not-allowed disabled:hover:bg-green-600"
              >
                Search
              </button>
              <button
                onClick={handleClearSearch}
                className="px-6 py-2 bg-gray-600 text-white rounded hover:bg-gray-700"
              >
                Clear
              </button>
            </div>
          </div>
        </div>         

        {products.length === 0 ? (
          <div className="text-center py-8 text-gray-500 text-black flex-shrink-0">
            No products found
          </div>
        ) : (
          <div className="flex-1 flex flex-col overflow-hidden">
            <div className="flex-1 overflow-auto border-t border-gray-300">
              <table className="min-w-full bg-white table-fixed">
                <colgroup>
                  <col style={{ width: '7%' }} />
                  <col style={{ width: '6%' }} />
                  <col style={{ width: '22%' }} />
                  <col style={{ width: '16%' }} />
                  <col style={{ width: '24%' }} />
                  <col style={{ width: '8%' }} />
                  <col style={{ width: '8%' }} />
                  <col style={{ width: '3%' }} />
                  <col style={{ width: '11%' }} />
                </colgroup>                
                <thead className="bg-gray-100 sticky top-0">
                  <tr>
                    <th className="border-r border-l border-b border-gray-300 px-2 py-1 text-left text-sm font-semibold text-black">Product ID</th>
                    <th className="border-r border-l border-b border-gray-300 px-2 py-1 text-left text-sm font-semibold text-black">Article ID</th>
                    <th className="border-r border-l border-b border-gray-300 px-2 py-1 text-left text-sm font-semibold text-black">Name</th>
                    <th className="border-r border-l border-b border-gray-300 px-2 py-1 text-left text-sm font-semibold text-black">Code</th>
                    <th className="border-r border-l border-b border-gray-300 px-2 py-1 text-left text-sm font-semibold text-black">Description</th>
                    <th className="border-r border-l border-b border-gray-300 px-2 py-1 text-right text-sm font-semibold text-black">Original Price</th>
                    <th className="border-r border-l border-b border-gray-300 px-2 py-1 text-right text-sm font-semibold text-black">Current Price</th>
                    <th className="border-r border-l border-b border-gray-300 px-2 py-1 text-right text-sm font-semibold text-black">VAT</th>
                    <th className="border-r border-l border-b border-gray-300 px-2 py-1 text-center text-sm font-semibold text-black">Actions</th>
                  </tr>
                </thead>
                <tbody>
                  {products.map((product) => {
                    const currentData = getProductData(product);
                    const isModified = hasChanges(product);
                    return (
                      <tr key={product.prod_id}>
                        <td className="border border-gray-300 px-4 text-sm text-black"> {product.prod_id}</td>
                        <td className="border border-gray-300 px-4 text-sm text-black"> {product.art_id}</td>
                        <td className="border border-gray-300 px-2 text-sm text-black">
                          <input
                            type="text"
                            value={currentData.artname || ''}
                            onChange={(e) => handleFieldChange(product.prod_id, 'artname', e.target.value)}
                            className="w-full px-2 py-1 bg-white rounded focus:outline-none focus:border-blue-500"
                          /> 
                        </td>
                        <td className="border border-gray-300 px-2 text-sm text-black">
                          <input
                            type="text"
                            value={currentData.attr1_code || ''}
                            onChange={(e) => handleFieldChange(product.prod_id, 'attr1_code', e.target.value)}
                            className="w-full px-2 py-1 bg-white rounded focus:outline-none focus:border-blue-500"
                          />
                        </td>
                        <td className="border border-gray-300 px-2 text-sm text-black">
                          <input
                            type="text"
                            value={currentData.attr1_desc || ''}
                            onChange={(e) => handleFieldChange(product.prod_id, 'attr1_desc', e.target.value)}
                            className="w-full px-2 py-1 bg-white rounded focus:outline-none focus:border-blue-500"
                          />
                        </td>
                        <td className="border border-gray-300 px-2 text-sm text-black">
                          <input
                            type="number"
                            step="0.01"
                            value={currentData.price_sales ?? ''}
                            onChange={(e) => handleFieldChange(product.prod_id, 'price_sales', e.target.value ? parseFloat(e.target.value) : '')}
                            className="w-full px-2 py-1 bg-white rounded focus:outline-none focus:border-blue-500 text-right"
                          />
                        </td>
                        <td className="border border-gray-300 px-2 text-sm text-black">
                          <input
                            type="number"
                            step="0.01"
                            value={currentData.current_price ?? ''}
                            onChange={(e) => handleFieldChange(product.prod_id, 'current_price', e.target.value ? parseFloat(e.target.value) : '')}
                            className="w-full px-2 py-1 bg-white rounded focus:outline-none focus:border-blue-500 text-right"
                          />
                        </td>
                        <td className="border border-gray-300 px-4 py-1 text-sm text-right text-black"> {product.vat != null ? `${(product.vat * 100).toFixed(0)}%` : "(inget)"}</td>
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
                              onClick={() => handleDelete(product.prod_id)}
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

            <div className="mt-4 flex justify-center w-full relative flex-shrink-0">
              <div className="text-sm text-gray-600 absolute left-0">
                Page {currentPage + 1} {products.length > 0 && `(${products.length} results)`}
              </div>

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
                  disabled={!hasMore || products.length === 0}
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