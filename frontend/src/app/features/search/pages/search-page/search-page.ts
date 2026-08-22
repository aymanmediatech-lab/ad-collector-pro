import { HttpErrorResponse } from '@angular/common/http';
import { Component, computed, inject, signal } from '@angular/core';
import { catchError, finalize, of, switchMap } from 'rxjs';

import { DEFAULT_FILTERS, ResultsFilters } from '../../../../core/models/ad-filters.model';
import { SearchApi } from '../../../../core/services/search-api';
import { TranslationService } from '../../../../core/services/translation.service';
import { SearchJob } from '../../../../core/models/search-job.model';
import { WinningAd } from '../../../../core/models/winning-ad.model';
import { extractErrorMessage } from '../../../../core/utils/api-error.util';
import { EmptyState } from '../../../../shared/components/empty-state/empty-state';
import { SkeletonGrid } from '../../../../shared/components/skeleton-grid/skeleton-grid';
import { ResultsFilterBar } from '../../components/results-filter-bar/results-filter-bar';
import { SearchBar, SearchSubmitted } from '../../components/search-bar/search-bar';
import { StatsBar } from '../../components/stats-bar/stats-bar';
import { WinningAdsGrid } from '../../components/winning-ads-grid/winning-ads-grid';

/**
 * Search page (project §19 user journey: enter competitor -> search ->
 * analyze -> see Top Winning Creatives). Owns the request lifecycle with
 * Signals for UI state; RxJS stays at the HTTP boundary where it earns its
 * keep (chaining create -> fetch results, cancellation-safe via switchMap).
 */
@Component({
  selector: 'app-search-page',
  imports: [SearchBar, WinningAdsGrid, EmptyState, SkeletonGrid, ResultsFilterBar, StatsBar],
  templateUrl: './search-page.html',
})
export class SearchPage {
  private readonly searchApi = inject(SearchApi);
  protected readonly translation = inject(TranslationService);

  /**
   * True while a "collect and score" pass is in flight -- covers both a
   * fresh search and a Force Refresh, since both replace the results with a
   * brand-new provider call and show the same skeleton grid. Filter changes
   * use filtersLoading instead, since the search itself already ran.
   */
  protected readonly loading = signal(false);
  /** True only while that in-flight pass was specifically triggered by the Force Refresh button -- lets the button itself swap to a spinner/label without needing a second loading takeover. */
  protected readonly forceRefreshing = signal(false);
  protected readonly filtersLoading = signal(false);
  protected readonly errorMessage = signal<string | null>(null);
  protected readonly job = signal<SearchJob | null>(null);
  protected readonly winningAds = signal<WinningAd[]>([]);
  protected readonly filters = signal<ResultsFilters>(DEFAULT_FILTERS);

  // Remembers the last submitted query/scope so "Force Refresh" can re-run
  // the exact same search with forceRefresh: true, without the user having
  // to retype anything.
  private lastQuery: string | null = null;
  private lastCountryScope: string | undefined = undefined;

  protected readonly cachedHoursAgo = computed(() => {
    const currentJob = this.job();
    if (!currentJob?.isCached || !currentJob.lastUpdatedUtc) {
      return null;
    }
    const ms = Date.now() - new Date(currentJob.lastUpdatedUtc).getTime();
    return Math.max(0, Math.floor(ms / (1000 * 60 * 60)));
  });

  protected onSearch({ query, countryScope }: SearchSubmitted): void {
    this.runSearch(query, countryScope, false);
  }

  protected onForceRefresh(): void {
    if (!this.lastQuery || this.loading() || this.forceRefreshing()) {
      return;
    }
    this.runSearch(this.lastQuery, this.lastCountryScope, true);
  }

  private runSearch(query: string, countryScope: string | undefined, forceRefresh: boolean): void {
    this.lastQuery = query;
    this.lastCountryScope = countryScope;

    this.filters.set(DEFAULT_FILTERS);
    this.loading.set(true);
    if (forceRefresh) {
      this.forceRefreshing.set(true);
    }
    this.errorMessage.set(null);
    this.job.set(null);
    this.winningAds.set([]);

    this.searchApi
      .createSearch(query, countryScope, forceRefresh)
      .pipe(
        switchMap((job) => {
          this.job.set(job);

          if (job.status === 'Failed') {
            // The pipeline ran but couldn't resolve/collect (e.g. advertiser
            // not found) -- surfaced via job.errorMessage in the template,
            // not a WinningAd list.
            return of<WinningAd[]>([]);
          }

          return this.searchApi.getWinningAds(job.id, this.filters());
        }),
        catchError((error: HttpErrorResponse) => {
          this.errorMessage.set(extractErrorMessage(error));
          return of<WinningAd[]>([]);
        }),
        finalize(() => {
          this.loading.set(false);
          this.forceRefreshing.set(false);
        }),
      )
      .subscribe((ads) => this.winningAds.set(ads));
  }

  protected onFiltersChanged(filters: ResultsFilters): void {
    this.filters.set(filters);
    this.refetchWinningAds();
  }

  /** Empty-state fallback: widen straight to "All (0+ days)" so the user sees every collected ad. */
  protected onShowAllAds(): void {
    this.onFiltersChanged({ ...this.filters(), minDays: 0 });
  }

  protected exportUrl(jobId: string, format: 'csv' | 'json'): string {
    return this.searchApi.getExportUrl(jobId, format, this.filters());
  }

  private refetchWinningAds(): void {
    const currentJob = this.job();
    if (!currentJob || currentJob.status === 'Failed') {
      return;
    }

    this.filtersLoading.set(true);
    this.searchApi
      .getWinningAds(currentJob.id, this.filters())
      .pipe(
        catchError((error: HttpErrorResponse) => {
          this.errorMessage.set(extractErrorMessage(error));
          return of<WinningAd[]>([]);
        }),
        finalize(() => this.filtersLoading.set(false)),
      )
      .subscribe((ads) => this.winningAds.set(ads));
  }
}
