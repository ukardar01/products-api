import { TestBed } from '@angular/core/testing';
import { provideRouter } from '@angular/router';
import { of } from 'rxjs';
import { AuthService } from '../auth.service';
import { ProductService } from '../product.service';
import { ToastService } from '../toast.service';
import { ProductsComponent } from './products.component';

describe('ProductsComponent', () => {
  const productsApi = {
    getProducts: jasmine.createSpy('getProducts').and.returnValue(
      of({
        items: [{ id: '1', name: 'Classic Tee', colour: 'Red', price: 19.99, createdAtUtc: new Date().toISOString() }],
        page: 1,
        pageSize: 5,
        totalCount: 1
      })
    ),
    getProduct: jasmine.createSpy('getProduct'),
    createProduct: jasmine.createSpy('createProduct'),
    updateProduct: jasmine.createSpy('updateProduct').and.returnValue(of({})),
    deleteProduct: jasmine.createSpy('deleteProduct').and.returnValue(of(void 0))
  };

  beforeEach(async () => {
    productsApi.getProducts.calls.reset();
    await TestBed.configureTestingModule({
      imports: [ProductsComponent],
      providers: [
        provideRouter([]),
        { provide: ProductService, useValue: productsApi },
        { provide: AuthService, useValue: { logout: () => undefined } }
      ]
    }).compileComponents();
  });

  it('loads products and applies a colour filter', () => {
    const fixture = TestBed.createComponent(ProductsComponent);
    fixture.detectChanges();

    fixture.componentInstance.colour = 'Red';
    fixture.componentInstance.applyFilter();

    expect(productsApi.getProducts).toHaveBeenCalledWith(
      jasmine.objectContaining({ colour: 'Red', page: 1 })
    );
  });

  it('opens the delete dialog and confirms deletion', () => {
    const fixture = TestBed.createComponent(ProductsComponent);
    fixture.detectChanges();
    const product = fixture.componentInstance.products[0];

    fixture.componentInstance.askDelete(product);
    expect(fixture.componentInstance.pendingDelete).toEqual(product);

    fixture.componentInstance.confirmDelete();
    expect(productsApi.deleteProduct).toHaveBeenCalledWith('1');
    expect(TestBed.inject(ToastService).toasts()[0].message).toBe('Product deleted.');
  });
});
