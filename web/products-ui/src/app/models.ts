export interface Product {
  id: string;
  name: string;
  colour: string;
  price: number;
  description?: string | null;
  createdAtUtc: string;
}

export interface LoginResponse {
  token: string;
  expiresAtUtc: string;
}

export interface CreateProductRequest {
  name: string;
  colour: string;
  price: number;
  description?: string | null;
}
