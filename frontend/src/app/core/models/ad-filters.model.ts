/** Mirrors AdCollectorPro.Application.Searches.MediaTypeFilter (serialized as a string). */
export type MediaTypeFilter = 'All' | 'Video' | 'Image';

/** Mirrors AdCollectorPro.Application.Searches.WinningAdsSortBy (serialized as a string). */
export type WinningAdsSortBy = 'WinningScore' | 'RunningDays' | 'ActiveVariationCount' | 'StartDate';

export interface ResultsFilters {
  minDays: number;
  mediaType: MediaTypeFilter;
  sortBy: WinningAdsSortBy;
}

export const DEFAULT_FILTERS: ResultsFilters = {
  minDays: 60,
  mediaType: 'All',
  sortBy: 'WinningScore',
};

export interface MinDaysOption {
  value: number;
  /** Dotted key into TranslationService. */
  labelKey: string;
}

export const MIN_DAYS_OPTIONS: readonly MinDaysOption[] = [
  { value: 0, labelKey: 'filters.minDays.0' },
  { value: 7, labelKey: 'filters.minDays.7' },
  { value: 14, labelKey: 'filters.minDays.14' },
  { value: 30, labelKey: 'filters.minDays.30' },
  { value: 60, labelKey: 'filters.minDays.60' },
];

export interface MediaTypeTab {
  value: MediaTypeFilter;
  /** Dotted key into TranslationService. */
  labelKey: string;
}

export const MEDIA_TYPE_TABS: readonly MediaTypeTab[] = [
  { value: 'All', labelKey: 'filters.media.all' },
  { value: 'Video', labelKey: 'filters.media.video' },
  { value: 'Image', labelKey: 'filters.media.image' },
];

export interface SortByOption {
  value: WinningAdsSortBy;
  /** Dotted key into TranslationService. */
  labelKey: string;
}

export const SORT_BY_OPTIONS: readonly SortByOption[] = [
  { value: 'WinningScore', labelKey: 'filters.sort.WinningScore' },
  { value: 'RunningDays', labelKey: 'filters.sort.RunningDays' },
  { value: 'ActiveVariationCount', labelKey: 'filters.sort.ActiveVariationCount' },
  { value: 'StartDate', labelKey: 'filters.sort.StartDate' },
];
