import { Component, OnInit, inject } from '@angular/core';
import { CurrencyPipe, DatePipe } from '@angular/common';
import { FormBuilder, FormsModule, ReactiveFormsModule, Validators } from '@angular/forms';
import { RouterLink } from '@angular/router';
import { AuthService } from '../auth.service';
import { Product } from '../models';
import { ProductService } from '../product.service';
import { ToastService } from '../toast.service';

@Component({
  selector: 'app-products',
  standalone: true,
  imports: [ReactiveFormsModule, FormsModule, CurrencyPipe, DatePipe, RouterLink],
  templateUrl: './products.component.html',
  styleUrl: './products.component.css'
})
export class ProductsComponent implements OnInit {
  private readonly productsApi = inject(ProductService);
  private readonly auth = inject(AuthService);
  private readonly toasts = inject(ToastService);
  private readonly fb = inject(FormBuilder);

  readonly colours = ['Red', 'Blue', 'Green', 'White', 'Black', 'Grey'];

  products: Product[] = [];
  colour = '';
  search = '';
  sortBy = 'name';
  sortDir = 'asc';
  page = 1;
  pageSize = 5;
  totalCount = 0;
  loading = false;
  saving = false;
  editingId: string | null = null;
  pendingDelete: Product | null = null;

  form = this.fb.nonNullable.group({
    name: ['', [Validators.required, Validators.maxLength(100)]],
    colour: ['', [Validators.required, Validators.maxLength(50)]],
    price: [0, [Validators.required, Validators.min(0.01)]],
    description: ['', Validators.maxLength(500)]
  });

  ngOnInit(): void {
    this.load();
  }

  get totalPages(): number {
    return Math.max(1, Math.ceil(this.totalCount / this.pageSize));
  }

  get isEditing(): boolean {
    return this.editingId !== null;
  }

  get pageNumbers(): number[] {
    return Array.from({ length: this.totalPages }, (_, index) => index + 1);
  }

  load(): void {
    this.loading = true;

    this.productsApi
      .getProducts({
        colour: this.colour,
        search: this.search,
        sortBy: this.sortBy,
        sortDir: this.sortDir,
        page: this.page,
        pageSize: this.pageSize
      })
      .subscribe({
        next: (response) => {
          this.products = response.items;
          this.totalCount = response.totalCount;
          this.loading = false;
        },
        error: () => {
          this.toasts.error('Could not load products.');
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
    this.search = '';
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

  goToPage(page: number): void {
    if (page === this.page || page < 1 || page > this.totalPages) {
      return;
    }

    this.page = page;
    this.load();
  }

  startEdit(product: Product): void {
    this.editingId = product.id;
    this.productsApi.getProduct(product.id).subscribe({
      next: (latest) => {
        this.form.setValue({
          name: latest.name,
          colour: latest.colour,
          price: latest.price,
          description: latest.description ?? ''
        });
      },
      error: () => {
        this.toasts.error('Could not load the product for editing.');
      }
    });
  }

  cancelEdit(): void {
    this.editingId = null;
    this.form.reset({ name: '', colour: '', price: 0, description: '' });
  }

  fieldError(name: 'name' | 'colour' | 'price' | 'description'): string {
    const control = this.form.controls[name];
    if (!control.touched || control.valid) {
      return '';
    }

    if (control.hasError('required')) {
      return 'This field is required.';
    }
    if (control.hasError('min')) {
      return 'Price must be greater than zero.';
    }
    if (control.hasError('maxlength')) {
      return 'This value is too long.';
    }

    return '';
  }

  save(): void {
    this.form.markAllAsTouched();
    if (this.form.invalid || this.saving) {
      return;
    }

    this.saving = true;

    const value = this.form.getRawValue();
    const payload = {
      name: value.name,
      colour: value.colour,
      price: Number(value.price),
      description: value.description || null
    };

    const editingId = this.editingId;
    const request = editingId
      ? this.productsApi.updateProduct(editingId, payload)
      : this.productsApi.createProduct(payload);

    request.subscribe({
      next: () => {
        this.cancelEdit();
        this.saving = false;
        this.toasts.success(editingId ? 'Product updated.' : 'Product created.');
        if (!editingId) {
          this.page = 1;
        }
        this.load();
      },
      error: () => {
        this.toasts.error(editingId ? 'Could not update the product.' : 'Could not create the product.');
        this.saving = false;
      }
    });
  }

  askDelete(product: Product): void {
    this.pendingDelete = product;
  }

  cancelDelete(): void {
    this.pendingDelete = null;
  }

  confirmDelete(): void {
    const product = this.pendingDelete;
    if (!product) {
      return;
    }

    this.productsApi.deleteProduct(product.id).subscribe({
      next: () => {
        if (this.editingId === product.id) {
          this.cancelEdit();
        }
        if (this.products.length === 1 && this.page > 1) {
          this.page -= 1;
        }
        this.pendingDelete = null;
        this.toasts.success('Product deleted.');
        this.load();
      },
      error: () => {
        this.pendingDelete = null;
        this.toasts.error('Could not delete the product.');
      }
    });
  }

  logout(): void {
    this.auth.logout();
  }
}
