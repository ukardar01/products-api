import { Injectable, inject } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Router } from '@angular/router';
import { tap } from 'rxjs';
import { apiBaseUrl } from './api.config';
import { LoginResponse } from './models';

const tokenKey = 'products.token';

@Injectable({ providedIn: 'root' })
export class AuthService {
  private readonly http = inject(HttpClient);
  private readonly router = inject(Router);

  get token(): string | null {
    return localStorage.getItem(tokenKey);
  }

  isLoggedIn(): boolean {
    return !!this.token;
  }

  login(username: string, password: string) {
    return this.http
      .post<LoginResponse>(`${apiBaseUrl}/api/auth/login`, { username, password })
      .pipe(tap((response) => localStorage.setItem(tokenKey, response.token)));
  }

  logout(): void {
    localStorage.removeItem(tokenKey);
    this.router.navigate(['/login']);
  }
}
