import { TestBed } from '@angular/core/testing';
import { provideHttpClient } from '@angular/common/http';
import { provideHttpClientTesting, HttpTestingController } from '@angular/common/http/testing';
import { ProductService } from './product.service';

describe('ProductService', () => {
  let service: ProductService;
  let http: HttpTestingController;

  beforeEach(() => {
    TestBed.configureTestingModule({
      providers: [provideHttpClient(), provideHttpClientTesting()]
    });
    service = TestBed.inject(ProductService);
    http = TestBed.inject(HttpTestingController);
  });

  afterEach(() => http.verify());

  it('sends colour, search, and paging filters', () => {
    service.getProducts({ colour: 'Red', search: 'tee', page: 1, pageSize: 5 }).subscribe();

    const request = http.expectOne(
      (req) =>
        req.url === 'http://localhost:5106/api/products' &&
        req.params.get('colour') === 'Red' &&
        req.params.get('search') === 'tee' &&
        req.params.get('page') === '1'
    );

    expect(request.request.params.get('pageSize')).toBe('5');
    request.flush({ items: [], page: 1, pageSize: 5, totalCount: 0 });
  });

  it('updates and deletes a product by id', () => {
    service.updateProduct('abc', { name: 'Hat', colour: 'Red', price: 10, description: null }).subscribe();
    http.expectOne('http://localhost:5106/api/products/abc').flush({});

    service.deleteProduct('abc').subscribe();
    const request = http.expectOne('http://localhost:5106/api/products/abc');
    expect(request.request.method).toBe('DELETE');
    request.flush(null);
  });
});
