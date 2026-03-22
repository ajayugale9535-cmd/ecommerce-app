import { Injectable } from '@angular/core';
import { BehaviorSubject } from 'rxjs';
import { CartItem, Item } from '../models';

@Injectable({ providedIn: 'root' })
export class CartService {
  private readonly CART_KEY = 'shopping_cart';

  /** Live cart state shared across components */
  cart$ = new BehaviorSubject<CartItem[]>(this.loadCart());

  /** Add item to cart or increment quantity */
  addToCart(item: Item): void {
    const cart = this.cart$.value;
    const existing = cart.find(c => c.itemID === item.itemID);

    if (existing) {
      existing.quantity++;
    } else {
      cart.push({ ...item, quantity: 1 });
    }
    this.saveCart(cart);
  }

  /** Remove one unit; remove item entirely if quantity reaches 0 */
  removeFromCart(itemID: number): void {
    const cart = this.cart$.value
      .map(c => c.itemID === itemID ? { ...c, quantity: c.quantity - 1 } : c)
      .filter(c => c.quantity > 0);
    this.saveCart(cart);
  }

  clearCart(): void {
    localStorage.removeItem(this.CART_KEY);
    this.cart$.next([]);
  }

  getTotal(): number {
    return this.cart$.value.reduce((sum, c) => sum + c.unitPrice * c.quantity, 0);
  }

  private saveCart(cart: CartItem[]): void {
    localStorage.setItem(this.CART_KEY, JSON.stringify(cart));
    this.cart$.next([...cart]);
  }

  /** Load cart from localStorage on service init */
  private loadCart(): CartItem[] {
    const stored = localStorage.getItem(this.CART_KEY);
    return stored ? JSON.parse(stored) : [];
  }
}