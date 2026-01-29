export interface Product {
  prod_id: number;
  art_id: number;
  artname?: string | null;
  attr1_code?: string | null;
  attr1_desc?: string | null;
  price_sales?: number | null;
  current_price?: number | null;
  vat?: number | null;
}

export interface ProductSearchParams {
  attribute?: string;
  searchText?: string;
  page?: number;
}

export interface ApiErrorResponse {
  message: string;
  error?: string;
}