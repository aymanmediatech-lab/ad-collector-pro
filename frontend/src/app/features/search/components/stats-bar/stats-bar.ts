import { Component, computed, inject, input } from '@angular/core';

import { TranslationService } from '../../../../core/services/translation.service';
import { WinningAd } from '../../../../core/models/winning-ad.model';

/** Quick stats strip above the results grid (project item 3): total ads, video/image split, longest running. */
@Component({
  selector: 'app-stats-bar',
  imports: [],
  templateUrl: './stats-bar.html',
})
export class StatsBar {
  protected readonly translation = inject(TranslationService);

  readonly ads = input.required<WinningAd[]>();

  protected readonly totalAds = computed(() => this.ads().length);

  protected readonly videoCount = computed(() => this.ads().filter((ad) => ad.creativeType === 'Video').length);

  protected readonly imageCount = computed(() => this.ads().filter((ad) => ad.creativeType === 'Image').length);

  protected readonly topRunningDays = computed(() => this.ads().reduce((max, ad) => Math.max(max, ad.runningDays), 0));
}
