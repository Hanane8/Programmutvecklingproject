import { API_BASE_URL } from '../config/api';
import type { TrendApiResponse } from '../Types/Trend';



export class TrendService {
  private baseUrl: string;

  constructor(baseUrl: string = API_BASE_URL) {
    this.baseUrl = baseUrl;
  }

  // Changed return type to Promise<string>
  async getRelated(): Promise<string> {
    try {
      // Add 5 second timeout to prevent hanging
      const controller = new AbortController();
      const timeoutId = setTimeout(() => controller.abort(), 5000);

      const res = await fetch(`${this.baseUrl}/api/trends`, {
        signal: controller.signal
      });

      clearTimeout(timeoutId);

      if (!res.ok) {
        return ""; // Return empty string on failure
      }

      const result: TrendApiResponse = await res.json();

      // Return only the "data" string from the object
      return result.data;
    } catch (error) {
      // Handle timeout or network errors gracefully
      if (error instanceof Error && error.name === 'AbortError') {
        console.warn('Trend API request timed out after 5 seconds');
      } else {
        console.warn('Trend API error:', error);
      }
      return ""; // Return empty string on any error
    }
  }
}

export const trendService = new TrendService();