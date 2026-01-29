# 🎮 GGS - Advanced Video Game Management Platform

A modern web marketplace application for selling and managing video games, built with clean architecture and domain-driven design.

## 📋 Project Description

**GGS** (Game Management System) is a comprehensive platform that enables:

- 🛒 **Buying and selling** digital video games
- 💳 **Secure payments** with Stripe integration
- 👥 **User management** with cookie-based authentication
- 📊 **Vendor panel** to publish and manage products
- 🛡️ **Moderation** of reports and technical support
- 🏆 **Badge system** and challenges
- 📞 **Support center** for customer assistance

Implemented with **Clean Architecture** and **Domain-Driven Design (DDD)** following SOLID principles.

## 🏗️ Project Architecture

```
GGS_FINAL/
├── ApplicationCore/              # Domain Layer (No external dependencies)
│   ├── Domain/
│   │   ├── EN/                  # 11 Domain Entities
│   │   │   ├── User
│   │   │   ├── Vendor
│   │   │   ├── Moderator
│   │   │   ├── VideoGame
│   │   │   ├── Category
│   │   │   ├── Order
│   │   │   ├── Transaction
│   │   │   ├── Report
│   │   │   ├── Support
│   │   │   ├── Badge
│   │   │   └── Challenge
│   │   ├── Enums/               # 4 Enumerations
│   │   ├── CEN/                 # 11 Business Components (domain logic)
│   │   ├── CP/                  # 10 Transactional Use Cases
│   │   ├── DTOs/                # Data Transfer Objects
│   │   ├── Repositories/        # Repository Interfaces
│   │   └── Services/            # Domain Service Interfaces
│   └── ApplicationCore.csproj
│
├── GGS/                         # Presentation Layer (ASP.NET Core MVC)
│   ├── Controllers/             # 15 REST Controllers
│   ├── Views/                   # Razor Views
│   ├── Models/                  # ViewModels (12 models)
│   ├── Assemblers/              # Mappings (11 assemblers)
│   ├── Properties/
│   ├── wwwroot/                 # Static Files (CSS, JS, images)
│   ├── appsettings.json         # Configuration (Stripe, logging)
│   ├── appsettings.Development.json
│   ├── Program.cs               # Startup Configuration and DI
│   └── GGS.csproj
│
├── Infrastructure/              # Infrastructure Layer
│   ├── Repositories/            # Repository Implementation with NHibernate
│   ├── Services/                # Service Implementation
│   ├── NHibernate/              # ORM Mappings and Configuration
│   ├── SQL/                     # Database Scripts
│   ├── UnitOfWork/              # Unit of Work Pattern
│   ├── Utils/                   # Infrastructure Utilities
│   └── Infrastructure.csproj
│
├── InitializeDb/                # Database Initialization Utility
│   ├── Program.cs
│   └── InitializeDb.csproj
│
└── Solution.sln                 # Solution File
```

## 🎯 Applied Patterns and Principles

### Clean Architecture (Onion Architecture)
- ✅ **Layer separation** with centripetal dependencies
- ✅ **No coupling** to external frameworks or libraries in the domain
- ✅ **Test independence** - Easy to test

### Domain-Driven Design (DDD)
- ✅ **Domain entities** (EN) with encapsulated business logic
- ✅ **Business components** (CEN) as logic orchestrators
- ✅ **Use cases** (CP) as business transactions
- ✅ **Value Objects** and **Aggregates**
- ✅ **Repositories** as persistence abstraction

### Design Patterns
- ✅ **Repository Pattern** - Data access abstraction
- ✅ **Unit of Work Pattern** - Transaction management
- ✅ **Service Layer Pattern** - Application logic
- ✅ **DTO Pattern** - Data transfer between layers
- ✅ **Assembler Pattern** - Model conversion

## 🛠️ Technology Stack

### Backend
- **Framework**: ASP.NET Core 8.0
- **ORM**: NHibernate (Object-Relational Mapping)
- **Database**: SQL Server LocalDB
- **Architecture Pattern**: Clean Architecture + DDD
- **Authentication**: Cookie-based Authentication
- **Dependency Injection**: Built-in .NET Core

### Frontend
- **Technology**: Razor Pages (ASP.NET Core MVC)
- **Styling**: Bootstrap, Custom CSS
- **JavaScript**: Vanilla JS, jQuery (if applicable)

### External Integrations
- **Payments**: Stripe API (payment processing)
- **Security**: HTTPS, HSTS, CSRF Protection

### Libraries and Dependencies
- **Entity Mapping**: Newtonsoft.Json
- **Logging**: log4net
- **Dynamic Proxy**: Castle.DynamicProxy2, LinFu.DynamicProxy
- **JWT**: jose-jwt
- **Database**: Microsoft.Data.SqlClient

---

## 📊 Data Model

The project implements a complete model with **11 main entities** and their relationships:

### Domain Entities (EN)

| Entity | Description |
|--------|-------------|
| **User** | Customer who buys video games |
| **Vendor** | Person who publishes and sells video games |
| **Moderator** | Admin who manages reports and support |
| **VideoGame** | Product to sell |
| **Category** | Video game classification (RPG, FPS, etc.) |
| **Order** | Purchase order made |
| **Transaction** | Processed payment record |
| **Report** | User or inappropriate content report |
| **Support** | Technical support ticket |
| **Badge** | Achievements earned by users |
| **Challenge** | Challenges within video games |

### Main Relationships
```
User 1---* Order
User 1---* Report
User 1---* Badge
Vendor 1---* VideoGame
VideoGame *---1 Category
Order 1---1 Transaction
Moderator 1---* Report
Moderator 1---* Support
```

---

## ✅ Implemented Features

### 1️⃣ **CRUD Operations in Business Components (CEN)**

All **11 entities** have complete operations:

- ✅ **New** - Create new entity
- ✅ **Modify** - Edit entity
- ✅ **Destroy** - Delete entity
- ✅ **ReadOID** - Get by ID
- ✅ **ReadAll** - List all

**Entities with CRUD:**
User • Vendor • Moderator • VideoGame • Category • Order • Transaction • Report • Support • Badge • Challenge

### 2️⃣ **Authentication (Login)**

Login system implemented for 3 roles:

| Role | Method | Validation |
|------|--------|-----------|
| **User** | `UserCEN.Login` | Email + Password |
| **Vendor** | `VendorCEN.Login` | Email + Password |
| **Moderator** | `ModeratorCEN.Login` | Email + Password |

### 3️⃣ **Advanced Filters (ReadFilter)**

Implemented **7 search filters**:

1. `UserCEN.ReadFilterByName` - Search users by name
2. `UserCEN.ReadFilterByEmail` - Search by email
3. `UserCEN.ReadFilterByNickname` - Search by nickname
4. `VendorCEN.ReadFilterByEmail` - Search vendor by email
5. `ModeratorCEN.ReadFilterByEmail` - Search moderator by email
6. `VideoGameCEN.ReadFilterByPrice` - Filter by price range
7. `VideoGameCEN.ReadFilterByCategory` - Filter by genre

### 4️⃣ **Transactional Operations (CP - Use Cases)**

Implemented **10 complex use cases**:

| ID | Use Case | Description |
|----|----------|-------------|
| CP-01 | `ConfirmPurchaseCP` | Confirms purchase and generates transaction |
| CP-02 | `RegisterUserCP` | Registration with duplicate validation |
| CP-03 | `PublishVideoGameCP` | Publishes video game with vendor |
| CP-04 | `BuyVideoGamesCP` | Multiple purchase |
| CP-05 | `ReportUserCP` | Create user report |
| CP-06 | `SendSupportRequestCP` | Create support ticket |
| CP-07 | `AssignBadgeCP` | Award badge to user |
| CP-08 | `ManageReportCP` | Moderator processes reports |
| CP-09 | `CreateGameChallengeCP` | Create challenge |
| CP-10 | `FilterGamesByPriceCP` | Advanced search |

---

## 🚀 Installation and Configuration

### Prerequisites
- .NET 8.0 SDK or higher
- Visual Studio 2022 / VS Code
- SQL Server LocalDB (installed with Visual Studio)
- Git

### Installation Steps

1. **Clone the repository**
```bash
git clone https://github.com/usuario/GGS.git
cd GGS
```

2. **Restore NuGet dependencies**
```bash
dotnet restore
```

3. **Configure the database**
```bash
# Update migrations to LocalDB
dotnet ef database update --project Infrastructure --startup-project GGS
```

4. **Initialize test data**
```bash
# Run the InitializeDb project
dotnet run --project InitializeDb
```

5. **Run the application**
```bash
dotnet run --project GGS
# Or press F5 in Visual Studio
```

The application will be available at: `https://localhost:5001`

### Stripe Configuration

To process payments with Stripe:

1. Get credentials at [Stripe Dashboard](https://dashboard.stripe.com)
2. Edit `appsettings.json` in the `GGS` folder:

```json
{
  "Stripe": {
    "SecretKey": "your_secret_key_here",
    "PublishableKey": "your_publishable_key_here",
    "WebhookSecret": "your_webhook_secret_here"
  }
}
```

---

## 📚 Key Folder Structure

### ApplicationCore/Domain
```
ApplicationCore/Domain/
├── EN/                      # Entities (domain models)
│   ├── User.cs
│   ├── Vendor.cs
│   ├── Moderator.cs
│   └── ... (11 in total)
├── CEN/                     # Business Components
│   ├── UserCEN.cs           # User business logic
│   ├── VendorCEN.cs
│   └── ... (11 in total)
├── CP/                      # Use Cases
│   ├── ConfirmPurchaseCP.cs
│   ├── RegisterUserCP.cs
│   └── ... (10 in total)
├── DTOs/                    # Data Transfer Objects
├── Repositories/            # Repository Interfaces
└── Services/                # Service Interfaces
```

### GGS (Presentation)
```
GGS/
├── Controllers/             # HTTP Request Handling
│   ├── HomeController.cs
│   ├── UserController.cs
│   ├── VideoGameController.cs
│   └── ... (15 controllers)
├── Views/                   # Razor Views (.cshtml)
├── Models/                  # ViewModels
│   ├── UserViewModel.cs
│   ├── VideoGameViewModel.cs
│   └── ... (12 models)
├── Assemblers/              # EN <-> ViewModel Mappings
│   ├── UserAssembler.cs
│   └── ... (11 assemblers)
├── wwwroot/                 # Static Content
│   ├── css/
│   ├── js/
│   └── images/
└── Program.cs               # DI and Middleware Configuration
```

### Infrastructure
```
Infrastructure/
├── Repositories/            # Repository Implementation
│   ├── UserRepository.cs
│   └── ... (11 repositories)
├── Services/                # Service Implementation
│   ├── ConfigurationService.cs
│   ├── StripeService.cs
│   └── ...
├── NHibernate/              # ORM Configuration
│   ├── UserMapping.xml
│   └── ... (mappings)
├── UnitOfWork/              # Transaction Management
└── SQL/                     # Database Scripts
```

---

## 🔐 Security

### Security Implementations

✅ **Cookie-Based Authentication**
- Session management with 30-minute TimeSpan
- HttpOnly and Essential cookies
- Roles: User, Vendor, Moderator

✅ **HTTPS and HSTS**
- Forced HTTPS redirection
- HTTP Strict Transport Security enabled

✅ **CSRF Protection**
- Anti-Forgery tokens in forms
- Validation in POST/PUT/DELETE actions

✅ **Password Encryption**
- Secure storage in database
- Validation on login

✅ **Input Validation**
- Data sanitization
- Validation in models and controllers

---

## 🧪 Testing

### Test Structure
The project includes integrated validations in `InitializeDb`:

```csharp
// Validate CRUD
userCEN.New(user);
userCEN.Modify(user);
userCEN.Destroy(user);
userCEN.ReadOID(userId);

// Validate custom operations
var usersByBadge = userCEN.GetUsersByBadge(badgeId);

// Validate use cases
var registerCEN = new RegisterUserCP(userRepository);
registerCEN.Execute(user);
```

---

## 🤝 Contributing

To contribute to the project:

1. Fork the repository
2. Create a feature branch (`git checkout -b feature/AmazingFeature`)
3. Commit your changes (`git commit -m 'Add some AmazingFeature'`)
4. Push to the branch (`git push origin feature/AmazingFeature`)
5. Open a Pull Request

---

## 📄 License

This project is licensed under the MIT License. See [LICENSE](LICENSE) for more details.

---

## ✉️ Contact

**Arturo** - [@usuario](https://github.com/usuario)

Project Link: [https://github.com/usuario/GGS](https://github.com/usuario/GGS)

---

## 📊 Project Statistics

| Metric | Value |
|--------|-------|
| **Lines of Code** | ~5,000+ |
| **Domain Entities** | 11 |
| **Business Components (CEN)** | 11 |
| **Use Cases (CP)** | 10 |
| **Controllers** | 15 |
| **ViewModels** | 12 |
| **Repositories** | 11 |
| **Implemented Filters** | 7 |
| **Custom Operations** | 8 |
| **CRUD Coverage** | 100% |

---

**Last Updated**: January 2026
