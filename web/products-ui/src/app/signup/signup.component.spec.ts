import { TestBed } from '@angular/core/testing';
import { provideRouter } from '@angular/router';
import { of, throwError } from 'rxjs';
import { AuthService } from '../auth.service';
import { SignupComponent } from './signup.component';

describe('SignupComponent', () => {
  it('shows an error when the username is taken', async () => {
    const auth = {
      register: () => throwError(() => ({ status: 409 }))
    };

    await TestBed.configureTestingModule({
      imports: [SignupComponent],
      providers: [provideRouter([]), { provide: AuthService, useValue: auth }]
    }).compileComponents();

    const fixture = TestBed.createComponent(SignupComponent);
    const component = fixture.componentInstance;
    component.form.setValue({
      username: 'admin',
      password: 'Password123!',
      confirmPassword: 'Password123!'
    });
    component.submit();
    fixture.detectChanges();

    expect(component.error).toContain('already taken');
  });

  it('does not submit mismatched passwords', async () => {
    const auth = { register: () => of({}) };

    await TestBed.configureTestingModule({
      imports: [SignupComponent],
      providers: [provideRouter([]), { provide: AuthService, useValue: auth }]
    }).compileComponents();

    const fixture = TestBed.createComponent(SignupComponent);
    fixture.componentInstance.form.setValue({
      username: 'sam',
      password: 'Password123!',
      confirmPassword: 'different'
    });
    fixture.componentInstance.submit();

    expect(fixture.componentInstance.error).toContain('do not match');
  });
});
