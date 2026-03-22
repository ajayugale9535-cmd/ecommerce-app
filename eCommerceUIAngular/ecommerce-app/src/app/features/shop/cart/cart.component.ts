import { Component } from '@angular/core';
import { CommonModule } from '@angular/common';
import { RouterModule, Router } from '@angular/router';
import { CartService } from '../../../core/services/cart.service';
import { AuthService } from '../../../core/services/auth.service';
import { OrderService } from '../../../core/services/order.service';

@Component({
  selector: 'app-cart',
  standalone: true,
  imports: [CommonModule, RouterModule],
  templateUrl: './cart.component.html'
})
export class CartComponent {
  GST_RATE = 0.08;
  placing = false;
  error = '';

  constructor(
    public cartSvc: CartService,
    public auth: AuthService,
    private orderSvc: OrderService,
    private router: Router
  ) {}

  get subTotal(): number { return this.cartSvc.getTotal(); }
  get gst(): number { return +(this.subTotal * this.GST_RATE).toFixed(2); }
  get payable(): number { return +(this.subTotal + this.gst).toFixed(2); }

  checkout() {
    if (!this.auth.isLoggedIn()) {
      this.router.navigate(['/auth/login']);
      return;
    }
    this.placing = true;
    const items = this.cartSvc.cart$.value.map(c => ({
      itemID: c.itemID,
      quantity: c.quantity
    }));

    this.orderSvc.placeOrder({ items }).subscribe({
      next: (res: any) => {
        if (res.success) {
          this.cartSvc.clearCart();
          this.router.navigate(['/orders', res.data.orderID]);
        }
      },
      error: (err: any) => {
        this.error = err.error?.message || 'Checkout failed.';
        this.placing = false;
      }
    });
  }
}