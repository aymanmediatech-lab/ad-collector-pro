import { CreativeType } from './enums.model';

/** Mirrors AdCollectorPro.Application.Searches.WinningAdDto. */
export interface WinningAd {
  id: string;
  metaAdArchiveId: string;
  adLibraryUrl: string;
  creativeType: CreativeType;
  primaryText: string | null;
  headline: string | null;
  description: string | null;
  callToAction: string | null;
  mediaUrl: string | null;
  thumbnailUrl: string | null;
  landingPageUrl: string | null;
  country: string | null;
  /** Comma-joined [Flags] string from the API, e.g. "Facebook, Instagram" -- see parsePlatforms(). */
  platforms: string;
  startDate: string;
  endDate: string | null;
  isActive: boolean;
  runningDays: number;
  activeVariationCount: number;
  winningScore: number;
  durationScore: number;
  scaleProxyScore: number;
  signals: string[];
  isSaved: boolean;
  /** UI-only, not part of the API response -- set client-side on the Saved Ads page, which mixes ads from multiple advertisers. */
  pageName?: string;
}
