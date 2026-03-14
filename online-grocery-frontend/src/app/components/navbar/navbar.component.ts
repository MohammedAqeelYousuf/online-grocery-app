import { Component, OnInit } from '@angular/core';
import { AuthService } from '../../../../../online-grocery-frontend/src/app/services/auth.service';
import { CartService } from '../../../../../online-grocery-frontend/src/app/services/cart.service';
import { Router } from '@angular/router';

@Component({
  selector: 'app-navbar',
  templateUrl: './navbar.component.html',
  styleUrls: ['./navbar.component.css']
})
export class NavbarComponent implements OnInit {
  username: string | null = null;
  cartCount = 0;
  showMenu = false;

  constructor(
    private authService: AuthService,
    private cartService: CartService,
    private router: Router
  ) {}

  ngOnInit(): void {
    this.username = this.authService.getUsername();
    this.cartService.getCartItems().subscribe(items => {
      this.cartCount = this.cartService.getCartCount();
    });
  }

  logout(): void {
    this.authService.logout();
    this.router.navigate(['/login']);
  }

  toggleMenu(): void {
    this.showMenu = !this.showMenu;
  }

  closeMenu(): void {
    this.showMenu = false;
  }
}
