import { Component, OnInit } from '@angular/core';
import { ProductService, Product } from '../../../../../online-grocery-frontend/src/app/services/product.service';
import { CartService } from '../../../../../online-grocery-frontend/src/app/services/cart.service';

@Component({
  selector: 'app-product-list',
  templateUrl: './product-list.component.html',
  styleUrls: ['./product-list.component.css']
})
export class ProductListComponent implements OnInit {
  products: Product[] = [];
  loading = false;
  error = '';
  selectedCategory = 'All';
  searchQuery = '';
  categories: string[] = [];

  constructor(
    private productService: ProductService,
    private cartService: CartService
  ) {}

  ngOnInit(): void {
    this.loadProducts();
  }

  loadProducts(): void {
    this.loading = true;
    this.error = '';
    this.productService.getProducts().subscribe(
      (products) => {
        this.products = products;
        this.extractCategories();
        this.loading = false;
      },
      (error) => {
        this.error = 'Failed to load products. Please try again.';
        this.loading = false;
        console.error('Error loading products:', error);
      }
    );
  }

  extractCategories(): void {
    const cats = new Set<string>();
    cats.add('All');
    this.products.forEach(p => {
      if (p.category) {
        cats.add(p.category);
      }
    });
    this.categories = Array.from(cats).sort();
  }

  get filteredProducts(): Product[] {
    return this.products.filter(p => {
      const matchCategory = this.selectedCategory === 'All' || p.category === this.selectedCategory;
      const matchSearch = p.name.toLowerCase().includes(this.searchQuery.toLowerCase());
      return matchCategory && matchSearch;
    });
  }

  addToCart(product: Product): void {
    if (product.stockQuantity <= 0) {
      alert('This product is out of stock');
      return;
    }
    this.cartService.addToCart(product, 1);
    // Show toast notification
    this.showNotification(`${product.name} added to cart!`);
  }

  selectCategory(category: string): void {
    this.selectedCategory = category;
  }

  showNotification(message: string): void {
    // Simple notification (you can enhance this with a toast service)
    alert(message);
  }
}
