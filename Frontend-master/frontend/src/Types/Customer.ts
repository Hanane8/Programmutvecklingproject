export interface Customer {
  custId: number;
  custDesc1?: string | null;
  custDesc2?: string | null;
  invAdress?: string | null;
  invZipcode?: string | null;
  invCity?: string | null;
}

export interface CustomerSearchParams {
  attribute?: string;
  searchText?: string;
  page?: number;
}

export interface ApiErrorResponse {
  message: string;
  error?: string;
}