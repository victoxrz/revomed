import { Routes } from '@angular/router';

export const routes: Routes = [
  { path: 'login', loadComponent: () => import('./features/accounts/login/login') },
  {
    path: 'accept-invite',
    loadComponent: () => import('./features/accounts/accept-invite/accept-invite'),
  },
  {
    path: '',
    loadComponent: () => import('./core/layout/layout'),
    children: [
      {
        path: '',
        pathMatch: 'full',
        loadComponent: () => import('./features/dashboard/dashboard'),
      },
    ],
  },
  {
    path: 'patients',
    loadChildren: () => import('./features/patients/patients.routes'),
  },
  { path: '**', redirectTo: '' },
];
