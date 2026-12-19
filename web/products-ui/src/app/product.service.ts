import { Injectable, inject } from '@angular/core';
import { HttpClient, HttpParams } from '@angular/common/http';
import { Observable } from 'rxjs';
import { apiBaseUrl } from './api.config';
import { CreateProductRequest, PagedProducts, Product, ProductQuery, UpdateProductRequest } from './models';

@Injectable({ providedIn: 'root' })
export class ProductService {
  private readonly http = inject(HttpClient);

  getProducts(query: ProductQuery): Observable<PagedProducts> {
    let params = new HttpParams();

    if (query.colour?.trim()) {
      params = params.set('colour', query.colour.trim());
    }
    if (query.search?.trim()) {
      params = params.set('search', query.search.trim());
    }
    if (query.sortBy) {
      params = params.set('sortBy', query.sortBy);
    }
    if (query.sortDir) {
      params = params.set('sortDir', query.sortDir);
    }
    if (query.page && query.pageSize) {
      params = params.set('page', query.page).set('pageSize', query.pageSize);
    }

    return this.http.get<PagedProducts>(`${apiBaseUrl}/api/products`, { params });
  }

  getProduct(id: string): Observable<Product> {
    return this.http.get<Product>(`${apiBaseUrl}/api/products/${id}`);
  }

  createProduct(request: CreateProductRequest): Observable<Product> {
    return this.http.post<Product>(`${apiBaseUrl}/api/products`, request);
  }

  updateProduct(id: string, request: UpdateProductRequest): Observable<Product> {
    return this.http.put<Product>(`${apiBaseUrl}/api/products/${id}`, request);
  }

  deleteProduct(id: string): Observable<void> {
    return this.http.delete<void>(`${apiBaseUrl}/api/products/${id}`);
  }
}
