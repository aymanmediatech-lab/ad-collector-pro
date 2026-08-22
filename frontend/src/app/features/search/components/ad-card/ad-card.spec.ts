import { provideHttpClient } from '@angular/common/http';
import { provideHttpClientTesting } from '@angular/common/http/testing';
import { ComponentFixture, TestBed } from '@angular/core/testing';

import { createMockWinningAd } from '../../../../testing/winning-ad.fixture';
import { AdCard } from './ad-card';

describe('AdCard', () => {
  let component: AdCard;
  let fixture: ComponentFixture<AdCard>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [AdCard],
      providers: [provideHttpClient(), provideHttpClientTesting()],
    }).compileComponents();

    fixture = TestBed.createComponent(AdCard);
    fixture.componentRef.setInput('ad', createMockWinningAd());
    component = fixture.componentInstance;
    await fixture.whenStable();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
