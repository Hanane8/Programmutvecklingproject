import { API_BASE_URL, API_ENDPOINTS } from '../config/api';
import type { Order, OrderRow } from '../Types/Order';
type OrderApiResponse = Omit<Order, 'rows'>;

export class OrdersService {
  private baseUrl: string;

  constructor(baseUrl: string = API_BASE_URL) {
    this.baseUrl = baseUrl;
  }

  async getPaged(page: number, pageSize = 50): Promise<Order[]> {
    const res = await fetch(
      `${this.baseUrl}${API_ENDPOINTS.orders.base}?page=${page}&pageSize=${pageSize}`
    );

    if (!res.ok) {
    return Promise.reject();
    }

    const data: OrderApiResponse[] = await res.json();

    
    return data.map((o) => ({
      ...o,
      rows: [],
    }));
  }

  async getByOutorder(outorder: number): Promise<Order> {
    const res = await fetch(
      `${this.baseUrl}${API_ENDPOINTS.orders.byId(outorder)}`
    );

    if (!res.ok) {
      throw new Error(`Order ${outorder} not found`);
    }

    const data = await res.json();

    return {
      ...data,
      rows: data.OutOrderRows || [],
    };
  }

  async getRows(outorder: number): Promise<OrderRow[]> {
    const res = await fetch(
      `${this.baseUrl}/api/orders/${outorder}/rows`
    );

    if (!res.ok) {
      return [];
    }

    return res.json();
  }
}

export const ordersService = new OrdersService();