# Online Grocery Application - Integration URLs

## Backend API
**URL:** https://ide-cecdefacddeba344244868aeddabeabacbaeffone.premiumproject.examly.io/proxy/8080/swagger/index.html

**API Endpoints:**
- GET `/api/products` - Get all products
- POST `/api/orders` - Create a new order
- GET `/api/orders` - Get all orders

**Base URL:** `https://ide-cecdefacddeba344244868aeddabeabacbaeffone.premiumproject.examly.io/proxy/8080`

## Frontend Application
**URL:** https://8081-cecdefacddeba344244868aeddabeabacbaeffone.premiumproject.examly.io/

**Port:** 8081
**Framework:** Angular 10

## Services Configuration

### ProductService
- **API Endpoint:** `https://ide-cecdefacddeba344244868aeddabeabacbaeffone.premiumproject.examly.io/proxy/8080/api/products`
- **Methods:**
  - `getProducts()` - Fetch all products
  - `getProductById(id)` - Fetch product by ID

### OrderService
- **API Endpoint:** `https://ide-cecdefacddeba344244868aeddabeabacbaeffone.premiumproject.examly.io/proxy/8080/api/orders`
- **Methods:**
  - `getOrders()` - Fetch all orders
  - `getOrderById(id)` - Fetch order by ID
  - `createOrder(order)` - Create new order
  - `updateOrder(id, order)` - Update order
  - `deleteOrder(id)` - Delete order

### AuthService
- **Demo Credentials:**
  - Username: `admin` | Password: `admin123`
  - Username: `customer` | Password: `customer123`

## Features Implemented

### Frontend Components
1. **LoginComponent** - User authentication
2. **ProductListComponent** - Browse products with filtering
3. **CartComponent** - Shopping cart management
4. **OrderFormComponent** - Checkout form
5. **OrderHistoryComponent** - View past orders
6. **NavbarComponent** - Navigation and user menu

### Backend Models
1. **Product** - ProductId, Name, Category, Price, StockQuantity
2. **Order** - OrderId, CustomerName, OrderDate, TotalAmount, OrderItems
3. **OrderItem** - OrderItemId, OrderId, ProductId, Quantity, Subtotal

## How to Use

1. **Access the Frontend:**
   - Visit: https://8081-cecdefacddeba344244868aeddabeabacbaeffone.premiumproject.examly.io/

2. **Login:**
   - Use demo credentials (admin/admin123 or customer/customer123)

3. **Browse Products:**
   - View all available products
   - Filter by category
   - Search by product name

4. **Add to Cart:**
   - Click "Add to Cart" button on products

5. **Checkout:**
   - Review cart items
   - Click "Proceed to Checkout"
   - Fill in customer details
   - Place order

6. **View Orders:**
   - Click on "Order History" to see past orders

## Architecture

```
Frontend (Angular 10)
├── Components (6 total)
├── Services (4 total)
├── Models (1 interface)
└── Routing & Guards

         ↓ (HTTP Requests)

Backend API (.NET 6)
├── Controllers (3 total)
├── Models (3 total)
├── Services (DbJsonService)
└── Data (db.json file)
```

## CORS Configuration
The backend API is configured with CORS policy to accept requests from the frontend.

## Storage
- **Authentication:** localStorage with key `currentUser`
- **Cart:** localStorage with key `cart`

---
**Last Updated:** March 14, 2026
