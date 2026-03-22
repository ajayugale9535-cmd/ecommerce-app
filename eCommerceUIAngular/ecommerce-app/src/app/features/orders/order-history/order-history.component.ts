// src/app/features/orders/order-history/order-history.component.ts
import { Component, OnInit } from '@angular/core';
import { CommonModule, DatePipe } from '@angular/common';
import { RouterModule } from '@angular/router';
import { Order } from '../../../core/models';
import { OrderService } from '../../../core/services/order.service';

@Component({
  selector: 'app-order-history',
  standalone: true,
  imports: [CommonModule, RouterModule],   // ← fixes *ngIf, *ngFor, routerLink, date pipe
  templateUrl: './order-history.component.html'
})
export class OrderHistoryComponent implements OnInit {
  orders: Order[] = [];

  constructor(private orderSvc: OrderService) {}

  ngOnInit() {
    this.orderSvc.getMyOrders().subscribe((res: any) => {
      if (res.success) this.orders = res.data;
    });
  }
}