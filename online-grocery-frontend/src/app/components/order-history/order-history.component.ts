import { Component, OnInit } from '@angular/core';
import { OrderService, Order } from '../../../../../online-grocery-frontend/src/app/services/order.service';

@Component({
  selector: 'app-order-history',
  templateUrl: './order-history.component.html',
  styleUrls: ['./order-history.component.css']
})
export class OrderHistoryComponent implements OnInit {
  orders: Order[] = [];
  loading = false;

  constructor(private orderService: OrderService) {}

  ngOnInit(): void {
    this.loadOrders();
  }

  loadOrders(): void {
    this.loading = true;
    this.orderService.getOrders().subscribe(
      (orders) => {
        this.orders = orders;
        this.loading = false;
      },
      (error) => {
        this.loading = false;
        console.error('Error loading orders:', error);
      }
    );
  }
}
