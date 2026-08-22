import { HttpClient } from '@angular/common/http';
import { Service, inject } from '@angular/core';
import { Observable } from 'rxjs';

import { environment } from '../../../environments/environment';
import { SavedAd } from '../models/saved-ad.model';

/** Thin HTTP wrapper around the saved-creatives endpoints (project §3 item 8). */
@Service()
export class AdsApi {
  private readonly http = inject(HttpClient);
  private readonly baseUrl = `${environment.apiBaseUrl}/ads`;

  save(adId: string): Observable<void> {
    return this.http.post<void>(`${this.baseUrl}/${adId}/save`, null);
  }

  unsave(adId: string): Observable<void> {
    return this.http.delete<void>(`${this.baseUrl}/${adId}/save`);
  }

  getSaved(): Observable<SavedAd[]> {
    return this.http.get<SavedAd[]>(`${this.baseUrl}/saved`);
  }

  /**
   * Direct download URL for GET /api/ads/{id}/download (project item 2) --
   * not an HttpClient call, same `<a href download>` pattern as search
   * export. The backend fetches the media server-side and streams it back
   * same-origin, since the source CDN is cross-origin and browsers won't
   * honor `download` for that directly.
   */
  downloadUrl(adId: string): string {
    return `${this.baseUrl}/${adId}/download`;
  }
}
