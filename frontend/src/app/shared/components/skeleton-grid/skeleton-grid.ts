import { Component, computed, input } from '@angular/core';

import { SkeletonCard } from '../skeleton-card/skeleton-card';

/** Grid of shimmer cards shown while a search is loading (project item 3), matching the results grid layout. */
@Component({
  selector: 'app-skeleton-grid',
  imports: [SkeletonCard],
  templateUrl: './skeleton-grid.html',
})
export class SkeletonGrid {
  readonly count = input(8);
  protected readonly placeholders = computed(() => Array.from({ length: this.count() }, (_, i) => i));
}
