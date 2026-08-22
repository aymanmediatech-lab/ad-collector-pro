import { Component, inject, input, output } from '@angular/core';

import {
  MEDIA_TYPE_TABS,
  MIN_DAYS_OPTIONS,
  MediaTypeFilter,
  ResultsFilters,
  SORT_BY_OPTIONS,
  WinningAdsSortBy,
} from '../../../../core/models/ad-filters.model';
import { TranslationService } from '../../../../core/services/translation.service';

/**
 * Min Days / Media Type / Sort By controls above the results grid (project
 * item 1). Fully controlled -- the parent page owns the actual filter
 * state and passes it back in as `filters`; this component only emits
 * what changed.
 */
@Component({
  selector: 'app-results-filter-bar',
  imports: [],
  templateUrl: './results-filter-bar.html',
})
export class ResultsFilterBar {
  protected readonly translation = inject(TranslationService);

  readonly filters = input.required<ResultsFilters>();
  readonly filtersChanged = output<ResultsFilters>();

  protected readonly minDaysOptions = MIN_DAYS_OPTIONS;
  protected readonly mediaTypeTabs = MEDIA_TYPE_TABS;
  protected readonly sortByOptions = SORT_BY_OPTIONS;

  protected onMinDaysChange(value: string): void {
    this.filtersChanged.emit({ ...this.filters(), minDays: Number(value) });
  }

  protected onMediaTypeChange(mediaType: MediaTypeFilter): void {
    this.filtersChanged.emit({ ...this.filters(), mediaType });
  }

  protected onSortByChange(value: string): void {
    this.filtersChanged.emit({ ...this.filters(), sortBy: value as WinningAdsSortBy });
  }
}
