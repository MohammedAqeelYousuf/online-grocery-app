# QUICK START GUIDE

## Run Backend (.NET 6)

```bash
cd /home/coder/project/workspace/dotnetapp
dotnet run
```

**Expected Output**:
```
Now listening on: http://0.0.0.0:8080
Application started. Press Ctrl+C to shut down.
```

**Verify Backend**:
- Visit: http://localhost:8080/swagger
- You should see the Swagger UI with all endpoints

---

## Run Frontend (Angular)

**In a NEW terminal**:

```bash
cd /home/coder/project/workspace/angularpp
npm start
```

**Expected Output**:
```
✔ Compiled successfully.
✔ Successfully compiled 1 application and 0 libraries for languages ES5.

Application bundle generation complete. Watching for file changes...
```

**Verify Frontend**:
- Visit: http://localhost:4200
- You should see the login page

---

## Login to Application

### Using Admin Account
- **Username**: admin
- **Password**: admin123

### Using Customer Account
- **Username**: customer
- **Password**: customer123

---

## Test Full Application Flow

1. **Login**: Enter credentials and click "Sign In"
2. **Browse Products**: Click on "Products" in navigation
3. **Add to Cart**: Click "Add to Cart" on any product
4. **View Cart**: Click cart icon in navbar
5. **Checkout**: Click "Proceed to Checkout"
6. **Place Order**: Fill form and click "Place Order"
7. **View History**: Click "Order History" to see past orders

---

## API Endpoints Reference

### Products
```
GET http://localhost:8080/api/products
```

### Orders
```
GET http://localhost:8080/api/orders
POST http://localhost:8080/api/orders
```

---

## Troubleshooting

### Backend Won't Start
```bash
# Check if port 8080 is available
lsof -i :8080

# Kill process if needed
kill -9 <PID>

# Clean and rebuild
dotnet clean
dotnet build
```

### Frontend Won't Start
```bash
# Check dependencies
npm list

# Reinstall if needed
rm -rf node_modules package-lock.json
npm install
```

### API Connection Issues
- Ensure backend is running first
- Check backend logs for errors
- Verify proxy URL in services matches environment

---

## Access URLs (Production)

- **Backend API**: https://ide-cecdefacddeba344244868aeddabeabacbaeffone.premiumproject.examly.io/proxy/8080/
- **Frontend**: https://8081-cecdefacddeba344244868aeddabeabacbaeffone.premiumproject.examly.io/

---

## Documentation Files

- `BACKEND_GUIDE.md` - Detailed backend setup
- `INTEGRATION_COMPLETE.md` - Complete integration guide
- `VERIFICATION_REPORT.md` - Integration verification
- `QUICK_START_GUIDE.md` - This file

---

**Ready to go! Start the backend and frontend using the commands above.** 🚀
