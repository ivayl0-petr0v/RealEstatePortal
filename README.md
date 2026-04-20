
# 🏠 RealEstatePortal - ASP.NET Core 8 Web Application

A **full-featured real estate management platform** built with ASP.NET Core 8, designed to connect property agents with buyers and tenants. This project demonstrates modern clean architecture principles with a layered repository pattern, service-oriented design, and comprehensive identity management.

> *Developed as part of the SoftUni ASP.NET Advanced course (February 2026)*

---

## 🛠️ Tech Stack

| Component | Technology |
|-----------|-----------|
| **Framework** | ASP.NET Core 8.0 |
| **UI** | Razor Pages/Views, Bootstrap 5, JavaScript |
| **Database** | Microsoft SQL Server |
| **ORM** | Entity Framework Core (Code-First) |
| **Authentication** | ASP.NET Core Identity |
| **Architecture** | Clean/Layered Architecture with Repository Pattern |

---

## 🌟 Core Features

### 🔍 **User Features**
- **Advanced Property Search:** Filter by type, price range, location
- **Property Gallery:** Multi-image galleries with detailed technical specifications
- **Favorites Management:** Save properties to personal wishlists

### 💼 **Agent Features**
- **Full Listing Management:** Create, read, update, and delete property listings
- **Property Details Management:** Manage images, features, and specifications
- **Agent Profile:** Showcase agent information and language capabilities

### 🛡️ **Administrative Panel**
- **Property Management:** View and Delete available properties
- **Platform Overview:** Monitor all listings and user activity
- **Role-Based Access Control:** Admin, Agent, and User roles

---

## ✅ Default Seeded Accounts

To make testing easier, the application comes with pre-seeded accounts for each role. You can use these credentials to explore different access levels:

| Role | Email | Password |
| :--- | :--- | :--- |
| **Admin** | `admin@test.com` | `Admin123!` |
| **Agent** | `testuser@example.com` | `test123` |

---

## 🏗️ Project Architecture

### **Layered Structure**
```text
RealEstatePortal.sln
│
├── 🗄️ Data Layer (Data)
│   ├── RealEstatePortal.Data          # EF Core DbContext, Configurations, Migrations & Repository
│   ├── RealEstatePortal.Data.Common   # Entity Validation Constants, Global Constants
│   └── RealEstatePortal.Data.Models   # Database Entities and Enums
│
├── 🧠 Service Layer (Services)
│   └── RealEstatePortal.Services.Core # Business Logic Implementation
│
├── 🧪 Testing Layer (Tests)
│   └── RealEstatePortal.Web           #  Unit testing using NUnit
│
├── 🌐 Presentation Layer (Web)
│   ├── RealEstatePortal.Web           # ASP.NET Core MVC (Controllers, Views, wwwroot, Areas)
│   └── RealEstatePortal.ViewModels    # DTOs & ViewModels (Decoupled from Data Models)
│
└── 🔧 Common / Shared
    └── RealEstatePortal.Common       # Global Constants, Validation Constants, Helpers, Output Messages and Exception Messages
```
---

## 📚 Project Structure Details

### **Data Layer**
- Entity configurations using Fluent API
- Database seeding configurations
- Migration history management
- The repository pattern abstracts data access logic and provides a clean interface for the service layer

### **Service Layer**
Available services:
- `IAgentService` - Agent management
- `IRealEstateService` - Property listing operations
- `ICategoryService` - Property type management
- `ICityService` - City management
- `IFeatureService` - Amenity management

### **Web Layer**
- MVC Controllers for main application logic
- Areas for admin functionality
- Razor Views with Bootstrap 5 styling
- Static assets (CSS, JavaScript, images)

### **ViewModels**
DTOs for clean data transfer between layers

---


## **Key Design Patterns**
- **Repository Pattern:** Abstracted data access through `IBaseRepository` and `IAgentRepository`
- **Dependency Injection:** Service registration in `Program.cs`
- **Entity Configuration:** Fluent API configurations for clean model mapping
- **Service Layer:** Separation of concerns with dedicated services for each domain

---

## 📦 Database Models

The solution includes the following primary entities:

| Model | Purpose |
|-------|---------|
| `RealEstate` | Core property listing entity |
| `Agent` | Property agent information |
| `Category` | Property types (Apartment, House, etc.) |
| `City` | Available locations |
| `Feature` | Property amenities/features |
| `RealEstateFeature` | Many-to-many relationship for property features |
| `RealEstateImage` | Property image storage |
| `Inquiry` | User inquiries about properties |
| `Language` | Supported languages |
| `AgentLanguage` | Agent language capabilities |
| `UserFavoriteRealEstate` | User wishlist items |
| `ApplicationUser` | Extended identity user with agent details |

---

## ✅ Default Test Accounts

For quick testing, use these pre-seeded credentials:

| Role | Email | Password |
|------|-------|----------|
| 🔐 **Admin** | `admin@test.com` | `Admin123!` |
| 🏢 **Agent** | `testuser@example.com` | `test123` |

---

## 🚀 Getting Started

### Prerequisites
- .NET 8 SDK or higher
- SQL Server (2019 or later)
- Visual Studio 2022+ or VS Code

### Installation

**1. Clone the repository**
```bash
git clone https://github.com/ivayl0-petr0v/RealEstatePortal.git
cd RealEstatePortal
```

**2. Restore dependencies**
```bash
dotnet restore
```

**3. Configure the database connection**
- Update `appsettings.Development.json`:
```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=YOUR_SERVER_NAME;Database=RealEstatePortalDb;Trusted_Connection=True;MultipleActiveResultSets=true"
  }
}
```

**4. Apply database migrations**
```bash
cd src/RealEstatePortal.Web
dotnet ef database update
```

**5. Run the application**
```bash
dotnet run
```

---

## 🗄️ Database Setup

The project uses **Entity Framework Core** with a **Code-First** approach.

### Create and Update Database

**Create a new migration**
```bash
dotnet ef migrations add MigrationName
```

**Update database to latest migration**
```bash
dotnet ef database update
```

**View pending migrations**
```bash
dotnet ef migrations list
```

### Database Seeding
The `DbContext` includes configuration for:
- Default roles (Admin, Agent, User)
- Admin user account
- Initial categories, cities, features, and languages
- Sample property listings

---

## 🧪 Testing
**Run unit tests using:**
```bash
dotnet test
```

Tests are located in `RealEstatePortal.Services.Tests`

---

## 📸 Screenshots

### Home Page
Browse and search available properties with advanced filtering options
![Home Page](./src/RealEstatePortal.Web/wwwroot/images/readme%20images/home.png)

---

### Property Listing Page
Detailed view with image gallery, specifications, and amenities
![Property Details](./src/RealEstatePortal.Web/wwwroot/images/readme%20images/properties.png)

---

### Property Details Page
Detailed view with image gallery, specifications, and amenities
![Property Details](./src/RealEstatePortal.Web/wwwroot/images/readme%20images/real-estate-details.png)

---

### Agent Listings Page
Manage your property listings - Create, edit, and delete properties
![Agent Dashboard](./src/RealEstatePortal.Web/wwwroot/images/readme%20images/agents.png)

---

### Agent Details Page
Detailed view with image gallery, specifications, and amenities
![Property Details](./src/RealEstatePortal.Web/wwwroot/images/readme%20images/agent-details.png)

---

### Admin Panel Page
Administrative interface for managing property types and categories
![Admin Categories](./src/RealEstatePortal.Web/wwwroot/images/readme%20images/admin-panel.png)

---

### User Favorites / Wishlist
Save and manage your favorite properties
![Favorites](./src/RealEstatePortal.Web/wwwroot/images/readme%20images/favorites.png)

---

## 🔐 Security Features

- **Identity Management:** ASP.NET Core Identity with role-based authorization
- **Password Security:** Hashed and salted passwords
- **HTTPS:** Enforced in production environments
- **CSRF Protection:** Built-in anti-forgery tokens in forms
- **HSTS:** HTTP Strict Transport Security enabled


## 🤝 Contributing

This is an educational project developed for the SoftUni ASP.NET Advanced course. Feel free to fork and modify for learning purposes.

---

## 📝 License

This project is for educational purposes. Please refer to the original repository for license details.

---

## 📞 Support

For issues or questions about this project, please open an issue on GitHub:
[Issues - RealEstatePortal](https://github.com/ivayl0-petr0v/RealEstatePortal/issues)

---

## ⭐ Acknowledgments

- **Course:** SoftUni ASP.NET Advanced (February 2026)
- **Framework:** [ASP.NET Core 8 Documentation](https://learn.microsoft.com/en-us/aspnet/core/)
- **Database:** [Entity Framework Core](https://learn.microsoft.com/en-us/ef/core/)

---

⭐ *If you find this project useful, please give it a star!*
