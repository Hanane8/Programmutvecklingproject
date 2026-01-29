export interface OrderRow {
  id: number;
  outorderrow: number;
  art_id?: number | null;
  attr1_id?: number | null;
  qty?: number | null;
  price_exvat?: number | null;
  price_incvat?: number | null;
  discount?: number | null;
  camp_id?: number | null;
}

export interface Order {
  outorder: number;
  cust_id: number;
  del_city: string;
  inv_city: string;
  orderdate: string;
  min_del_date: string;
  camp_id: number;
  discount: number;
  tot_value: number;
  cust_desc1: string;
  cust_desc2: string;
  bundle_id: number;
  rows: OrderRow[]; 
}