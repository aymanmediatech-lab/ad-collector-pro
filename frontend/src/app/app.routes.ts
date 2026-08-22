import { Routes } from '@angular/router';

export const routes: Routes = [
  {
    path: '',
    loadComponent: () => import('./features/search/pages/search-page/search-page').then((m) => m.SearchPage),
    title: 'Ad Collector Pro',
  },
  {
    path: 'saved',
    loadComponent: () => import('./features/saved/pages/saved-page/saved-page').then((m) => m.SavedPage),
    title: 'Saved Ads · Ad Collector Pro',
  },
];
