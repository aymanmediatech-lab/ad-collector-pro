// Production API origin -- set at deploy time (project §23: configuration
// through environment, never hardcoded secrets/URLs baked in for good, but
// the public API base URL itself is fine to ship in the bundle).
export const environment = {
  production: true,
  apiBaseUrl: '/api',
};
