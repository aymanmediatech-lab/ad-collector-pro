import { Component, computed, inject, input, output, signal } from '@angular/core';

import { AdsApi } from '../../../../core/services/ads-api';
import { TranslationService } from '../../../../core/services/translation.service';
import { AdPlatformName, parsePlatforms, platformLabel } from '../../../../core/models/enums.model';
import { WinningAd } from '../../../../core/models/winning-ad.model';
import { ScoreBadge } from '../../../../shared/components/score-badge/score-badge';
import { AdCopyViewer } from '../ad-copy-viewer/ad-copy-viewer';

/**
 * One "potential winning creative" card (project §3 item 7, §19). Shows the
 * signals that explain the ranking (WinningScore, running days, scale
 * proxy) alongside the creative preview, so the user can see *why* an ad
 * ranked highly without opening it. Also owns the save/unsave bookmark
 * (project §3 item 8).
 */
@Component({
  selector: 'app-ad-card',
  imports: [ScoreBadge, AdCopyViewer],
  templateUrl: './ad-card.html',
})
export class AdCard {
  private readonly adsApi = inject(AdsApi);
  protected readonly translation = inject(TranslationService);

  readonly ad = input.required<WinningAd>();
  /** Only set on the Saved Ads page, where cards from different advertisers are mixed together. */
  readonly pageName = input<string | null>(null);
  /** Fires after a successful save/unsave -- lets a parent list (e.g. Saved Ads) drop the card immediately on unsave. */
  readonly savedChanged = output<{ adId: string; isSaved: boolean }>();

  protected readonly copyViewerOpen = signal(false);
  protected readonly savePending = signal(false);

  // Local override, applied once the save/unsave request succeeds: null
  // means "trust the ad() input's isSaved". Waiting for the response (rather
  // than flipping immediately) avoids a flicker back to the old state if the
  // request fails -- these calls are fast/idempotent, so the delay is negligible.
  private readonly savedOverride = signal<boolean | null>(null);
  protected readonly isSaved = computed(() => this.savedOverride() ?? this.ad().isSaved);

  protected readonly platforms = computed<AdPlatformName[]>(() => parsePlatforms(this.ad().platforms));

  protected readonly platformLabel = platformLabel;

  protected readonly copyPreview = computed(() => {
    const ad = this.ad();
    return ad.primaryText ?? ad.headline ?? ad.description ?? this.translation.t('adCard.noCopy');
  });

  protected readonly hasMedia = computed(() => !!(this.ad().mediaUrl || this.ad().thumbnailUrl));

  protected readonly variationLabel = computed(() =>
    this.translation.t(this.ad().activeVariationCount === 1 ? 'adCard.variation' : 'adCard.variations'),
  );

  /** Server-proxied download (project item 2) -- see AdsApi.downloadUrl for why this can't be a direct CDN link. */
  protected readonly downloadUrl = computed(() => this.adsApi.downloadUrl(this.ad().id));

  protected toggleSaved(): void {
    if (this.savePending()) {
      return;
    }

    const adId = this.ad().id;
    const nextSaved = !this.isSaved();
    this.savePending.set(true);

    const request$ = nextSaved ? this.adsApi.save(adId) : this.adsApi.unsave(adId);

    request$.subscribe({
      next: () => {
        this.savedOverride.set(nextSaved);
        this.savePending.set(false);
        this.savedChanged.emit({ adId, isSaved: nextSaved });
      },
      error: () => {
        // Leave the toggle where it was -- optimistic update never applied.
        this.savePending.set(false);
      },
    });
  }
}
