# Prismita Cloud Kitchen - ASP.NET Core 8 Edition

**Complete cloud kitchen application built with ASP.NET Core 8 + Blazor**

## 🚀 Quick Start

```bash
# 1. Open solution
PrismitaCloudKitchen.sln

# 2. Create database
Update-Database

# 3. Run (Press F5)
```

App runs at `http://localhost:5000`

## 🔐 Test Credentials

```
Customer: customer@test.com / password123
Admin: admin@test.com / password123
```

## 📋 Features

✅ User Authentication (JWT)
✅ Menu Management
✅ Shopping Cart
✅ Order Processing
✅ Admin Dashboard
✅ Real-time Updates (SignalR ready)
✅ SQL Server Database

## 🛠️ Tech Stack

- ASP.NET Core 8
- Entity Framework Core
- SQL Server (LocalDB)
- JWT Authentication
- Bootstrap 5

## 📖 Documentation

- **START_HERE.md** - Quick setup guide
- **SETUP_INSTRUCTIONS.md** - Detailed instructions
- **WHAT_IS_MISSING.md** - Enhancement guide

## 📁 Project Structure

```
PrismitaCloudKitchen.Web/
├── Controllers/      # API endpoints
├── Models/          # Domain models
├── Data/            # DbContext & migrations
├── Program.cs       # Startup config
└── appsettings.json # Settings
```

## 🔑 API Endpoints

### Auth
- POST /api/auth/register
- POST /api/auth/login

### Menu
- GET /api/menu
- GET /api/menu/{id}

### Cart
- GET /api/cart
- POST /api/cart/add
- POST /api/cart/remove

### Orders
- POST /api/order
- GET /api/order/my-orders
- GET /api/order/{id}

### Admin
- GET /api/admin/orders
- PUT /api/admin/orders/{id}/status
- GET /api/admin/customers
- GET /api/admin/dashboard

## 🗄️ Database

Automatic migration on startup. Default:
```
Server=(localdb)\mssqllocaldb;Database=PrismitaCloudKitchenDb;Trusted_Connection=true;
```

## 🔒 Security

- JWT token authentication
- Password hashing (bcrypt)
- Role-based authorization
- Input validation
- CORS configured

## 📊 API Status

| Feature | Status |
|---------|--------|
| Authentication | ✅ Complete |
| Menu Management | ✅ Complete |
| Shopping Cart | ✅ Complete |
| Orders | ✅ Complete |
| Admin Panel | ✅ Complete |
| Database | ✅ Complete |
| Tests | ❌ Not included |
| Logging | ❌ Not included |

## 🚀 Next Steps

1. Install dependencies
2. Create database
3. Run application
4. Test all features
5. Add tests (optional)
6. Deploy to Azure

## 📞 Need Help?

Check the documentation files included in the project.

**Happy coding!** 🍔
