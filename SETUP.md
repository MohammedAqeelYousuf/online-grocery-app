# Online Grocery Ordering System - Setup Instructions

## Backend (.NET 6 ASP.NET Core)
- **Port**: 8080 (as configured in launchSettings.json)
- **Location**: `/home/coder/project/workspace/online-grocery-api`
- **Startup**: `bash /home/coder/project/workspace/start-backend.sh`
- **Key Endpoints**:
  - POST `/api/auth/login` - Login endpoint
  - GET `/api/products` - Get all products (requires auth)
  - GET `/api/orders` - Get all orders (requires auth)
  - POST `/api/orders` - Create new order (requires auth)

### Authentication Credentials:
- **Admin**: username: `admin`, password: `admin123`
- **Customer**: username: `customer`, password: `customer123`

## Frontend (Angular 10)
- **Port**: 8081
- **Location**: `/home/coder/project/workspace/online-grocery-frontend`
- **Startup**: `bash /home/coder/project/workspace/start-frontend.sh`
- **API Base URL**: `http://localhost:8080`

## Data Storage
- **File**: `/home/coder/project/workspace/online-grocery-api/Data/db.json`
- **Format**: JSON with Products, Orders, and OrderItems arrays

## API Features Implemented

### Backend
✓ JWT Authentication with hardcoded users
✓ CORS enabled for frontend communication
✓ Product management (GET /api/products)
✓ Order management (GET, POST /api/orders)
✓ JSON file-based data storage
✓ Order calculation (subtotal, total, stock reduction)

### Frontend
✓ Login component with form validation
✓ Authentication service with JWT token management
✓ HTTP interceptor for automatic token attachment
✓ Auth guard for route protection
✓ Service integration:
  - `AuthService` - Handles login and token management
  - `ProductService` - Fetches products from API
  - `OrderService` - Manages orders
  - `CartService` - Local cart storage

## Troubleshooting

If authentication is not working:
1. Ensure backend is running on port 8080
2. Check that AuthController.cs exists and is accessible
3. Verify credentials match: admin/admin123 or customer/customer123
4. Check browser console for CORS or network errors
5. Ensure JWT token is being stored in localStorage

## Frontend URL
`http://localhost:8081`

## Next Steps
1. Run backend: `bash /home/coder/project/workspace/start-backend.sh`
2. In another terminal, run frontend: `bash /home/coder/project/workspace/start-frontend.sh`
3. Access frontend at `http://localhost:8081`
4. Login with credentials provided above
