import { Component } from '@angular/core';
import { CommonModule } from '@angular/common';
import { RouterModule } from '@angular/router';
import { AuthService } from '../../core/services/auth.service';
import { CartService } from '../../core/services/cart.service';

@Component({
  selector: 'app-navbar',
  standalone: true,                          // ← must be standalone
  imports: [CommonModule, RouterModule],     // ← fixes async pipe error
  template: `
    <nav class="navbar navbar-expand-lg navbar-dark bg-dark px-3">
      <a class="navbar-brand" routerLink="/shop">eCommerce</a>
      <div class="ms-auto d-flex align-items-center gap-3">
        <a routerLink="/shop/cart" class="text-white text-decoration-none">
          Cart
          <span class="badge bg-danger rounded-pill"
                *ngIf="(cartSvc.cart$ | async)?.length">
            {{ (cartSvc.cart$ | async)?.length }}
          </span>
        </a>
        <ng-container *ngIf="auth.isLoggedIn(); else guestLinks">
          <a routerLink="/orders" class="text-white text-decoration-none">My Orders</a>
          <button class="btn btn-sm btn-outline-light"
                  (click)="auth.logout()">Sign Out</button>
        </ng-container>
        <ng-template #guestLinks>
          <a routerLink="/auth/login"
             class="btn btn-sm btn-outline-light">Sign In</a>
          <a routerLink="/auth/register"
             class="btn btn-sm btn-primary">Register</a>
        </ng-template>
      </div>
    </nav>
  `
})
export class NavbarComponent {
  constructor(public auth: AuthService, public cartSvc: CartService) {}
}