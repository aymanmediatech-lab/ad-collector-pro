import { Component, inject, input, output } from '@angular/core';
import { FormControl, ReactiveFormsModule, Validators } from '@angular/forms';

import { COUNTRY_SCOPE_OPTIONS } from '../../../../core/models/country-scope.model';
import { TranslationService } from '../../../../core/services/translation.service';

export interface SearchSubmitted {
  query: string;
  countryScope: string;
}

/** Quick-search chips shown under the search dock -- popular brands to try with one click. */
const QUICK_SUGGESTIONS: readonly string[] = ['Talabix', 'Noon', 'Safkaat', 'Talabat', 'Amazon'];

/**
 * Search input bar (project §3 item 1 / §9), with a Country Selector next
 * to it -- the search is always scoped to a market, since the underlying
 * data provider is market-specific (Egypt/GCC, see CountryScopes on the
 * backend). Presentational + form validation only -- the parent page owns
 * what happens with a submitted query. Server-side validation
 * (FluentValidation on CreateSearchRequest) is the source of truth, this is
 * just fast client-side feedback.
 */
@Component({
  selector: 'app-search-bar',
  imports: [ReactiveFormsModule],
  templateUrl: './search-bar.html',
})
export class SearchBar {
  protected readonly translation = inject(TranslationService);

  readonly loading = input(false);
  readonly search = output<SearchSubmitted>();

  protected readonly countryOptions = COUNTRY_SCOPE_OPTIONS;
  protected readonly quickSuggestions = QUICK_SUGGESTIONS;

  protected readonly queryControl = new FormControl('', {
    nonNullable: true,
    validators: [Validators.required, Validators.maxLength(512)],
  });

  protected readonly countryScopeControl = new FormControl('', { nonNullable: true });

  protected onSubmit(event: SubmitEvent): void {
    // (ngSubmit) needs FormsModule's NgForm directive to exist on the form
    // for its automatic preventDefault(); this project only pulls in
    // ReactiveFormsModule, so the native "submit" event is handled
    // directly instead -- otherwise the browser does a real full-page
    // form POST/reload and the query is lost before onSearch ever runs.
    event.preventDefault();
    this.submit();
  }

  /** Fills the query field with a suggestion chip and submits immediately. */
  protected useSuggestion(value: string): void {
    if (this.loading()) {
      return;
    }
    this.queryControl.setValue(value);
    this.submit();
  }

  private submit(): void {
    if (this.loading()) {
      return;
    }

    this.queryControl.markAsTouched();
    if (this.queryControl.invalid) {
      return;
    }

    this.search.emit({
      query: this.queryControl.value.trim(),
      countryScope: this.countryScopeControl.value,
    });
  }
}
