# Online Grocery API - Complete Documentation

## Overview
The Online Grocery API is a comprehensive ASP.NET Core 6 Web API built with static in-memory data storage for managing products, orders, and order items in an online grocery ordering system.

## Architecture

### Technology Stack
- **Framework**: ASP.NET Core 6
- **Language**: C#
- **API Documentation**: Swagger/OpenAPI
- **Port**: 8080

### Project Structure
```
dotnetapp/
├── Models/              # Data models
│   ├── Product.cs
│   ├── Order.cs
│   └── OrderItem.cs
├── Controllers/         # API endpoints
│   ├── ProductsController.cs
│   ├── OrdersController.cs
│   └── OrderItemsController.cs
├── Services/           # Business logic
│   ├── IProductService.cs
│   ├── ProductService.cs
│   ├── IOrderService.cs
│   └── OrderService.cs
├── Data/               # Data access layer
│   ├── IStaticDataService.cs
│   └── StaticDataService.cs
├── Program.cs          # Application entry point
├── appsettings.json    # Configuration
└── dotnetapp.csproj    # Project file
```

## Running the Application

### Prerequisites
- .NET 6 SDK installed
- Port 8080 available

### Starting the Server
```bash
cd dotnetapp
dotnet restore
dotnet build
dotnet run
```

The application will start on `http://0.0.0.0:8080`

### Accessing Swagger UI
Navigate to `http://localhost:8080` in your browser to access the interactive Swagger UI documentation.

## API Endpoints

### Products Controller (`/api/products`)

#### 1. Get All Products
```
GET /api/products
```
**Response**: List of all products with details (id, name, category, price, stock quantity, image URL)

**Example Response**:
```json
[
  {
    "id": 1,
    "name": "Apple",
    "category": "Fruits",
    "price": 1.50,
    "stockQuantity": 100,
    "imageUrl": "/images/apple.jpg"
  }
]
```

#### 2. Get Product by ID
```
GET /api/products/{id}
```
**Parameters**:
- `id` (int): Product ID

**Example**: `GET /api/products/1`

#### 3. Search Products by Category
```
GET /api/products/category/{category}
```
**Parameters**:
- `category` (string): Product category (e.g., "Fruits", "Dairy", "Vegetables")

**Example**: `GET /api/products/category/Fruits`

#### 4. Create New Product
```
POST /api/products
Content-Type: application/json
```
**Request Body**:
```json
{
  "name": "Tomato",
  "category": "Vegetables",
  "price": 1.99,
  "stockQuantity": 120,
  "imageUrl": "/images/tomato.jpg"
}
```

**Response**: Created product with generated ID

#### 5. Update Product
```
PUT /api/products/{id}
Content-Type: application/json
```
**Parameters**:
- `id` (int): Product ID

**Request Body**:
```json
{
  "name": "Organic Apple",
  "category": "Fruits",
  "price": 2.50,
  "stockQuantity": 95,
  "imageUrl": "/images/apple-organic.jpg"
}
```

#### 6. Delete Product
```
DELETE /api/products/{id}
```
**Parameters**:
- `id` (int): Product ID

---

### Orders Controller (`/api/orders`)

#### 1. Get All Orders
```
GET /api/orders
```
**Response**: List of all orders with associated order items

#### 2. Get Order by ID
```
GET /api/orders/{id}
```
**Parameters**:
- `id` (int): Order ID

#### 3. Get Orders by Customer Name
```
GET /api/orders/customer/{customerName}
```
**Parameters**:
- `customerName` (string): Customer name

**Example**: `GET /api/orders/customer/John%20Doe`

#### 4. Create Order
```
POST /api/orders
Content-Type: application/json
```
**Request Body**:
```json
{
  "customerName": "Jane Smith",
  "orderItems": [
    {
      "productId": 1,
      "quantity": 5
    },
    {
      "productId": 2,
      "quantity": 2
    }
  ]
}
```

**Features**:
- Automatically calculates total amount from order items
- Checks product stock availability
- Updates product stock quantity after order creation
- Sets order status to "Pending"
- Sets order date to current UTC time

**Response**: Created order with calculated total amount and auto-generated ID

#### 5. Update Order
```
PUT /api/orders/{id}
Content-Type: application/json
```
**Parameters**:
- `id` (int): Order ID

**Request Body**:
```json
{
  "id": 1,
  "customerName": "John Doe",
  "totalAmount": 50.00,
  "status": "Completed"
}
```

#### 6. Delete Order
```
DELETE /api/orders/{id}
```
**Parameters**:
- `id` (int): Order ID

---

### Order Items Controller (`/api/orderitems`)

#### 1. Get All Order Items
```
GET /api/orderitems
```
**Response**: List of all order items with associated order and product details

#### 2. Get Order Item by ID
```
GET /api/orderitems/{id}
```
**Parameters**:
- `id` (int): Order Item ID

#### 3. Create Order Item
```
POST /api/orderitems
Content-Type: application/json
```
**Request Body**:
```json
{
  "orderId": 1,
  "productId": 3,
  "quantity": 4,
  "subtotal": 10.00
}
```

#### 4. Update Order Item
```
PUT /api/orderitems/{id}
Content-Type: application/json
```
**Parameters**:
- `id` (int): Order Item ID

**Request Body**:
```json
{
  "orderId": 1,
  "productId": 3,
  "quantity": 5,
  "subtotal": 12.50
}
```

#### 5. Delete Order Item
```
DELETE /api/orderitems/{id}
```
**Parameters**:
- `id` (int): Order Item ID

---

## Data Models

### Product
```csharp
public class Product
{
    public int Id { get; set; }
    public string Name { get; set; }
    public string Category { get; set; }
    public decimal Price { get; set; }
    public int StockQuantity { get; set; }
    public string ImageUrl { get; set; }
}
```

### Order
```csharp
public class Order
{
    public int Id { get; set; }
    public string CustomerName { get; set; }
    public DateTime OrderDate { get; set; }
    public decimal TotalAmount { get; set; }
    public string Status { get; set; }
    public ICollection<OrderItem> OrderItems { get; set; }
}
```

### OrderItem
```csharp
public class OrderItem
{
    public int Id { get; set; }
    public int OrderId { get; set; }
    public int ProductId { get; set; }
    public int Quantity { get; set; }
    public decimal Subtotal { get; set; }
    public virtual Order Order { get; set; }
    public virtual Product Product { get; set; }
}
```

---

## Business Logic Features

### 1. Automatic Order Total Calculation
When creating an order, the system automatically:
- Calculates the subtotal for each order item (Product Price × Quantity)
- Sums all subtotals to determine the total order amount

### 2. Stock Inventory Management
- Checks if sufficient stock is available before creating an order
- Automatically decrements product stock quantity after successful order creation
- Prevents orders if product stock is insufficient (returns HTTP 400 with error message)

### 3. Data Persistence
Static in-memory data storage with:
- Thread-safe list collections
- Auto-incrementing IDs
- Full CRUD operations support

---

## Sample Data

### Pre-loaded Products
1. **Apple** - Fruits - $1.50 (100 units)
2. **Milk** - Dairy - $2.99 (50 units)
3. **Bread** - Bakery - $2.50 (75 units)
4. **Chicken Breast** - Meat - $8.99 (40 units)
5. **Broccoli** - Vegetables - $2.25 (60 units)
6. **Orange Juice** - Beverages - $3.50 (80 units)

### Pre-loaded Orders
1. **John Doe** - Order ID 1 - Status: Completed - Total: $50.00
   - 5× Apple ($7.50)
   - 2× Milk ($5.98)

2. **Jane Smith** - Order ID 2 - Status: Pending - Total: $35.50
   - 3× Bread ($7.50)

---

## Error Handling

The API returns appropriate HTTP status codes:

| Status Code | Meaning |
|------------|---------|
| 200 | OK - Request successful |
| 201 | Created - Resource successfully created |
| 400 | Bad Request - Invalid input or insufficient stock |
| 404 | Not Found - Resource does not exist |
| 500 | Internal Server Error - Unexpected error |

### Error Response Format
```json
{
  "message": "Error description"
}
```

---

## Testing the API

### Using cURL
```bash
# Get all products
curl http://localhost:8080/api/products

# Get product by ID
curl http://localhost:8080/api/products/1

# Create a new product
curl -X POST http://localhost:8080/api/products \
  -H "Content-Type: application/json" \
  -d '{"name":"Carrot","category":"Vegetables","price":0.99,"stockQuantity":200,"imageUrl":"/images/carrot.jpg"}'

# Get all orders
curl http://localhost:8080/api/orders

# Create an order
curl -X POST http://localhost:8080/api/orders \
  -H "Content-Type: application/json" \
  -d '{"customerName":"Alice Johnson","orderItems":[{"productId":1,"quantity":3},{"productId":2,"quantity":1}]}'
```

### Using Swagger UI
Navigate to `http://localhost:8080` for interactive API testing with auto-generated documentation.

---

## Performance Considerations

- **In-Memory Storage**: All data is stored in memory. Data persists for the duration of the application runtime only.
- **No Database Dependencies**: Eliminates database connectivity issues and setup requirements.
- **Fast Operations**: In-memory collections provide O(1) to O(n) lookup and modification times.

---

## Future Enhancements

- Add database persistence with Entity Framework Core
- Implement JWT authentication and authorization
- Add product image upload functionality
- Implement order status tracking workflow
- Add pagination for large datasets
- Implement caching mechanisms
- Add API rate limiting
- Implement comprehensive logging

---

## Support

For issues or questions, please refer to the Swagger UI documentation at `http://localhost:8080` or review the source code in the project repository.
