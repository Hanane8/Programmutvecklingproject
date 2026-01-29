export interface Campaign {
   campId: number;
  campName?: string | null;
  campCode?: string | null;
  startdate?: string | null;
  enddate?: string | null;
  campDesc?: string | null;
  reducedPricePercentage?: number | null;
  reducedPrice?: number | null;
}