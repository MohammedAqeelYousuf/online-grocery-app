import { Component, OnInit } from '@angular/core';
import { FormBuilder, FormGroup, Validators } from '@angular/forms';
import { CartService, CartItem } from '../../../../../online-grocery-frontend/src/app/services/cart.service';
import { OrderService, OrderItem } from '../../../../../online-grocery-frontend/src/app/services/order.service';
import { AuthService } from '../../../../../online-grocery-frontend/src/app/services/auth.service';
import { Router } from '@angular/router';

@Component({
  selector: 'app-order-form',
  templateUrl: './order-form.component.html',
  styleUrls: ['./order-form.component.css']
})
export class OrderFormComponent implements OnInit {
  orderForm: FormGroup;
  cartItems: CartItem[] = [];
  cartTotal = 0;
  loading = false;
  submitted = false;
  errorMessage = '';

  constructor(
    private formBuilder: FormBuilder,
    private cartService: CartService,
    private orderService: OrderService,
    private authService: AuthService,
    private router: Router
  ) {
    this.orderForm = this.formBuilder.group({
      customerName: ['', [Validators.required]],
      email: ['', [Validators.required, Validators.email]],
      phone: ['', [Validators.required, Validators.pattern(/^\d{10}$/)]]
    });
  }

  ngOnInit(): void {
    this.cartService.getCartItems().subscribe(items => {
      this.cartItems = items;
      this.cartTotal = this.cartService.getCartTotal();

      // Pre-fill customer name if logged in
      const username = this.authService.getUsername();
      if (username) {
        this.orderForm.patchValue({ customerName: username });
      }
    });
  }

  get f() {
    return this.orderForm.controls;
  }

  submitOrder(): void {
    this.submitted = true;
    this.errorMessage = '';

    if (this.orderForm.invalid || this.cartItems.length === 0) {
      this.errorMessage = 'Please fill in all required fields and add items to cart';
      return;
    }

    this.loading = true;
    const orderData = {
      customerName: this.f.customerName.value,
      orderDate: new Date(),
      totalAmount: this.cartTotal * 1.05,
      orderItems: this.cartItems.map(item => ({
        productId: item.product.productId,
        quantity: item.quantity,
        subtotal: item.subtotal
      }))
    };

    this.orderService.createOrder(orderData).subscribe(
      (response) => {
        this.loading = false;
        this.cartService.clearCart();
        alert('Order placed successfully!');
        this.router.navigate(['/order-history']);
      },
      (error) => {
        this.errorMessage = 'Failed to place order. Please try again.';
        this.loading = false;
      }
    );
  }

  goBack(): void {
    this.router.navigate(['/cart']);
  }
}
