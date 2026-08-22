import { provideHttpClient } from '@angular/common/http';
import { provideHttpClientTesting } from '@angular/common/http/testing';
import { TestBed } from '@angular/core/testing';

import { AdsApi } from './ads-api';

describe('AdsApi', () => {
  let service: AdsApi;

  beforeEach(() => {
    TestBed.configureTestingModule({
      providers: [provideHttpClient(), provideHttpClientTesting()],
    });
    service = TestBed.inject(AdsApi);
  });

  it('should be created', () => {
    expect(service).toBeTruthy();
  });
});
