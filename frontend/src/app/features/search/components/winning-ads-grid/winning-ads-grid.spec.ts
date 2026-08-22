import { provideHttpClient } from '@angular/common/http';
import { provideHttpClientTesting } from '@angular/common/http/testing';
import { ComponentFixture, TestBed } from '@angular/core/testing';

import { createMockWinningAd } from '../../../../testing/winning-ad.fixture';
import { WinningAdsGrid } from './winning-ads-grid';

describe('WinningAdsGrid', () => {
  let component: WinningAdsGrid;
  let fixture: ComponentFixture<WinningAdsGrid>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [WinningAdsGrid],
      providers: [provideHttpClient(), provideHttpClientTesting()],
    }).compileComponents();

    fixture = TestBed.createComponent(WinningAdsGrid);
    fixture.componentRef.setInput('ads', [createMockWinningAd()]);
    component = fixture.componentInstance;
    await fixture.whenStable();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });

  it('shows an empty state with no ads', async () => {
    fixture.componentRef.setInput('ads', []);
    await fixture.whenStable();
    const text = (fixture.nativeElement as HTMLElement).textContent ?? '';
    expect(text).toContain('No winning creatives found');
  });
});
