# Online Grocery Ordering System - Complete Integration Guide

## Project Overview
A full-stack application for online grocery ordering with a .NET 6 backend and Angular frontend.

## System Architecture

### Backend (.NET 6)
- **Location**: `/home/coder/project/workspace/dotnetapp/`
- **Port**: 8080
- **Framework**: ASP.NET Core 6.0
- **Data Storage**: JSON file (db.json)
- **Swagger UI**: http://localhost:8080/swagger

### Frontend (Angular 10)
- **Location**: `/home/coder/project/workspace/angularpp/`
- **Port**: 4200
- **Framework**: Angular 10
- **HTTP Client**: Angular HttpClient with API integration

## Integrated URLs (Production)

### Backend
```
https://ide-cecdefacddeba344244868aeddabeabacbaeffone.premiumproject.examly.io/proxy/8080/
```

### Frontend
```
https://8081-cecdefacddeba344244868aeddabeabacbaeffone.premiumproject.examly.io/
```

## API Integration Points

### 1. Product Service
**File**: `angularpp/src/app/services/product.service.ts`
```
GET /api/products - Fetch all products
GET /api/products/{id} - Fetch single product
```

**Integrated URL**:
```
https://ide-cecdefacddeba344244868aeddabeabacbaeffone.premiumproject.examly.io/proxy/8080/api/products
```

### 2. Orders Service
**File**: `angularpp/src/app/services/orders.service.ts`
```
GET /api/orders - Fetch all orders
POST /api/orders - Create new order
GET /api/orders/{id} - Fetch single order
PUT /api/orders/{id} - Update order
DELETE /api/orders/{id} - Delete order
```

**Integrated URL**:
```
https://ide-cecdefacddeba344244868aeddabeabacbaeffone.premiumproject.examly.io/proxy/8080/api/orders
```

### 3. Authentication Service
**File**: `angularpp/src/app/services/auth.service.ts`
```
Simple local authentication with demo credentials:
- Username: admin / Password: admin123
- Username: customer / Password: customer123
```

## Features Implemented

### Frontend Features
✓ User Authentication & Login
✓ Product Listing & Search
✓ Product Filtering by Category
✓ Shopping Cart Management
✓ Order Checkout & Submission
✓ Order History Viewing
✓ Responsive UI with Animations
✓ localStorage for Cart Persistence

### Backend Features
✓ RESTful API Endpoints
✓ Product Management
✓ Order Processing
✓ JSON File-based Storage
✓ Swagger API Documentation
✓ Error Handling & Validation

## Components Architecture

### Angular Components
- **LoginComponent**: User authentication interface
- **ProductListComponent**: Display and filter products
- **CartComponent**: Shopping cart management
- **OrderFormComponent**: Order checkout
- **OrderHistoryComponent**: View past orders
- **NavbarComponent**: Navigation and user menu

### Angular Services
- **AuthService**: Handle user authentication
- **ProductService**: Fetch products from API
- **OrderService**: Manage orders
- **CartService**: Local cart management

## How to Run

### Start Backend
```bash
cd /home/coder/project/workspace/dotnetapp
dotnet run
```

### Start Frontend
```bash
cd /home/coder/project/workspace/angularpp
npm start
```

### Start Both (using Python script)
```bash
chmod +x /home/coder/project/workspace/start_app.py
python3 /home/coder/project/workspace/start_app.py
```

## Demo Credentials

### Admin Account
- **Username**: admin
- **Password**: admin123
- **Role**: Administrator

### Customer Account
- **Username**: customer
- **Password**: customer123
- **Role**: Customer

## Project File Structure

```
workspace/
├── dotnetapp/                    # .NET Backend
│   ├── Program.cs
│   ├── Controllers/
│   │   ├── ProductController.cs
│   │   └── OrderController.cs
│   ├── models/
│   │   ├── product.cs
│   │   └── order.cs
│   └── Properties/
│       └── launchSettings.json
│
├── angularpp/                    # Angular Frontend
│   ├── src/
│   │   ├── app/
│   │   │   ├── components/
│   │   │   │   ├── login/
│   │   │   │   ├── product-list/
│   │   │   │   ├── cart/
│   │   │   │   ├── order-form/
│   │   │   │   ├── order-history/
│   │   │   │   └── navbar/
│   │   │   ├── services/
│   │   │   │   ├── auth.service.ts
│   │   │   │   ├── product.service.ts
│   │   │   │   ├── orders.service.ts
│   │   │   │   └── cart.service.ts
│   │   │   ├── app.module.ts
│   │   │   ├── app-routing.module.ts
│   │   │   └── app.component.ts
│   │   └── index.html
│   └── package.json
│
└── Documentation/
    ├── BACKEND_GUIDE.md
    ├── INTEGRATION_GUIDE.md
    └── start_app.py
```

## API Endpoints Summary

### Products
```
GET  /api/products           → Get all products
GET  /api/products/{id}      → Get product by ID
```

### Orders
```
GET  /api/orders             → Get all orders
POST /api/orders             → Create new order
GET  /api/orders/{id}        → Get order by ID
PUT  /api/orders/{id}        → Update order
DELETE /api/orders/{id}      → Delete order
```

## Integration Verification

### Step 1: Verify Backend is Running
```bash
curl http://localhost:8080/swagger
```

### Step 2: Verify Product API
```bash
curl http://localhost:8080/api/products
```

### Step 3: Verify Frontend is Running
```bash
curl http://localhost:4200
```

### Step 4: Test Full User Flow
1. Login with demo credentials
2. Browse products
3. Add items to cart
4. Proceed to checkout
5. Submit order
6. View order history

## Troubleshooting

### Backend Won't Start
- Check if .NET 6 is installed: `dotnet --version`
- Check if port 8080 is available: `lsof -i :8080`
- Try clean build: `dotnet clean && dotnet build`

### Frontend Won't Start
- Check if Node.js is installed: `node --version`
- Check if npm packages are installed: `npm list`
- Install dependencies: `npm install`

### API Connection Issues
- Verify backend is running on port 8080
- Check CORS configuration in backend
- Verify proxy URL is correct in services

## Performance Optimization

### Frontend
- Lazy loading implemented via routing guards
- localStorage for cart persistence
- RxJS observables for reactive updates

### Backend
- JSON file-based storage (fast for demo)
- Async/await for non-blocking operations
- Swagger UI for API testing

## Security Notes

### Current Implementation
- Demo credentials are hardcoded (for development)
- localStorage used for token storage (not production-secure)
- No SSL/TLS in local environment

### Production Recommendations
- Implement proper JWT authentication
- Use environment variables for secrets
- Implement HTTPS
- Use proper database (SQL Server, PostgreSQL)
- Add request validation and sanitization
- Implement rate limiting

## Next Steps

1. ✓ Backend and Frontend integrated
2. ✓ API endpoints configured
3. ✓ Services configured
4. ⏳ Run backend server
5. ⏳ Run frontend server
6. ⏳ Test end-to-end flow
7. ⏳ Deploy to production

## Support & Documentation

- Backend Guide: See `BACKEND_GUIDE.md`
- Frontend Guide: See `FRONTEND_GUIDE.md` (if exists)
- API Documentation: http://localhost:8080/swagger
- Code Comments: Check component and service files for detailed comments

---

**Last Updated**: March 14, 2026
**Status**: Integration Complete ✓
