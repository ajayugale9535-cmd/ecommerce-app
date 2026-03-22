import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { environment } from '../../../environments/environment';

@Injectable({ providedIn: 'root' })
export class OrderService {
  constructor(private http: HttpClient) {}

  placeOrder(data: any) {
    return this.http.post<any>(`${environment.apiUrl}/orders`, data);
  }

  getMyOrders() {
    return this.http.get<any>(`${environment.apiUrl}/orders`);
  }

  getOrder(id: number) {
    return this.http.get<any>(`${environment.apiUrl}/orders/${id}`);
  }
}