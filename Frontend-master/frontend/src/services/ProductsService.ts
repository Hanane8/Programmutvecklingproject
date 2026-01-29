import { API_BASE_URL, API_ENDPOINTS } from '../config/api';
import type { Product, ProductSearchParams, ApiErrorResponse } from '../Types/Product';

export class ProductService {
  private baseUrl: string;

  constructor(baseUrl: string = API_BASE_URL) {
    this.baseUrl = baseUrl;
  }

  async searchAndChunk(params: ProductSearchParams): Promise<Product[]> {
    try {
      const { attribute, searchText, page = 0 } = params;
      
      const queryParams = new URLSearchParams();
      if (attribute) queryParams.append('attribute', attribute);
      if (searchText) queryParams.append('searchText', searchText);
      queryParams.append('page', page.toString());

      const response = await fetch(
        `${this.baseUrl}${API_ENDPOINTS.products.searchAndChunk}?${queryParams.toString()}`,
        {
          method: 'GET',
          headers: { 'Content-Type': 'application/json' },
        }
      );

      if (!response.ok) {
        const errorData: ApiErrorResponse = await response.json();
        throw new Error(errorData.message || `Error: ${response.status}`);
      }

      return await response.json();
    } catch (error) {
      console.error('Error searching products:', error);
      throw error;
    }
  }


  async getAll(): Promise<Product[]> {
    try {
      const response = await fetch(`${this.baseUrl}${API_ENDPOINTS.products.base}`, {
        method: 'GET',
        headers: { 'Content-Type': 'application/json' },
      });

      if (!response.ok) throw new Error(`HTTP error! status: ${response.status}`);
      return await response.json();
    } catch (error) {
      console.error('Error fetching products:', error);
      throw error;
    }
  }

  async getById(id: number): Promise<Product> {
    try {
      const response = await fetch(`${this.baseUrl}${API_ENDPOINTS.products.byId(id)}`, {
        method: 'GET',
        headers: { 'Content-Type': 'application/json' },
      });

      if (!response.ok) {
        if (response.status === 404) throw new Error(`Product ${id} not found`);
        throw new Error(`Error: ${response.status}`);
      }

      return await response.json();
    } catch (error) {
      console.error('Error fetching product:', error);
      throw error;
    }
  }

  async create(product: Product): Promise<Product> {
    try {
      const response = await fetch(`${this.baseUrl}${API_ENDPOINTS.products.base}`, {
        method: 'POST',
        headers: { 'Content-Type': 'application/json' },
        body: JSON.stringify(product),
      });

      if (!response.ok) {
        const errorData: ApiErrorResponse = await response.json();
        throw new Error(errorData.message || 'Failed to create product');
      }

      return await response.json();
    } catch (error) {
      console.error('Error creating product:', error);
      throw error;
    }
  }

  async update(id: number, product: Product): Promise<void> {
    try {
      const response = await fetch(`${this.baseUrl}${API_ENDPOINTS.products.byId(id)}`, {
        method: 'PUT',
        headers: { 'Content-Type': 'application/json' },
        body: JSON.stringify(product),
      });

      if (!response.ok) {
        const errorData: ApiErrorResponse = await response.json();
        throw new Error(errorData.message || 'Failed to update product');
      }
    } catch (error) {
      console.error('Error updating product:', error);
      throw error;
    }
  }

  async delete(id: number): Promise<void> {
    try {
      const response = await fetch(`${this.baseUrl}${API_ENDPOINTS.products.byId(id)}`, {
        method: 'DELETE',
        headers: { 'Content-Type': 'application/json' },
      });

      if (!response.ok) throw new Error(`Delete failed: ${response.status}`);
    } catch (error) {
      console.error('Error deleting product:', error);
      throw error;
    }
  }
}

export const productService = new ProductService();