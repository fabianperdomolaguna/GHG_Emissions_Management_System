import { Routes } from '@angular/router';

export const routes: Routes = [
  {
    path: '',
    pathMatch: 'full',
    redirectTo: 'companies',
  },
  {
    path: 'companies',
    loadComponent: () => import('@features/companies/companies.page').then((m) => m.CompaniesPage),
    title: 'Companies — CEM',
  },
  {
    path: '**',
    redirectTo: 'companies',
  },
];
