import { SearchInputType, SearchJobStatus } from './enums.model';

export interface AdvertiserSummary {
  id: string;
  metaPageId: string;
  pageName: string;
  pageUrl: string | null;
  instagramHandle: string | null;
  country: string | null;
}

/** Mirrors AdCollectorPro.Application.Searches.SearchJobDto. */
export interface SearchJob {
  id: string;
  rawInput: string;
  inputType: SearchInputType;
  /** Comma-joined ISO country codes this search was scoped to (empty = no filter/global). */
  countryCodes: string;
  status: SearchJobStatus;
  errorMessage: string | null;
  totalAdsFound: number;
  advertiser: AdvertiserSummary | null;
  createdAt: string;
  startedAt: string | null;
  completedAt: string | null;
  /**
   * Smart caching / quota protection: true when this response was served
   * from a previously completed search for the same query + country scope
   * instead of re-running the third-party provider (0 API calls).
   */
  isCached: boolean;
  /** When the underlying data was actually last collected from the provider. Null while pending/running. */
  lastUpdatedUtc: string | null;
}

/** Request body for POST /api/searches. */
export interface CreateSearchRequest {
  query: string;
  /** Country Selector value: a single ISO code, "GCC", "GLOBAL", or omitted for the server-side default. */
  countryScope?: string;
  /** Bypasses the search cache and always re-runs the third-party provider, even if a recent cached result exists. */
  forceRefresh?: boolean;
}
