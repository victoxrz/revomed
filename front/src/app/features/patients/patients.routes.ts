import { Routes } from '@angular/router';

export default [
  {
    path: '',
    loadComponent: () => import('../../core/layout/layout'),
    children: [{ path: '', loadComponent: () => import('./patient-list/patient-list') }],
  },
  { path: 'create', loadComponent: () => import('./patient-create/patient-create') },
  //   { path: ':id', loadComponent: () => import('./patient-detail/patient-detail') },
] satisfies Routes;
