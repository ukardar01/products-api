import { Routes } from '@angular/router';
import { ArchitectureComponent } from './architecture/architecture.component';
import { authGuard } from './auth.guard';
import { LoginComponent } from './login/login.component';
import { ProductsComponent } from './products/products.component';
import { SignupComponent } from './signup/signup.component';

export const routes: Routes = [
  { path: 'login', component: LoginComponent },
  { path: 'signup', component: SignupComponent },
  { path: 'architecture', component: ArchitectureComponent },
  { path: 'products', component: ProductsComponent, canActivate: [authGuard] },
  { path: '', pathMatch: 'full', redirectTo: 'products' },
  { path: '**', redirectTo: 'products' }
];
