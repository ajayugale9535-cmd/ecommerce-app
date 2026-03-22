import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';

import { RouterModule, Router } from '@angular/router';
import { Item } from '../../../core/models';
import { ItemService } from '../../../core/services/item.service';
import { CartService } from '../../../core/services/cart.service';
import { AuthService } from '../../../core/services/auth.service';

@Component({
  selector: 'app-product-list',
  standalone: true,
  imports: [CommonModule, RouterModule],
  templateUrl: './product-list.component.html'
})
export class ProductListComponent implements OnInit {
  items: Item[] = [];
  cartCount = 0;
  addedItem: number | null = null;

  constructor(
    private itemSvc: ItemService,
    public cartSvc: CartService,
    public auth: AuthService,
     private router: Router  
  ) {}

  ngOnInit() {
    this.itemSvc.getAll().subscribe((res: any) => {
      if (res.success) this.items = res.data;
    });

    this.cartSvc.cart$.subscribe(cart =>
      this.cartCount = cart.reduce((sum, c) => sum + c.quantity, 0)
    );
  }

  addToCart(item: Item) {
    this.cartSvc.addToCart(item);
    this.addedItem = item.itemID;
    setTimeout(() => this.addedItem = null, 1200);
  }
    goToCart() {
    this.router.navigate(['/shop/cart']);
  }
}