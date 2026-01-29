import { API_BASE_URL } from '../config/api';

export interface PredictionResult {
  prediction_for: string;
  predicted_value: number;
}

export class PredictorService {
  private baseUrl: string;

  constructor(baseUrl: string = API_BASE_URL) {
    this.baseUrl = baseUrl;
  }

  private formatDate(date: Date): string {
    return date.toISOString().split('T')[0];
  }
async getPrediction(date: Date): Promise<PredictionResult | null> {
    try {
        const dateStr = this.formatDate(date);
        const url = `${this.baseUrl}/api/predictions?date=${dateStr}`;
        
        console.log("Full Request URL:", url);

        const res = await fetch(url);

        if (!res.ok) {
            console.error(`Server returned ${res.status} for ${dateStr}`);
            return null;
        }

        const data = await res.json();
        
        // This log will tell you exactly what the keys are
        console.log("Raw JSON keys:", Object.keys(data)); 
        console.log("Full Object:", data);

        return data;
    } catch (err) {
        console.error("Fetch failed entirely (Network error):", err);
        return null;
    }
}

  /**
   * Calculates the sum of all predicted values for the next 7 days
   */
  async getWeeklyTotal(): Promise<number> {
    let totalValue = 0;

    for (let i = 1; i <= 7; i++) {
      const targetDate = new Date();
      targetDate.setDate(targetDate.getDate() + i);
      
      const prediction = await this.getPrediction(targetDate);
      
      if (prediction) {
        totalValue += prediction.predicted_value;
      }
    }
    
    return totalValue;
  }
}

export const predictorService = new PredictorService();