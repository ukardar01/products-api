import { TestBed } from '@angular/core/testing';
import { provideHttpClient } from '@angular/common/http';
import { provideHttpClientTesting, HttpTestingController } from '@angular/common/http/testing';
import { provideRouter } from '@angular/router';
import { AuthService } from './auth.service';

describe('AuthService', () => {
  let service: AuthService;
  let http: HttpTestingController;

  beforeEach(() => {
    localStorage.clear();
    TestBed.configureTestingModule({
      providers: [provideHttpClient(), provideHttpClientTesting(), provideRouter([])]
    });
    service = TestBed.inject(AuthService);
    http = TestBed.inject(HttpTestingController);
  });

  afterEach(() => http.verify());

  it('stores the session after login', () => {
    service.login('admin', 'Password123!').subscribe();

    const request = http.expectOne('http://localhost:5106/api/auth/login');
    request.flush({
      token: 'access',
      refreshToken: 'refresh',
      expiresAtUtc: new Date(Date.now() + 60_000).toISOString()
    });

    expect(service.isLoggedIn()).toBeTrue();
    expect(service.token).toBe('access');
  });

  it('stores the session after sign-up', () => {
    service.register('sam', 'Password123!').subscribe();

    const request = http.expectOne('http://localhost:5106/api/auth/register');
    request.flush({
      token: 'access',
      refreshToken: 'refresh',
      expiresAtUtc: new Date(Date.now() + 60_000).toISOString()
    });

    expect(service.isLoggedIn()).toBeTrue();
    expect(service.token).toBe('access');
  });

  it('treats an expired token as logged out', () => {
    localStorage.setItem('products.token', 'access');
    localStorage.setItem('products.expiry', new Date(Date.now() - 60_000).toISOString());

    expect(service.isLoggedIn()).toBeFalse();
  });
});
