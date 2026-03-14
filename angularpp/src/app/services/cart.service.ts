import { Injectable } from '@angular/core';
import { BehaviorSubject, Observable } from 'rxjs';
import { Product } from '../models/product.model';

export interface CartItem {
  product: Product;
  quantity: number;
  subtotal: number;
}

@Injectable({
  providedIn: 'root'
})
export class CartService {
  private cartItems: CartItem[] = [];
  private cartItemsSubject = new BehaviorSubject<CartItem[]>([]);
  public cartItems$ = this.cartItemsSubject.asObservable();

  constructor() {
    this.loadCartFromStorage();
  }

  // Load cart from localStorage
  private loadCartFromStorage(): void {
    const savedCart = localStorage.getItem('cart');
    if (savedCart) {
      try {
        this.cartItems = JSON.parse(savedCart);
        this.cartItemsSubject.next(this.cartItems);
      } catch (e) {
        console.error('Error loading cart from storage:', e);
        this.cartItems = [];
      }
    }
  }

  // Save cart to localStorage
  private saveCartToStorage(): void {
    localStorage.setItem('cart', JSON.stringify(this.cartItems));
  }

  // Add item to cart
  addToCart(product: Product, quantity: number): void {
    const existingItem = this.cartItems.find(item => item.product.productId === product.productId);
    if (existingItem) {
      existingItem.quantity += quantity;
      existingItem.subtotal = existingItem.quantity * existingItem.product.price;
    } else {
      this.cartItems.push({
        product,
        quantity,
        subtotal: quantity * product.price
      });
    }
    this.saveCartToStorage();
    this.cartItemsSubject.next(this.cartItems);
  }

  // Remove item from cart
  removeFromCart(productId: number): void {
    this.cartItems = this.cartItems.filter(item => item.product.productId !== productId);
    this.saveCartToStorage();
    this.cartItemsSubject.next(this.cartItems);
  }

  // Update quantity of item in cart
  updateQuantity(productId: number, quantity: number): void {
    const item = this.cartItems.find(item => item.product.productId === productId);
    if (item) {
      item.quantity = quantity;
      item.subtotal = quantity * item.product.price;
      this.saveCartToStorage();
      this.cartItemsSubject.next(this.cartItems);
    }
  }

  // Get all cart items as observable
  getCartItems(): Observable<CartItem[]> {
    return this.cartItems$;
  }

  // Get cart total
  getCartTotal(): number {
    return this.cartItems.reduce((total, item) => total + item.subtotal, 0);
  }

  // Get cart item count
  getCartCount(): number {
    return this.cartItems.reduce((count, item) => count + item.quantity, 0);
  }

  // Clear cart
  clearCart(): void {
    this.cartItems = [];
    this.saveCartToStorage();
    this.cartItemsSubject.next(this.cartItems);
  }

  // Get cart items synchronously (for quick access)
  getCartItemsSync(): CartItem[] {
    return this.cartItems;
  }
}
