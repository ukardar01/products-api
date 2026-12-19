import { Injectable, inject } from '@angular/core';
import { HttpClient, HttpParams, HttpResponse } from '@angular/common/http';
import { Observable } from 'rxjs';
import { apiBaseUrl } from './api.config';
import { CreateProductRequest, Product } from './models';

@Injectable({ providedIn: 'root' })
export class ProductService {
  private readonly http = inject(HttpClient);

  getProducts(colour?: string, page?: number, pageSize?: number): Observable<HttpResponse<Product[]>> {
    let params = new HttpParams();

    if (colour?.trim()) {
      params = params.set('colour', colour.trim());
    }

    if (page && pageSize) {
      params = params.set('page', page).set('pageSize', pageSize);
    }

    return this.http.get<Product[]>(`${apiBaseUrl}/api/products`, {
      params,
      observe: 'response'
    });
  }

  createProduct(request: CreateProductRequest): Observable<Product> {
    return this.http.post<Product>(`${apiBaseUrl}/api/products`, request);
  }
}
