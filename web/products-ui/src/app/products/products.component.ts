import { Component, OnInit, inject } from '@angular/core';
import { CurrencyPipe, DatePipe } from '@angular/common';
import { FormBuilder, FormsModule, ReactiveFormsModule, Validators } from '@angular/forms';
import { AuthService } from '../auth.service';
import { Product } from '../models';
import { ProductService } from '../product.service';

@Component({
  selector: 'app-products',
  standalone: true,
  imports: [ReactiveFormsModule, FormsModule, CurrencyPipe, DatePipe],
  templateUrl: './products.component.html',
  styleUrl: './products.component.css'
})
export class ProductsComponent implements OnInit {
  private readonly productsApi = inject(ProductService);
  private readonly auth = inject(AuthService);
  private readonly fb = inject(FormBuilder);

  products: Product[] = [];
  colour = '';
  page = 1;
  pageSize = 5;
  totalCount = 0;
  loading = false;
  error = '';
  saving = false;

  form = this.fb.nonNullable.group({
    name: ['', Validators.required],
    colour: ['', Validators.required],
    price: [0, [Validators.required, Validators.min(0.01)]],
    description: ['']
  });

  ngOnInit(): void {
    this.load();
  }

  get totalPages(): number {
    return Math.max(1, Math.ceil(this.totalCount / this.pageSize));
  }

  load(): void {
    this.loading = true;
    this.error = '';

    this.productsApi.getProducts(this.colour, this.page, this.pageSize).subscribe({
      next: (response) => {
        this.products = response.body ?? [];
        this.totalCount = Number(response.headers.get('X-Total-Count') ?? this.products.length);
        this.loading = false;
      },
      error: () => {
        this.error = 'Could not load products.';
        this.loading = false;
      }
    });
  }

  applyFilter(): void {
    this.page = 1;
    this.load();
  }

  clearFilter(): void {
    this.colour = '';
    this.page = 1;
    this.load();
  }

  previousPage(): void {
    if (this.page > 1) {
      this.page -= 1;
      this.load();
    }
  }

  nextPage(): void {
    if (this.page < this.totalPages) {
      this.page += 1;
      this.load();
    }
  }

  create(): void {
    if (this.form.invalid || this.saving) {
      return;
    }

    this.saving = true;
    this.error = '';

    const value = this.form.getRawValue();
    this.productsApi
      .createProduct({
        name: value.name,
        colour: value.colour,
        price: Number(value.price),
        description: value.description || null
      })
      .subscribe({
        next: () => {
          this.form.reset({ name: '', colour: '', price: 0, description: '' });
          this.saving = false;
          this.page = 1;
          this.load();
        },
        error: () => {
          this.error = 'Could not create the product.';
          this.saving = false;
        }
      });
  }

  logout(): void {
    this.auth.logout();
  }
}
