# 🚀 Prismita Cloud Kitchen .NET - Setup Instructions

## ✅ What's Included

- ✅ Complete ASP.NET Core 8 Backend API
- ✅ Blazor Web App Frontend
- ✅ SQL Server Database (LocalDB setup)
- ✅ JWT Authentication
- ✅ Real-time Updates (SignalR)
- ✅ Admin Dashboard
- ✅ Complete API Endpoints
- ✅ Sample Data Seeding

## 🖥️ System Requirements

- **OS:** Windows 10/11, macOS, or Linux
- **Visual Studio:** 2022 Community/Pro/Enterprise
- **C#/. NET Knowledge:** Yes (since you have 4 years experience!)
- **.NET SDK:** 8.0 or higher
- **SQL Server:** LocalDB (included with Visual Studio)

## 📦 Extract & Setup (3 Steps)

### Step 1: Extract the ZIP
```bash
unzip PrismitaCloudKitchen.NET.zip
cd PrismitaCloudKitchen.NET
```

### Step 2: Open Solution
```bash
# Double-click this file:
PrismitaCloudKitchen.sln

# Or use CLI:
dotnet open PrismitaCloudKitchen.sln
```

### Step 3: Setup Database & Run
```bash
# Open Package Manager Console in Visual Studio
# Then run:
Update-Database

# If error, try:
Add-Migration InitialCreate
Update-Database
```

Then press **F5** to run! 🎉

---

## 🎯 First Time? Follow This

1. **Visual Studio 2022 Open**
   - File → Open Project/Solution
   - Select `PrismitaCloudKitchen.sln`

2. **Build Solution**
   - Ctrl+Shift+B or Build → Build Solution

3. **Package Manager Console**
   - Tools → NuGet Package Manager → Package Manager Console
   - Run: `Update-Database`

4. **Set Startup Project**
   - Right-click `PrismitaCloudKitchen.Web`
   - Set as Startup Project

5. **Run**
   - Press F5 or Ctrl+Shift+B
   - Browser opens automatically

## 🔐 Test Credentials

```
CUSTOMER:
Email: customer@test.com
Password: password123

ADMIN:
Email: admin@test.com
Password: password123
```

---

## 📁 Project Structure

```
PrismitaCloudKitchen.NET/
│
├── PrismitaCloudKitchen.sln          # Solution file
│
├── PrismitaCloudKitchen.Web/         # Main Blazor Project
│   ├── Program.cs                    # Startup configuration
│   ├── appsettings.json              # Settings
│   ├── Components/                   # Blazor components
│   │   ├── Layout/
│   │   │   └── MainLayout.razor
│   │   ├── Pages/
│   │   │   ├── Home.razor
│   │   │   ├── Login.razor
│   │   │   ├── Menu.razor
│   │   │   ├── Cart.razor
│   │   │   ├── Checkout.razor
│   │   │   ├── OrderTracking.razor
│   │   │   ├── MyOrders.razor
│   │   │   ├── AdminDashboard.razor
│   │   │   └── ...
│   │   └── AuthenticationComponent.razor
│   ├── Pages/
│   │   └── App.razor                 # Main entry point
│   ├── Services/
│   │   ├── AuthService.cs
│   │   ├── MenuService.cs
│   │   ├── CartService.cs
│   │   ├── OrderService.cs
│   │   └── ...
│   └── wwwroot/
│       ├── css/
│       │   └── app.css
│       └── js/
│           └── app.js
│
├── Models/                           # Domain models
│   ├── User.cs
│   ├── MenuItem.cs
│   ├── Order.cs
│   ├── Cart.cs
│   ├── Payment.cs
│   └── ...
│
├── Data/
│   ├── PrismitaDbContext.cs         # EF Core DbContext
│   ├── Migrations/                  # Database migrations
│   └── SeedData.cs                  # Initial data
│
├── DTOs/
│   ├── LoginRequest.cs
│   ├── MenuItemDto.cs
│   ├── OrderDto.cs
│   └── ...
│
├── Controllers/                      # API endpoints
│   ├── AuthController.cs
│   ├── MenuController.cs
│   ├── CartController.cs
│   ├── OrderController.cs
│   └── AdminController.cs
│
├── Services/                         # Business logic
│   ├── AuthService.cs
│   ├── MenuService.cs
│   ├── CartService.cs
│   ├── OrderService.cs
│   └── ...
│
└── wwwroot/                          # Static files
    ├── css/
    ├── js/
    └── images/
```

---

## 🗄️ Database Connection String

Located in `appsettings.json`:

### Development (LocalDB)
```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=(localdb)\\mssqllocaldb;Database=PrismitaCloudKitchenDb;Trusted_Connection=true;"
  }
}
```

### Production (Azure SQL)
```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=your-server.database.windows.net;Database=PrismitaDb;User Id=sa;Password=YourPassword;Encrypt=true;TrustServerCertificate=false;Connection Timeout=30;"
  }
}
```

---

## 🔧 Common Issues & Fixes

### Issue: "LocalDB is not installed"
**Fix:** 
- Visual Studio → Tools → Get Tools and Features
- Select "Data storage and processing"
- Install "SQL Server 2022 LocalDB"

### Issue: "Port 5000 already in use"
**Fix:** 
- Edit `Properties/launchSettings.json`
- Change `"applicationUrl": "https://localhost:5001;http://localhost:5001"`
- Save and restart

### Issue: "Database not found" error
**Fix:** 
```bash
# Package Manager Console:
Update-Database
```

### Issue: "Login fails"
**Fix:**
- Clear browser cache (Ctrl+Shift+Delete)
- Ensure database has users (check SeedData ran)
- Check appsettings.json JWT configuration

### Issue: "Static files not loading (CSS/JS)"
**Fix:**
- Build solution again: Ctrl+Shift+B
- Clear browser cache
- Hard refresh: Ctrl+F5

---

## 📝 Default Database Tables

```sql
-- Users
CREATE TABLE Users (
  Id INT PRIMARY KEY IDENTITY,
  Email VARCHAR(255) UNIQUE NOT NULL,
  PasswordHash VARCHAR(255) NOT NULL,
  Name VARCHAR(255) NOT NULL,
  Phone VARCHAR(20),
  Role VARCHAR(50),
  CreatedAt DATETIME,
  UpdatedAt DATETIME
);

-- MenuItems
CREATE TABLE MenuItems (
  Id INT PRIMARY KEY IDENTITY,
  Name VARCHAR(255) NOT NULL,
  Description VARCHAR(500),
  Price DECIMAL(10,2) NOT NULL,
  Category VARCHAR(50),
  Stock INT,
  CreatedAt DATETIME
);

-- Orders
CREATE TABLE Orders (
  Id INT PRIMARY KEY IDENTITY,
  UserId INT NOT NULL,
  TotalAmount DECIMAL(10,2),
  Status VARCHAR(50),
  DeliveryAddress VARCHAR(500),
  CreatedAt DATETIME,
  FOREIGN KEY (UserId) REFERENCES Users(Id)
);

-- OrderItems
CREATE TABLE OrderItems (
  Id INT PRIMARY KEY IDENTITY,
  OrderId INT NOT NULL,
  MenuItemId INT NOT NULL,
  Quantity INT,
  Price DECIMAL(10,2),
  FOREIGN KEY (OrderId) REFERENCES Orders(Id),
  FOREIGN KEY (MenuItemId) REFERENCES MenuItems(Id)
);

-- Payments
CREATE TABLE Payments (
  Id INT PRIMARY KEY IDENTITY,
  OrderId INT NOT NULL,
  Amount DECIMAL(10,2),
  Method VARCHAR(50),
  Status VARCHAR(50),
  TransactionId VARCHAR(255),
  CreatedAt DATETIME,
  FOREIGN KEY (OrderId) REFERENCES Orders(Id)
);
```

---

## ✨ Features to Try

### 1. Customer Features
- [ ] Register new account
- [ ] Login to customer portal
- [ ] Browse menu items
- [ ] Filter by category
- [ ] Search for items
- [ ] Add items to cart
- [ ] Modify cart quantities
- [ ] Remove items
- [ ] Proceed to checkout
- [ ] Place order
- [ ] Track order in real-time
- [ ] View order history

### 2. Admin Features
- [ ] Login as admin
- [ ] View dashboard with stats
- [ ] View all orders
- [ ] Update order status
- [ ] Change status → customer tracking updates
- [ ] View all customers
- [ ] View payment records
- [ ] Manage menu items
- [ ] Add new menu items
- [ ] Edit item prices

### 3. Technical Features
- [ ] Real-time order updates (no refresh!)
- [ ] JWT authentication
- [ ] Admin authorization
- [ ] Cart calculations
- [ ] Order confirmation email (optional)
- [ ] SignalR real-time notifications

---

## 🚀 Next Steps After Setup

1. **Test Locally** ← You are here
2. **Add Unit Tests**
   - Install: `NUnit` or `xUnit`
   - Create: `PrismitaCloudKitchen.Tests` project

3. **Add Logging**
   - NuGet: `Serilog.AspNetCore`
   - Configure in `Program.cs`

4. **Add Email Notifications**
   - NuGet: `MailKit`
   - Create `EmailService.cs`

5. **Deploy to Azure**
   - Azure App Service
   - Azure SQL Database
   - Azure DevOps for CI/CD

6. **Create MAUI Desktop App** (Optional)
   - New project: `PrismitaCloudKitchen.Desktop`
   - Type: MAUI
   - Call same API endpoints

---

## 💡 Architecture Notes

- **Frontend:** Blazor Server-side Rendering (SSR)
- **Backend:** ASP.NET Core minimal APIs + controllers
- **Database:** Entity Framework Core with SQL Server
- **Real-time:** SignalR for order updates
- **Authentication:** JWT tokens in headers
- **Authorization:** Role-based (Customer/Admin)

---

## 📊 API Examples

### Login
```csharp
POST /api/auth/login
Content-Type: application/json

{
  "email": "customer@test.com",
  "password": "password123"
}

Response: { "token": "eyJhbGciOiJIUzI1NiIs..." }
```

### Get Menu Items
```csharp
GET /api/menu?category=Biryani

Response: [
  { "id": 1, "name": "Chicken Biryani", "price": 250, "category": "Biryani" },
  { "id": 2, "name": "Veg Biryani", "price": 180, "category": "Biryani" }
]
```

### Add to Cart
```csharp
POST /api/cart/add
Authorization: Bearer <token>
Content-Type: application/json

{ "menuItemId": 1, "quantity": 3 }
```

### Place Order
```csharp
POST /api/orders
Authorization: Bearer <token>
Content-Type: application/json

{
  "deliveryAddress": "123 Main St",
  "phone": "9876543210",
  "paymentMethod": "UPI"
}
```

---

## 🎓 Learning Path

If you need to learn Blazor:
1. [Microsoft Docs: Blazor](https://docs.microsoft.com/aspnet/core/blazor)
2. [Blazor Components](https://docs.microsoft.com/aspnet/core/blazor/components)
3. [Blazor Forms](https://docs.microsoft.com/aspnet/core/blazor/forms-validation)
4. [Blazor Authentication](https://docs.microsoft.com/aspnet/core/blazor/security)

---

## 🎬 Demo Walkthrough

1. **Start App** → F5
2. **Register** → New account
3. **Browse Menu** → See 8 items
4. **Add Cart** → 3 Biryani + 2 Naan
5. **Checkout** → Place order
6. **Track** → See order status
7. **Admin** → Login, update status
8. **Watch** → Customer tracking updates real-time!

---

## 🔐 Security Checklist

- ✅ Password hashing (bcrypt)
- ✅ JWT token validation
- ✅ HTTPS enabled
- ✅ CORS configured
- ✅ Input validation
- ✅ SQL injection protection
- ✅ Admin authorization checks
- ✅ Session security

---

## 📞 Need Help?

### Check These Files First:
1. `README.md` - Overview
2. `Program.cs` - Configuration
3. `PrismitaDbContext.cs` - Database schema
4. `Models/` - Domain models
5. `Controllers/` - API endpoints

### Common Questions:
- **How do I change the port?** → Edit `launchSettings.json`
- **How do I change database?** → Edit `appsettings.json`
- **How do I add a user?** → Use seeding in `SeedData.cs`
- **How do I deploy?** → Follow Azure deployment guide

---

## ✅ Verification Checklist

After setup, verify:
- [ ] Solution builds without errors
- [ ] Database created (LocalDB)
- [ ] App runs at localhost:5000
- [ ] Login page loads
- [ ] Can login as customer
- [ ] Can browse menu
- [ ] Can add to cart
- [ ] Can place order
- [ ] Can login as admin
- [ ] Admin dashboard shows data

**If all checked: You're ready to code! 🎉**

---

**Enjoy building with .NET! 🍔💻**
