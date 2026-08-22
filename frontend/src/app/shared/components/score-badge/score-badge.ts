import { DecimalPipe } from '@angular/common';
import { Component, computed, input } from '@angular/core';

/**
 * Colors itself from the 0-100 WinningScore -- purely presentational, no
 * business logic (the score itself is always computed server-side by
 * WinningScoreCalculator, per project §4).
 */
@Component({
  selector: 'app-score-badge',
  imports: [DecimalPipe],
  templateUrl: './score-badge.html',
})
export class ScoreBadge {
  readonly score = input.required<number>();

  protected readonly tier = computed<'high' | 'medium' | 'low'>(() => {
    const value = this.score();
    if (value >= 80) return 'high';
    if (value >= 50) return 'medium';
    return 'low';
  });

  protected readonly tierClasses = computed(() => {
    switch (this.tier()) {
      case 'high':
        return 'bg-gradient-to-br from-emerald-400 to-teal-600 text-white shadow-emerald-500/30';
      case 'medium':
        return 'bg-gradient-to-br from-amber-400 to-orange-500 text-white shadow-amber-500/30';
      default:
        return 'bg-gradient-to-br from-slate-400 to-slate-600 text-white shadow-slate-500/20';
    }
  });
}
