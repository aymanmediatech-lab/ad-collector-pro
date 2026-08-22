import { ComponentFixture, TestBed } from '@angular/core/testing';

import { DEFAULT_FILTERS } from '../../../../core/models/ad-filters.model';
import { ResultsFilterBar } from './results-filter-bar';

describe('ResultsFilterBar', () => {
  let component: ResultsFilterBar;
  let fixture: ComponentFixture<ResultsFilterBar>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [ResultsFilterBar],
    }).compileComponents();

    fixture = TestBed.createComponent(ResultsFilterBar);
    fixture.componentRef.setInput('filters', DEFAULT_FILTERS);
    component = fixture.componentInstance;
    await fixture.whenStable();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
