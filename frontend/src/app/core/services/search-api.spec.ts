import { provideHttpClient } from '@angular/common/http';
import { provideHttpClientTesting } from '@angular/common/http/testing';
import { TestBed } from '@angular/core/testing';

import { SearchApi } from './search-api';

describe('SearchApi', () => {
  let service: SearchApi;

  beforeEach(() => {
    TestBed.configureTestingModule({
      providers: [provideHttpClient(), provideHttpClientTesting()],
    });
    service = TestBed.inject(SearchApi);
  });

  it('should be created', () => {
    expect(service).toBeTruthy();
  });
});
