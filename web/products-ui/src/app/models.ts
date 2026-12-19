export interface Product {
  id: string;
  name: string;
  colour: string;
  price: number;
  description?: string | null;
  createdAtUtc: string;
}

export interface PagedProducts {
  items: Product[];
  page: number;
  pageSize: number;
  totalCount: number;
}

export interface LoginResponse {
  token: string;
  refreshToken: string;
  expiresAtUtc: string;
}

export interface CreateProductRequest {
  name: string;
  colour: string;
  price: number;
  description?: string | null;
}

export interface UpdateProductRequest {
  name: string;
  colour: string;
  price: number;
  description?: string | null;
}

export interface ProductQuery {
  colour?: string;
  search?: string;
  sortBy?: string;
  sortDir?: string;
  page?: number;
  pageSize?: number;
}
