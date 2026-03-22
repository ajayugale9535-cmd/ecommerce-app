// src/app/app.routes.ts
import { Routes } from '@angular/router';
import { authGuard } from './core/guards/auth.guard';

export const routes: Routes = [
  // Default redirect to shop
  {
    path: '',
    redirectTo: 'shop',
    pathMatch: 'full'
  },

  // Auth routes (register + login)
  {
    path: 'auth',
    loadChildren: () =>
      import('./features/auth/auth.routes').then(m => m.AUTH_ROUTES)
  },

  // Shop routes (products + cart) — public
  {
    path: 'shop',
    loadChildren: () =>
      import('./features/shop/shop.routes').then(m => m.SHOP_ROUTES)
  },

  // Orders routes — protected (login required)
  {
    path: 'orders',
    canActivate: [authGuard],
    loadChildren: () =>
      import('./features/orders/orders.routes').then(m => m.ORDER_ROUTES)
  },

  // Fallback
  {
    path: '**',
    redirectTo: 'shop'
  }
];