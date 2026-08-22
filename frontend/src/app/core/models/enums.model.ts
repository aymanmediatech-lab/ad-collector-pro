/**
 * String literal unions mirroring the backend's enums (serialized as
 * strings by the API -- see AdCollectorPro.API/Program.cs
 * JsonStringEnumConverter). Keep in sync with AdCollectorPro.Domain.Enums.
 */

export type SearchJobStatus = 'Pending' | 'Running' | 'Completed' | 'Failed' | 'Cancelled';

export type SearchInputType = 'Unknown' | 'PageName' | 'PageId' | 'FacebookUrl' | 'InstagramHandle';

export type CreativeType = 'Unknown' | 'Image' | 'Video' | 'Carousel' | 'Text';

/** AdPlatform is a [Flags] enum on the backend, serialized as a comma-joined string, e.g. "Facebook, Instagram". */
export type AdPlatformName = 'Facebook' | 'Instagram' | 'Messenger' | 'AudienceNetwork' | 'Threads';

export function parsePlatforms(platforms: string): AdPlatformName[] {
  if (!platforms || platforms === 'None') {
    return [];
  }
  return platforms.split(',').map((p) => p.trim() as AdPlatformName);
}

const PLATFORM_LABELS: Record<AdPlatformName, string> = {
  Facebook: 'Facebook',
  Instagram: 'Instagram',
  Messenger: 'Messenger',
  AudienceNetwork: 'Audience Network',
  Threads: 'Threads',
};

export function platformLabel(platform: AdPlatformName): string {
  return PLATFORM_LABELS[platform] ?? platform;
}
