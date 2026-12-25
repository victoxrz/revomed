import { Routes } from '@angular/router';

export default [
  { path: '', loadComponent: () => import('./patient-list/patient-list') },
  { path: ':id', loadComponent: () => import('./patient-detail/patient-detail') },
] satisfies Routes;
