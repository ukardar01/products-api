import { TestBed } from '@angular/core/testing';
import { provideRouter } from '@angular/router';
import { of, throwError } from 'rxjs';
import { AuthService } from '../auth.service';
import { LoginComponent } from './login.component';

describe('LoginComponent', () => {
  it('shows an error when login fails', async () => {
    const auth = {
      login: () => throwError(() => new Error('nope'))
    };

    await TestBed.configureTestingModule({
      imports: [LoginComponent],
      providers: [provideRouter([]), { provide: AuthService, useValue: auth }]
    }).compileComponents();

    const fixture = TestBed.createComponent(LoginComponent);
    const component = fixture.componentInstance;
    component.form.setValue({ username: 'admin', password: 'bad' });
    component.submit();
    fixture.detectChanges();

    expect(component.error).toContain('Login failed');
  });

  it('does not submit an empty form', async () => {
    const auth = { login: () => of({}) };

    await TestBed.configureTestingModule({
      imports: [LoginComponent],
      providers: [provideRouter([]), { provide: AuthService, useValue: auth }]
    }).compileComponents();

    const fixture = TestBed.createComponent(LoginComponent);
    fixture.componentInstance.form.setValue({ username: '', password: '' });
    fixture.componentInstance.submit();

    expect(fixture.componentInstance.form.invalid).toBeTrue();
  });
});
