import { Component, inject, input, output } from '@angular/core';

import { TranslationService } from '../../../../core/services/translation.service';
import { WinningAd } from '../../../../core/models/winning-ad.model';
import { EmptyState } from '../../../../shared/components/empty-state/empty-state';
import { AdCard } from '../ad-card/ad-card';

/** Responsive grid of Top Winning Creatives (project §3 items 6-7). */
@Component({
  selector: 'app-winning-ads-grid',
  imports: [AdCard, EmptyState],
  templateUrl: './winning-ads-grid.html',
})
export class WinningAdsGrid {
  protected readonly translation = inject(TranslationService);

  readonly ads = input.required<WinningAd[]>();
  /** Dotted TranslationService keys -- defaults to the "no winning creatives" copy. */
  readonly emptyTitleKey = input('empty.noWinning.title');
  readonly emptyMessageKey = input('empty.noWinning.message');
  readonly savedChanged = output<{ adId: string; isSaved: boolean }>();
}
