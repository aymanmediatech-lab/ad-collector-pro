import { WinningAd } from '../core/models/winning-ad.model';

/** Test-only factory for a WinningAd, matching the shape WinningAdDto serializes to. */
export function createMockWinningAd(overrides: Partial<WinningAd> = {}): WinningAd {
  return {
    id: 'ad-1',
    metaAdArchiveId: 'mock-ad-0001',
    adLibraryUrl: 'https://www.facebook.com/ads/library/?id=mock-ad-0001',
    creativeType: 'Video',
    primaryText: 'This is why 40,000+ people switched chargers.',
    headline: '#1 Rated Charging Stand',
    description: null,
    callToAction: 'Shop Now',
    mediaUrl: 'https://cdn.example.com/mock/ad-0001.mp4',
    thumbnailUrl: 'https://cdn.example.com/mock/ad-0001-thumb.jpg',
    landingPageUrl: 'https://example.com/products/charging-stand',
    country: 'US',
    platforms: 'Facebook, Instagram',
    startDate: '2026-03-27',
    endDate: null,
    isActive: true,
    runningDays: 143,
    activeVariationCount: 12,
    winningScore: 79.66,
    durationScore: 79.44,
    scaleProxyScore: 80,
    signals: ['Long-running: active for 143 days (>= 60-day threshold).', 'Scale proxy: 12 active variations detected.'],
    isSaved: false,
    ...overrides,
  };
}
