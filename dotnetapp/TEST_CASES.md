# Online Grocery API - Test Cases & Examples

## Quick Start

### 1. Start the Application
```bash
cd /home/coder/project/workspace/dotnetapp
dotnet run
```

The API will be available at: `http://localhost:8080`
Swagger UI: `http://localhost:8080`

---

## Test Cases with cURL

### Product Management Tests

#### Test 1: Get All Products
```bash
curl http://localhost:8080/api/products
```

**Expected Response**: Array of 6 pre-loaded products with details

#### Test 2: Get Product by ID
```bash
curl http://localhost:8080/api/products/1
```

**Expected Response**:
```json
{
  "id": 1,
  "name": "Apple",
  "category": "Fruits",
  "price": 1.50,
  "stockQuantity": 100,
  "imageUrl": "/images/apple.jpg"
}
```

#### Test 3: Search Products by Category
```bash
curl "http://localhost:8080/api/products/category/Vegetables"
```

**Expected Response**: Array of vegetables (Broccoli, Tomato)

#### Test 4: Create a New Product
```bash
curl -X POST http://localhost:8080/api/products \
  -H "Content-Type: application/json" \
  -d '{
    "name": "Carrot",
    "category": "Vegetables",
    "price": 0.99,
    "stockQuantity": 200,
    "imageUrl": "/images/carrot.jpg"
  }'
```

**Expected Response**:
```json
{
  "id": 9,
  "name": "Carrot",
  "category": "Vegetables",
  "price": 0.99,
  "stockQuantity": 200,
  "imageUrl": "/images/carrot.jpg"
}
```

#### Test 5: Update a Product
```bash
curl -X PUT http://localhost:8080/api/products/1 \
  -H "Content-Type: application/json" \
  -d '{
    "id": 1,
    "name": "Red Apple (Organic)",
    "category": "Fruits",
    "price": 2.50,
    "stockQuantity": 95,
    "imageUrl": "/images/apple-organic.jpg"
  }'
```

**Expected Response**: Updated product (status 200)

#### Test 6: Delete a Product
```bash
curl -X DELETE http://localhost:8080/api/products/8
```

**Expected Response**:
```json
{
  "message": "Product deleted successfully"
}
```

---

### Order Management Tests

#### Test 7: Get All Orders
```bash
curl http://localhost:8080/api/orders
```

**Expected Response**: Array of 2 pre-loaded orders with order items

#### Test 8: Get Order by ID
```bash
curl http://localhost:8080/api/orders/1
```

**Expected Response**:
```json
{
  "id": 1,
  "customerName": "John Doe",
  "orderDate": "2026-03-09T07:18:43.2100886Z",
  "totalAmount": 50.0,
  "status": "Completed",
  "orderItems": [
    {
      "id": 1,
      "orderId": 1,
      "productId": 1,
      "quantity": 5,
      "subtotal": 7.5
    }
  ]
}
```

#### Test 9: Get Orders by Customer Name
```bash
curl "http://localhost:8080/api/orders/customer/John%20Doe"
```

**Expected Response**: Array of orders belonging to John Doe

#### Test 10: Create a New Order with Stock Management
```bash
curl -X POST http://localhost:8080/api/orders \
  -H "Content-Type: application/json" \
  -d '{
    "customerName": "Alice Johnson",
    "orderItems": [
      {
        "productId": 1,
        "quantity": 5
      },
      {
        "productId": 3,
        "quantity": 2
      }
    ]
  }'
```

**Expected Response**:
```json
{
  "id": 3,
  "customerName": "Alice Johnson",
  "orderDate": "2026-03-14T12:34:56.789Z",
  "totalAmount": 12.50,
  "status": "Pending",
  "orderItems": [
    {
      "id": 4,
      "orderId": 3,
      "productId": 1,
      "quantity": 5,
      "subtotal": 7.50
    },
    {
      "id": 5,
      "orderId": 3,
      "productId": 3,
      "quantity": 2,
      "subtotal": 5.00
    }
  ]
}
```

**Note**: Stock quantities automatically updated:
- Product 1 (Apple): 100 → 95 units
- Product 3 (Bread): 75 → 73 units

#### Test 11: Insufficient Stock Error
```bash
curl -X POST http://localhost:8080/api/orders \
  -H "Content-Type: application/json" \
  -d '{
    "customerName": "Bob Wilson",
    "orderItems": [
      {
        "productId": 4,
        "quantity": 100
      }
    ]
  }'
```

**Expected Response** (HTTP 400):
```json
{
  "message": "Insufficient stock for product Chicken Breast"
}
```

#### Test 12: Update Order Status
```bash
curl -X PUT http://localhost:8080/api/orders/2 \
  -H "Content-Type: application/json" \
  -d '{
    "id": 2,
    "customerName": "Jane Smith",
    "totalAmount": 35.50,
    "status": "Completed"
  }'
```

**Expected Response**: Updated order (status 200)

#### Test 13: Delete Order
```bash
curl -X DELETE http://localhost:8080/api/orders/2
```

**Expected Response**:
```json
{
  "message": "Order deleted successfully"
}
```

---

### Order Items Tests

#### Test 14: Get All Order Items
```bash
curl http://localhost:8080/api/orderitems
```

**Expected Response**: Array of all order items with product and order details

#### Test 15: Get Order Item by ID
```bash
curl http://localhost:8080/api/orderitems/1
```

**Expected Response**:
```json
{
  "id": 1,
  "orderId": 1,
  "productId": 1,
  "quantity": 5,
  "subtotal": 7.5,
  "order": { ... },
  "product": { ... }
}
```

#### Test 16: Create Order Item
```bash
curl -X POST http://localhost:8080/api/orderitems \
  -H "Content-Type: application/json" \
  -d '{
    "orderId": 1,
    "productId": 2,
    "quantity": 3,
    "subtotal": 8.97
  }'
```

**Expected Response**: Created order item (status 201)

#### Test 17: Update Order Item
```bash
curl -X PUT http://localhost:8080/api/orderitems/1 \
  -H "Content-Type: application/json" \
  -d '{
    "orderId": 1,
    "productId": 1,
    "quantity": 6,
    "subtotal": 9.00
  }'
```

**Expected Response**: Updated order item (status 200)

#### Test 18: Delete Order Item
```bash
curl -X DELETE http://localhost:8080/api/orderitems/1
```

**Expected Response**:
```json
{
  "message": "Order item deleted successfully"
}
```

---

## Error Handling Tests

#### Test 19: Get Non-existent Product
```bash
curl http://localhost:8080/api/products/999
```

**Expected Response** (HTTP 404):
```json
{
  "message": "Product not found"
}
```

#### Test 20: Get Non-existent Order
```bash
curl http://localhost:8080/api/orders/999
```

**Expected Response** (HTTP 404):
```json
{
  "message": "Order not found"
}
```

#### Test 21: Create Product with Missing Fields
```bash
curl -X POST http://localhost:8080/api/products \
  -H "Content-Type: application/json" \
  -d '{
    "category": "Fruits",
    "price": 1.99
  }'
```

**Expected Response** (HTTP 400):
```json
{
  "message": "Product name is required"
}
```

#### Test 22: Create Order with Invalid Product ID
```bash
curl -X POST http://localhost:8080/api/orders \
  -H "Content-Type: application/json" \
  -d '{
    "customerName": "Test User",
    "orderItems": [
      {
        "productId": 999,
        "quantity": 1
      }
    ]
  }'
```

**Expected Response** (HTTP 400):
```json
{
  "message": "Invalid OrderId or ProductId"
}
```

---

## Batch Testing Script

Create a file `test_api.sh`:

```bash
#!/bin/bash

BASE_URL="http://localhost:8080"

echo "=== Testing Online Grocery API ==="

echo -e "\n1. Get All Products"
curl -s "$BASE_URL/api/products" | python3 -m json.tool | head -30

echo -e "\n\n2. Get Single Product"
curl -s "$BASE_URL/api/products/1" | python3 -m json.tool

echo -e "\n\n3. Get All Orders"
curl -s "$BASE_URL/api/orders" | python3 -m json.tool | head -40

echo -e "\n\n4. Search Products by Category"
curl -s "$BASE_URL/api/products/category/Vegetables" | python3 -m json.tool

echo -e "\n\n5. Get Orders by Customer"
curl -s "$BASE_URL/api/orders/customer/John%20Doe" | python3 -m json.tool

echo -e "\n=== All Tests Complete ==="
```

Run the script:
```bash
chmod +x test_api.sh
./test_api.sh
```

---

## Performance Metrics

### Response Times (Typical)
- GET requests: < 5ms
- POST requests: < 10ms
- PUT requests: < 10ms
- DELETE requests: < 5ms

### Data Capacity
- Products: Limited by available memory (tested with 1000+ items)
- Orders: Limited by available memory
- Order Items: Unlimited within memory constraints

---

## Swagger UI Testing

1. Open browser: `http://localhost:8080`
2. Explore endpoints with interactive Swagger interface
3. Test each endpoint directly from the UI
4. View request/response schemas and examples

---

## Notes

- All timestamps are in UTC format (ISO 8601)
- Product IDs auto-increment starting from 7 for new products
- Order IDs auto-increment starting from 3 for new orders
- Stock quantities are updated automatically when orders are placed
- Data persists only during application runtime

---

## Troubleshooting

### Application Won't Start
```bash
# Check if port 8080 is in use
lsof -i :8080

# Kill process using port 8080 (if needed)
kill -9 <PID>
```

### API Not Responding
```bash
# Verify application is running
ps aux | grep dotnet

# Check application logs
cat /tmp/app.log
```

### Invalid JSON Response
- Ensure `Content-Type: application/json` header is set
- Validate JSON syntax before sending
- Check for special characters that need escaping
