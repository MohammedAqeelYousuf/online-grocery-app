# Online Grocery Ordering System API

## Overview
This project is an Online Grocery Ordering System built using .NET 6 ASP.NET Core Web API. It provides endpoints for managing products and orders, utilizing a `db.json` file for data storage.

## Project Structure
```
online-grocery-api
├── Controllers
│   ├── ProductsController.cs
│   └── OrdersController.cs
├── Models
│   ├── Product.cs
│   ├── Order.cs
│   └── OrderItem.cs
├── Services
│   └── DbJsonService.cs
├── Data
│   └── db.json
├── Properties
│   └── launchSettings.json
├── Program.cs
├── appsettings.json
├── online-grocery-api.csproj
├── .gitignore
└── README.md
```

## Setup Instructions
1. Clone the repository to your local machine.
2. Navigate to the project directory.
3. Run the following command to restore dependencies:
   ```
   dotnet restore
   ```
4. To run the application, use:
   ```
   dotnet run
   ```
5. The API will be available at `http://localhost:5000`.

## API Endpoints
### Products
- **GET** `/api/products` - Retrieves the list of products.

### Orders
- **GET** `/api/orders` - Retrieves the list of orders.
- **POST** `/api/orders` - Creates a new order, calculates the subtotal and total amount, reduces product stock, and updates the data store.

## Data Storage
The application uses a `db.json` file located in the `Data` directory for storing products, orders, and order items. The `DbJsonService` class handles reading from and writing to this file.

## Contributing
Feel free to submit issues or pull requests for improvements and bug fixes.