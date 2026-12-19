import { Injectable, inject } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Router } from '@angular/router';
import { Observable, tap } from 'rxjs';
import { apiBaseUrl } from './api.config';
import { LoginResponse } from './models';

const tokenKey = 'products.token';
const refreshKey = 'products.refresh';
const expiryKey = 'products.expiry';

@Injectable({ providedIn: 'root' })
export class AuthService {
  private readonly http = inject(HttpClient);
  private readonly router = inject(Router);

  get token(): string | null {
    return localStorage.getItem(tokenKey);
  }

  get refreshToken(): string | null {
    return localStorage.getItem(refreshKey);
  }

  isLoggedIn(): boolean {
    const expiry = localStorage.getItem(expiryKey);
    if (!this.token || !expiry) {
      return false;
    }

    return new Date(expiry).getTime() > Date.now();
  }

  login(username: string, password: string) {
    return this.http
      .post<LoginResponse>(`${apiBaseUrl}/api/auth/login`, { username, password })
      .pipe(tap((response) => this.storeSession(response)));
  }

  register(username: string, password: string) {
    return this.http
      .post<LoginResponse>(`${apiBaseUrl}/api/auth/register`, { username, password })
      .pipe(tap((response) => this.storeSession(response)));
  }

  refresh(): Observable<LoginResponse> {
    return this.http
      .post<LoginResponse>(`${apiBaseUrl}/api/auth/refresh`, { refreshToken: this.refreshToken })
      .pipe(tap((response) => this.storeSession(response)));
  }

  logout(): void {
    localStorage.removeItem(tokenKey);
    localStorage.removeItem(refreshKey);
    localStorage.removeItem(expiryKey);
    this.router.navigate(['/login']);
  }

  private storeSession(response: LoginResponse): void {
    localStorage.setItem(tokenKey, response.token);
    localStorage.setItem(refreshKey, response.refreshToken);
    localStorage.setItem(expiryKey, response.expiresAtUtc);
  }
}
