import { Routes } from '@angular/router';

export const routes: Routes = [
  {
    path: '',
    pathMatch: 'full',
    redirectTo: 'dashboard',
  },
  {
    path: 'dashboard',
    loadComponent: () =>
      import('./features/dashboard/dashboard').then((module) => module.DashboardComponent),
  },
  {
    path: 'students',
    loadComponent: () =>
      import('./features/students/students').then((module) => module.StudentsComponent),
  },
  {
    path: 'subjects',
    loadComponent: () =>
      import('./features/subjects/subjects').then((module) => module.SubjectsComponent),
  },
  {
    path: 'marks',
    loadComponent: () => import('./features/marks/marks').then((module) => module.MarksComponent),
  },
  {
    path: '**',
    redirectTo: 'dashboard',
  },
];
