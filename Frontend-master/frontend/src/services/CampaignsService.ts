import { API_BASE_URL, API_ENDPOINTS } from '../config/api';
import type { Campaign } from '../Types/Campaign';
type CampaignApiResponse = Partial<Campaign>;

export class CampaignsService {
  private baseUrl: string;

  constructor(baseUrl: string = API_BASE_URL) {
    this.baseUrl = baseUrl;
  }

  // Get all campaigns
  async getAll(): Promise<Campaign[]> {
    const res = await fetch(`${this.baseUrl}${API_ENDPOINTS.campaigns.base}`);

    if (!res.ok) {
      throw new Error("Failed to fetch campaigns");
    }

    const data: Campaign[] = await res.json();

    return data.map(c => ({
      ...c,
      ReducedPricePercentage: c.reducedPricePercentage ?? null,
      ReducedPrice: c.reducedPrice ?? null,
    }));
  }

  // Get campaigns paged
  async getPaged(page: number, pageSize = 50): Promise<Campaign[]> {
    const res = await fetch(
      `${this.baseUrl}${API_ENDPOINTS.campaigns.paged(page + 1, pageSize)}`
    );

    if (!res.ok) {
      return Promise.reject();
    }

    const data: CampaignApiResponse[] = await res.json();

    return data.map((c) => ({
      ...c,
      ReducedPricePercentage: c.reducedPricePercentage ?? null,
      ReducedPrice: c.reducedPrice ?? null,
    })) as Campaign[];
  }

  // Get campaign by id
  async getById(campId: number): Promise<Campaign> {
    const res = await fetch(`${this.baseUrl}${API_ENDPOINTS.campaigns.byId(campId)}`);

    if (!res.ok) {
      throw new Error(`Campaign ${campId} not found`);
    }

    const data: CampaignApiResponse = await res.json();

    return {
      ...data,
      ReducedPricePercentage: data.reducedPricePercentage ?? null,
      ReducedPrice: data.reducedPrice ?? null,
    } as Campaign;
  }

  // create campaign
   async create(campaign: Campaign): Promise<Campaign> {
    const payload = {
      ...campaign,
      startdate: campaign.startdate ? new Date(campaign.startdate).toISOString() : null,
      enddate: campaign.enddate ? new Date(campaign.enddate).toISOString() : null,
      reducedPricePercentage: campaign.reducedPricePercentage ?? null,
      reducedPrice: campaign.reducedPrice ?? null,
    };

    const res = await fetch(`${this.baseUrl}${API_ENDPOINTS.campaigns.create}`, {
      method: 'POST',
      headers: { 'Content-Type': 'application/json' },
      body: JSON.stringify(payload),
    });

    if (!res.ok) {
      const text = await res.text();
      throw new Error(`Failed to create campaign: ${text || res.status}`);
    }

    return res.json();
  }

  // Update campaign
  async update(campId: number, campaign: Campaign): Promise<Campaign> {
    const payload = {
      ...campaign,
      startdate: campaign.startdate ? new Date(campaign.startdate).toISOString() : null,
      enddate: campaign.enddate ? new Date(campaign.enddate).toISOString() : null,
      reducedPricePercentage: campaign.reducedPricePercentage ?? null,
      reducedPrice: campaign.reducedPrice ?? null,
    };

    const res = await fetch(`${this.baseUrl}${API_ENDPOINTS.campaigns.update(campId)}`, {
      method: 'PUT',
      headers: { 'Content-Type': 'application/json' },
      body: JSON.stringify(payload),
    });

    if (!res.ok) {
      const text = await res.text();
      throw new Error(`Failed to update campaign ${campId}: ${text || res.status}`);
    }

    return res.json();
  }
}

export const campaignsService = new CampaignsService();