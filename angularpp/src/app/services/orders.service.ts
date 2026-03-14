import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';

export interface OrderItem {
  orderItemId?: number;
  orderId?: number;
  productId: number;
  quantity: number;
  subtotal: number;
}

export interface Order {
  orderId?: number;
  customerName: string;
  orderDate: Date;
  totalAmount: number;
  orderItems: OrderItem[];
}

@Injectable({
  providedIn: 'root'
})
export class OrderService {
  private apiUrl = 'https://ide-cecdefacddeba344244868aeddabeabacbaeffone.premiumproject.examly.io/proxy/8080/api/orders';

  constructor(private http: HttpClient) { }

  // Get all orders
  getOrders(): Observable<Order[]> {
    return this.http.get<Order[]>(this.apiUrl);
  }

  // Get a single order by ID
  getOrderById(id: number): Observable<Order> {
    return this.http.get<Order>(`${this.apiUrl}/${id}`);
  }

  // Create a new order
  createOrder(order: Omit<Order, 'orderId'>): Observable<Order> {
    return this.http.post<Order>(this.apiUrl, order);
  }

  // Update an existing order
  updateOrder(id: number, order: Order): Observable<Order> {
    return this.http.put<Order>(`${this.apiUrl}/${id}`, order);
  }

  // Delete an order
  deleteOrder(id: number): Observable<void> {
    return this.http.delete<void>(`${this.apiUrl}/${id}`);
  }
}
