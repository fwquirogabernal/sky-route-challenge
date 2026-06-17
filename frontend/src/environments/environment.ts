/**
 * Production / default environment.
 * `ng build` (default configuration) uses this file. At deploy time, set `apiBaseUrl` to the
 * real backend origin. The development build swaps this for `environment.development.ts`.
 */
export const environment = {
  production: true,
  apiBaseUrl: 'https://api.skyroute.example',
};
