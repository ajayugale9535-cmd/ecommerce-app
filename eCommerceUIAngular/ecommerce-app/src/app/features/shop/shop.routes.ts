// src/app/features/shop/shop.routes.ts
import { Routes } from '@angular/router';
import { ProductListComponent } from './product-list/product-list.component';
import { CartComponent } from './cart/cart.component';

export const SHOP_ROUTES: Routes = [
  { path: '',     component: ProductListComponent },
  { path: 'cart', component: CartComponent }
];