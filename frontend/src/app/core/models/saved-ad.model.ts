import { AdvertiserSummary } from './search-job.model';
import { WinningAd } from './winning-ad.model';

/** Mirrors AdCollectorPro.Application.Ads.SavedAdDto -- one row in the Saved Ads view. */
export interface SavedAd {
  savedCreativeId: string;
  savedAt: string;
  advertiser: AdvertiserSummary;
  ad: WinningAd;
}
