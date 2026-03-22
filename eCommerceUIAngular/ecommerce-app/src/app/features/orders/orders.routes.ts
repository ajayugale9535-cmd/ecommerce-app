// src/app/features/orders/orders.routes.ts
import { Routes } from '@angular/router';
import { OrderHistoryComponent } from './order-history/order-history.component';
import { OrderDetailComponent } from './order-detail/order-detail.component';

export const ORDER_ROUTES: Routes = [
  { path: '',    component: OrderHistoryComponent },
  { path: ':id', component: OrderDetailComponent }
];