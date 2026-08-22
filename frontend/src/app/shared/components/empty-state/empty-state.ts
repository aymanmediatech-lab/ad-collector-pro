import { Component, input, output } from '@angular/core';

@Component({
  selector: 'app-empty-state',
  imports: [],
  templateUrl: './empty-state.html',
})
export class EmptyState {
  readonly icon = input<'search' | 'inbox' | 'alert'>('inbox');
  readonly title = input.required<string>();
  readonly message = input<string>('');
  /** Optional fallback action (e.g. "Show All Ads" when the 60+ day filter finds nothing). */
  readonly actionLabel = input<string | null>(null);
  readonly action = output<void>();
}
