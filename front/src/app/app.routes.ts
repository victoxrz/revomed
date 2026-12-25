import { Routes } from '@angular/router';

export const routes: Routes = [
  {
    path: 'patients/create', // must stay above the dashboard layout, or ':id' matches "create"
    loadComponent: () => import('./features/patients/patient-create/patient-create'),
  },
  {
    path: '',
    loadComponent: () => import('./core/dashboard-layout/dashboard-layout'),
    children: [
      {
        path: '',
        pathMatch: 'full',
        loadComponent: () => import('./features/dashboard/dashboard'),
      },
      {
        path: 'patients',
        loadChildren: () => import('./features/patients/patients.routes'),
      },
    ],
  },
  {
    path: '',
    loadComponent: () => import('./core/auth-layout/auth-layout'),
    children: [
      { path: 'login', loadComponent: () => import('./features/accounts/login/login') },
      {
        path: 'accept-invite',
        loadComponent: () => import('./features/accounts/accept-invite/accept-invite'),
      },
    ],
  },
  { path: '**', redirectTo: '' },
];
