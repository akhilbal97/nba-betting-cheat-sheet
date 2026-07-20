import { Routes } from '@angular/router';

export const routes: Routes = [
  {
    path: '',
    loadComponent: () => import('./features/home/home.component').then((m) => m.HomeComponent),
  },
  {
    path: 'games/:id',
    loadComponent: () =>
      import('./features/game-sheet/game-sheet.component').then((m) => m.GameSheetComponent),
  },
  {
    path: '**',
    redirectTo: '',
  },
];
