import { HttpClient } from '@angular/common/http';
import { Service, inject } from '@angular/core';
import { Observable } from 'rxjs';

import { environment } from '../../../environments/environment';
import { ResultsFilters } from '../models/ad-filters.model';
import { CreateSearchRequest, SearchJob } from '../models/search-job.model';
import { WinningAd } from '../models/winning-ad.model';

/**
 * Thin HTTP wrapper around the search pipeline endpoints
 * (POST /api/searches, GET /api/searches/{id}, GET /api/searches/{id}/winning-ads).
 * No business logic here -- just request/response shape, matching the
 * backend's own "thin API layer" principle on the frontend side.
 */
@Service()
export class SearchApi {
  private readonly http = inject(HttpClient);
  private readonly baseUrl = `${environment.apiBaseUrl}/searches`;

  createSearch(query: string, countryScope?: string, forceRefresh = false): Observable<SearchJob> {
    const body: CreateSearchRequest = { query, countryScope, forceRefresh };
    return this.http.post<SearchJob>(this.baseUrl, body);
  }

  getSearchById(id: string): Observable<SearchJob> {
    return this.http.get<SearchJob>(`${this.baseUrl}/${id}`);
  }

  getWinningAds(id: string, filters: ResultsFilters, top = 24): Observable<WinningAd[]> {
    return this.http.get<WinningAd[]>(`${this.baseUrl}/${id}/winning-ads`, {
      params: {
        top,
        minDays: filters.minDays,
        mediaType: filters.mediaType,
        sortBy: filters.sortBy,
      },
    });
  }

  /**
   * Direct download URL for GET /api/searches/{id}/export -- not an
   * HttpClient call. The template binds this straight to an `<a href
   * download>` so the browser handles the file save natively; no CORS
   * preflight or blob juggling needed for a plain GET file response.
   * Exports exactly what's currently filtered/sorted on screen.
   */
  getExportUrl(id: string, format: 'csv' | 'json', filters: ResultsFilters): string {
    const params = new URLSearchParams({
      format,
      minDays: String(filters.minDays),
      mediaType: filters.mediaType,
      sortBy: filters.sortBy,
    });
    return `${this.baseUrl}/${id}/export?${params.toString()}`;
  }
}
