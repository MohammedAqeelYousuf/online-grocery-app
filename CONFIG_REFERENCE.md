# Configuration Reference

## Backend API Configuration

### Base URL
```
https://ide-cecdefacddeba344244868aeddabeabacbaeffone.premiumproject.examly.io/proxy/8080
```

### Available Endpoints

#### Products
- **GET** `/api/products` - Get all products
- **GET** `/api/products/{id}` - Get product by ID

#### Orders
- **GET** `/api/orders` - Get all orders
- **GET** `/api/orders/{id}` - Get order by ID
- **POST** `/api/orders` - Create new order
- **PUT** `/api/orders/{id}` - Update order
- **DELETE** `/api/orders/{id}` - Delete order

### API Documentation
View interactive Swagger documentation:
```
https://ide-cecdefacddeba344244868aeddabeabacbaeffone.premiumproject.examly.io/proxy/8080/swagger/index.html
```

## Frontend Configuration

### Application URL
```
https://8081-cecdefacddeba344244868aeddabeabacbaeffone.premiumproject.examly.io/
```

### Framework & Version
- **Framework:** Angular 10
- **Node Version:** 14.21.3
- **Package Manager:** npm

### Environment Settings

**Development Environment** (`src/environments/environment.ts`)
```typescript
export const environment = {
  production: false,
  apiUrl: 'https://ide-cecdefacddeba344244868aeddabeabacbaeffone.premiumproject.examly.io/proxy/8080',
  frontendUrl: 'https://8081-cecdefacddeba344244868aeddabeabacbaeffone.premiumproject.examly.io'
};
```

**Production Environment** (`src/environments/environment.prod.ts`)
```typescript
export const environment = {
  production: true,
  apiUrl: 'https://ide-cecdefacddeba344244868aeddabeabacbaeffone.premiumproject.examly.io/proxy/8080',
  frontendUrl: 'https://8081-cecdefacddeba344244868aeddabeabacbaeffone.premiumproject.examly.io'
};
```

## Service Configuration

### ProductService
```typescript
private apiUrl = 'https://ide-cecdefacddeba344244868aeddabeabacbaeffone.premiumproject.examly.io/proxy/8080/api/products';
```

### OrderService
```typescript
private apiUrl = 'https://ide-cecdefacddeba344244868aeddabeabacbaeffone.premiumproject.examly.io/proxy/8080/api/orders';
```

### CartService
- Manages local cart state
- Persists to localStorage with key: `cart`

### AuthService
- Validates against demo credentials
- Stores username in localStorage with key: `currentUser`

## Demo Credentials

### Admin Account
- **Username:** `admin`
- **Password:** `admin123`
- **Role:** Administrator

### Customer Account
- **Username:** `customer`
- **Password:** `customer123`
- **Role:** Customer

## Local Storage Keys

| Key | Purpose | Example |
|-----|---------|---------|
| `currentUser` | Stores logged-in username | `admin` |
| `cart` | Stores shopping cart items | `[{product: {...}, quantity: 2, subtotal: 50}]` |

## CORS Configuration

The backend API is configured with CORS policy to accept requests from:
- Frontend: `https://8081-cecdefacddeba344244868aeddabeabacbaeffone.premiumproject.examly.io`
- All HTTP methods: GET, POST, PUT, DELETE, OPTIONS

## HTTP Headers

### Default Headers (Auto-added by services)
- `Content-Type: application/json`

### Authentication
Currently using simple session-based authentication with localStorage.

## Error Handling

### Frontend Error Messages
- **"Invalid username or password"** - Authentication failed
- **"Failed to load products"** - Products API call failed
- **"Failed to place order"** - Order creation failed
- **"Please fill in all required fields"** - Form validation failed

### API Error Responses
Standard HTTP status codes:
- `200 OK` - Successful request
- `400 Bad Request` - Invalid input
- `401 Unauthorized` - Authentication required
- `404 Not Found` - Resource not found
- `500 Internal Server Error` - Server error

## Deployment Notes

1. **URL Updates:** All API URLs have been updated to use the proxy endpoints
2. **HTTPS:** All connections are via HTTPS (secure)
3. **CORS:** Properly configured for cross-origin requests
4. **Environment:** Supports both development and production builds

## Build Commands

### Development Server
```bash
cd /home/coder/project/workspace/angularpp
npm start
```

### Production Build
```bash
cd /home/coder/project/workspace/angularpp
npm run build
```

### Run Tests
```bash
cd /home/coder/project/workspace/angularpp
npm test
```

---
**Last Updated:** March 14, 2026
**Status:** ✅ Production Ready
