import { Injectable } from '@angular/core';
import { BehaviorSubject, Observable } from 'rxjs';
import { Product } from './product.service';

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
  private cartSubject = new BehaviorSubject<CartItem[]>([]);
  
  constructor() {
    this.loadCart();
  }

  // Get cart items as observable
  getCartItems(): Observable<CartItem[]> {
    return this.cartSubject.asObservable();
  }

  // Get current cart items
  getCurrentCartItems(): CartItem[] {
    return this.cartItems;
  }

  // Add item to cart
  addToCart(product: Product, quantity: number): void {
    const existingItem = this.cartItems.find(item => item.product.productId === product.productId);
    
    if (existingItem) {
      existingItem.quantity += quantity;
      existingItem.subtotal = existingItem.product.price * existingItem.quantity;
    } else {
      this.cartItems.push({
        product,
        quantity,
        subtotal: product.price * quantity
      });
    }
    
    this.saveCart();
    this.cartSubject.next([...this.cartItems]);
  }

  // Remove item from cart
  removeFromCart(productId: number): void {
    this.cartItems = this.cartItems.filter(item => item.product.productId !== productId);
    this.saveCart();
    this.cartSubject.next([...this.cartItems]);
  }

  // Update item quantity
  updateQuantity(productId: number, quantity: number): void {
    const item = this.cartItems.find(item => item.product.productId === productId);
    
    if (item) {
      if (quantity <= 0) {
        this.removeFromCart(productId);
      } else {
        item.quantity = quantity;
        item.subtotal = item.product.price * quantity;
        this.saveCart();
        this.cartSubject.next([...this.cartItems]);
      }
    }
  }

  // Clear cart
  clearCart(): void {
    this.cartItems = [];
    this.saveCart();
    this.cartSubject.next([...this.cartItems]);
  }

  // Get cart total
  getCartTotal(): number {
    return this.cartItems.reduce((total, item) => total + item.subtotal, 0);
  }

  // Get number of items in cart
  getCartCount(): number {
    return this.cartItems.reduce((count, item) => count + item.quantity, 0);
  }

  // Save cart to localStorage
  private saveCart(): void {
    localStorage.setItem('cart', JSON.stringify(this.cartItems));
  }

  // Load cart from localStorage
  private loadCart(): void {
    const savedCart = localStorage.getItem('cart');
    if (savedCart) {
      try {
        this.cartItems = JSON.parse(savedCart);
        this.cartSubject.next([...this.cartItems]);
      } catch (error) {
        console.error('Error loading cart from localStorage:', error);
        this.cartItems = [];
      }
    }
  }
}
