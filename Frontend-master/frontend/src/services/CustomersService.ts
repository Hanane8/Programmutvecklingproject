import { API_BASE_URL, API_ENDPOINTS } from '../config/api';
import type { Customer, CustomerSearchParams, ApiErrorResponse } from '../Types/Customer';

export class CustomerService {
  private baseUrl: string;

  constructor(baseUrl: string = API_BASE_URL) {
    this.baseUrl = baseUrl;
  }

  async searchAndChunk(params: CustomerSearchParams): Promise<Customer[]> {
    try {
      const { attribute, searchText, page = 0 } = params;
      
      const queryParams = new URLSearchParams();
      if (attribute) queryParams.append('attribute', attribute);
      if (searchText) queryParams.append('searchText', searchText);
      queryParams.append('page', page.toString());

      const response = await fetch(
        `${this.baseUrl}${API_ENDPOINTS.customers.searchAndChunk}?${queryParams.toString()}`,
        {
          method: 'GET',
          headers: {
            'Content-Type': 'application/json',
          },
        }
      );

      if (!response.ok) {
        const errorData: ApiErrorResponse = await response.json();
        throw new Error(errorData.message || `HTTP error! status: ${response.status}`);
      }

      return await response.json();
    } catch (error) {
      console.error('Error searching customers:', error);
      throw error;
    }
  }

  async getAll(): Promise<Customer[]> {
    try {
      const response = await fetch(
        `${this.baseUrl}${API_ENDPOINTS.customers.base}`,
        {
          method: 'GET',
          headers: {
            'Content-Type': 'application/json',
          },
        }
      );

      if (!response.ok) {
        throw new Error(`HTTP error! status: ${response.status}`);
      }

      return await response.json();
    } catch (error) {
      console.error('Error fetching customers:', error);
      throw error;
    }
  }

  async getById(id: number): Promise<Customer> {
    try {
      const response = await fetch(
        `${this.baseUrl}${API_ENDPOINTS.customers.byId(id)}`,
        {
          method: 'GET',
          headers: {
            'Content-Type': 'application/json',
          },
        }
      );

      if (!response.ok) {
        if (response.status === 404) {
          throw new Error(`Customer with ID ${id} not found`);
        }
        throw new Error(`HTTP error! status: ${response.status}`);
      }

      return await response.json();
    } catch (error) {
      console.error('Error fetching customer:', error);
      throw error;
    }
  }

  async create(customer: Omit<Customer, 'custId'>): Promise<Customer> {
    try {
      const response = await fetch(
        `${this.baseUrl}${API_ENDPOINTS.customers.base}`,
        {
          method: 'POST',
          headers: {
            'Content-Type': 'application/json',
          },
          body: JSON.stringify(customer),
        }
      );

      if (!response.ok) {
        const errorData: ApiErrorResponse = await response.json();
        throw new Error(errorData.message || `HTTP error! status: ${response.status}`);
      }

      return await response.json();
    } catch (error) {
      console.error('Error creating customer:', error);
      throw error;
    }
  }

  async update(customer: Customer): Promise<void> {
    try {
      const response = await fetch(
        `${this.baseUrl}${API_ENDPOINTS.customers.byId(customer.custId)}`,
        {
          method: 'PUT',
          headers: {
            'Content-Type': 'application/json',
          },
          body: JSON.stringify(customer),
        }
      );

      if (!response.ok) {
        if (response.status === 404) {
          throw new Error(`Customer with ID ${customer.custId} not found`);
        }
        const errorData: ApiErrorResponse = await response.json();
        throw new Error(errorData.message || `HTTP error! status: ${response.status}`);
      }
    } catch (error) {
      console.error('Error updating customer:', error);
      throw error;
    }
  }

  async delete(id: number): Promise<void> {
    try {
      const response = await fetch(
        `${this.baseUrl}${API_ENDPOINTS.customers.byId(id)}`,
        {
          method: 'DELETE',
          headers: {
            'Content-Type': 'application/json',
          },
        }
      );

      if (!response.ok) {
        if (response.status === 404) {
          throw new Error(`Customer with ID ${id} not found`);
        }
        throw new Error(`HTTP error! status: ${response.status}`);
      }
    } catch (error) {
      console.error('Error deleting customer:', error);
      throw error;
    }
  }
}

export const customerService = new CustomerService();