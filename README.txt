=====================================================================
  GRAND LUXE HOTEL MANAGEMENT SYSTEM
  ASP.NET Core MVC (.NET 8) — University Project
=====================================================================

ADMIN CREDENTIALS
-----------------
  Username : admin
  Password : admin123

TECHNOLOGY STACK
-----------------
  Framework  : ASP.NET Core MVC (.NET 8)
  Database   : SQL Server (LocalDB)
  ORM        : Entity Framework Core 8
  Auth       : Session-based Admin Login
  Password   : BCrypt.Net-Next (hashing)
  Frontend   : Bootstrap 5.3, Bootstrap Icons, Vanilla JS
  Validation : Data Annotations + jQuery Unobtrusive Validation

PROJECT STRUCTURE
-----------------
  GrandLuxeHotel/
  ├── GrandLuxeHotel.csproj          NuGet packages + project config
  ├── Program.cs                     App bootstrap, DI, middleware, seeder
  ├── appsettings.json               SQL Server connection string
  ├── Data/
  │   ├── ApplicationDbContext.cs    EF Core DbContext (4 DbSets)
  │   └── DbSeeder.cs                Seeds admin + 4 rooms on first run
  ├── Models/
  │   ├── Admin.cs                   Admin model
  │   ├── Room.cs                    Room model
  │   ├── Customer.cs                Customer model
  │   ├── Booking.cs                 Booking model (FK to Customer+Room)
  │   └── ViewModels/
  │       ├── LoginViewModel.cs      Admin login form
  │       ├── BookingViewModel.cs    Guest booking form
  │       └── DashboardViewModel.cs  Dashboard statistics
  ├── Controllers/
  │   ├── HomeController.cs          Index, Rooms, RoomDetails, Contact
  │   ├── BookingController.cs       Create (GET/POST), Success
  │   ├── AdminController.cs         Login, Logout, Dashboard
  │   ├── RoomController.cs          CRUD for rooms
  │   ├── CustomerController.cs      List, Edit, Delete customers
  │   └── BookingManagementController.cs  List, Delete bookings
  ├── Filters/
  │   └── AdminAuthFilter.cs         [AdminAuth] attribute — session guard
  ├── Helpers/
  │   └── RoomHelper.cs              StatusBadge() + GetImage() for views
  ├── Views/
  │   ├── Shared/
  │   │   ├── _Layout.cshtml         Public navbar + footer
  │   │   ├── _AdminLayout.cshtml    Admin sidebar + topbar
  │   │   └── _ValidationScriptsPartial.cshtml
  │   ├── Home/          Index, Rooms, RoomDetails, Contact
  │   ├── Booking/       Create, Success
  │   ├── Admin/         Login, Dashboard
  │   ├── Room/          Index, Create, Edit, Delete
  │   ├── Customer/      Index, Edit, Delete
  │   └── BookingManagement/  Index, Delete
  └── wwwroot/
      ├── css/style.css              Custom hotel theme (matches HTML version)
      └── js/site.js                 Shared JS utilities

HOW TO RUN IN VISUAL STUDIO 2022
---------------------------------
  Step 1: Open Visual Studio 2022
  Step 2: File → Open → Project/Solution → select GrandLuxeHotel.csproj
  Step 3: Wait for NuGet restore (automatic)
  Step 4: Open Package Manager Console (Tools → NuGet PM → PMC)
  Step 5: Run:   Update-Database
          (This creates HotelManagementDB and seeds admin + rooms)
  Step 6: Press F5 (or Ctrl+F5) to run
  Step 7: Browser opens at https://localhost:XXXX/

  Alternative (CLI):
    dotnet restore
    dotnet ef database update
    dotnet run

DATABASE
---------
  Connection string (appsettings.json):
    Server=(localdb)\MSSQLLocalDB;Database=HotelManagementDB;
    Trusted_Connection=True;MultipleActiveResultSets=true

  Tables created automatically:
    Admins     — AdminId, Username, Password (BCrypt)
    Rooms      — RoomId, RoomNumber, RoomType, Price, Status, Description, ImageUrl
    Customers  — CustomerId, FullName, Email, Phone, CreatedAt
    Bookings   — BookingId, CustomerId, RoomId, CheckIn, CheckOut, TotalAmount, CreatedAt

  Seed data (auto-inserted on first run):
    Admin  : admin / admin123
    Rooms  : Room 101 Standard, Room 201 Deluxe, Room 301 Family, Room 401 Suite

NOTE ON MIGRATIONS
------------------
  This project uses db.Database.EnsureCreated() in Program.cs for
  simplicity. If you want to use EF Migrations instead:

    1. Remove the EnsureCreated() call from Program.cs
    2. In PMC run:
         Add-Migration InitialCreate
         Update-Database

NUGET PACKAGES (auto-restored)
--------------------------------
  Microsoft.EntityFrameworkCore               8.0.0
  Microsoft.EntityFrameworkCore.SqlServer     8.0.0
  Microsoft.EntityFrameworkCore.Tools         8.0.0
  Microsoft.EntityFrameworkCore.Design        8.0.0
  BCrypt.Net-Next                             4.0.3

URL ROUTES
----------
  /                       Home page
  /Home/Rooms             All rooms (filter by type/status)
  /Home/RoomDetails/{id}  Single room detail
  /Home/Contact           Contact page
  /Booking/Create         Guest booking form
  /Booking/Success/{id}   Booking confirmation
  /Admin/Login            Admin login
  /Admin/Dashboard        Dashboard (requires login)
  /Room                   Room CRUD
  /Customer               Customer management
  /BookingManagement      Booking management

=====================================================================
