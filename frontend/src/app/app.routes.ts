import { Routes } from '@angular/router';

export const routes: Routes = [
  {
    path: '',
    loadComponent: () =>
      import('./features/flight-search/search-page').then((m) => m.SearchPage),
    title: 'SkyRoute — Search flights',
  },
  {
    path: 'booking',
    loadComponent: () =>
      import('./features/booking/booking-page').then((m) => m.BookingPage),
    title: 'SkyRoute — Book flight',
  },
  { path: '**', redirectTo: '' },
];
