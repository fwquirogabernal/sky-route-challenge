import { InjectionToken } from '@angular/core';

/** Base URL of the SkyRoute backend API. Provided in app.config; swap per environment. */
export const API_BASE_URL = new InjectionToken<string>('API_BASE_URL');
