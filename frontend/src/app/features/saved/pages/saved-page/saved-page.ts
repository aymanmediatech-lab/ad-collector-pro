import { HttpErrorResponse } from '@angular/common/http';
import { Component, inject, signal } from '@angular/core';
import { catchError, finalize, map, of } from 'rxjs';

import { AdsApi } from '../../../../core/services/ads-api';
import { TranslationService } from '../../../../core/services/translation.service';
import { WinningAd } from '../../../../core/models/winning-ad.model';
import { extractErrorMessage } from '../../../../core/utils/api-error.util';
import { EmptyState } from '../../../../shared/components/empty-state/empty-state';
import { LoadingSpinner } from '../../../../shared/components/loading-spinner/loading-spinner';
import { WinningAdsGrid } from '../../../search/components/winning-ads-grid/winning-ads-grid';

/**
 * Saved Ads view (project §3 item 10): revisit previously bookmarked
 * creatives across every search. Reuses WinningAdsGrid/AdCard as-is --
 * each ad is stamped with pageName client-side so cards from different
 * advertisers stay identifiable once mixed together here.
 */
@Component({
  selector: 'app-saved-page',
  imports: [WinningAdsGrid, LoadingSpinner, EmptyState],
  templateUrl: './saved-page.html',
})
export class SavedPage {
  private readonly adsApi = inject(AdsApi);
  protected readonly translation = inject(TranslationService);

  protected readonly loading = signal(true);
  protected readonly errorMessage = signal<string | null>(null);
  protected readonly ads = signal<WinningAd[]>([]);

  constructor() {
    this.load();
  }

  private load(): void {
    this.loading.set(true);
    this.errorMessage.set(null);

    this.adsApi
      .getSaved()
      .pipe(
        map((saved) => saved.map((s): WinningAd => ({ ...s.ad, pageName: s.advertiser.pageName }))),
        catchError((error: HttpErrorResponse) => {
          this.errorMessage.set(extractErrorMessage(error));
          return of<WinningAd[]>([]);
        }),
        finalize(() => this.loading.set(false)),
      )
      .subscribe((ads) => this.ads.set(ads));
  }

  protected onSavedChanged(event: { adId: string; isSaved: boolean }): void {
    // Unsaving here means "remove from this list" -- re-saving elsewhere
    // doesn't add to it until the next full reload.
    if (!event.isSaved) {
      this.ads.update((list) => list.filter((ad) => ad.id !== event.adId));
    }
  }
}
