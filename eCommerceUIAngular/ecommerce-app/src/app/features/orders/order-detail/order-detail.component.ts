import { Component, OnInit } from '@angular/core';
import { CommonModule, DatePipe } from '@angular/common';
import { RouterModule, ActivatedRoute } from '@angular/router';
import { Order } from '../../../core/models';
import { OrderService } from '../../../core/services/order.service';

@Component({
  selector: 'app-order-detail',
  standalone: true,
  imports: [CommonModule, RouterModule],  // ← fixes date pipe + null errors
  templateUrl: './order-detail.component.html'
})
export class OrderDetailComponent implements OnInit {
  order?: Order;

  constructor(
    private route: ActivatedRoute,
    private orderSvc: OrderService
  ) {}

  ngOnInit() {
    const id = +this.route.snapshot.params['id'];
    this.orderSvc.getOrder(id).subscribe((res: any) => {
      if (res.success) this.order = res.data;
    });
  }
}