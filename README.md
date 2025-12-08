# Secure Online Shopping Mart - Complete DevOps Implementation

## 🎯 Competition Project + DevOps Assignment
A secure online shopping application featuring a **Password-Protected DLL** for product CRUD operations, built with ASP.NET Core 9, PostgreSQL, and React. **NEW**: Complete DevOps pipeline with automated Selenium testing, Jenkins CI/CD, and Docker containerization.

## 📋 Project Overview
This project demonstrates enterprise-level security practices AND DevOps automation with:
- **Password-Protected DLL**: Only authenticated users can access product management functions
- **JWT Authentication**: Secure user authentication and authorization
- **Role-Based Access Control**: Admin and user roles with different permissions
- **RESTful API**: Clean, well-structured ASP.NET Core 9 Web API with health endpoints
- **Modern Frontend**: React with Vite and Tailwind CSS
- **🆕 Automated Testing**: 17 Selenium test cases covering all features
- **🆕 CI/CD Pipeline**: Jenkins automation with GitHub webhook integration
- **🆕 Containerization**: Docker containers for complete stack (API, Frontend, Tests)
- **🆕 Infrastructure as Code**: Docker Compose for local development

## 🏗️ Architecture

### Tech Stack
- **Backend**: ASP.NET Core 8 Web API (C#)
- **DLL**: .NET 9 Class Library with BCrypt password protection
- **Frontend**: React 18 + Vite + Tailwind CSS
- **Database**: PostgreSQL 16+
- **Authentication**: JWT (JSON Web Tokens)
- **Password Hashing**: BCrypt.Net

### Project Structure
```
ShoppingMart/
├── backend/                     # ASP.NET Core 8 Web API
│   ├── Controllers/
│   │   ├── AuthController.cs
│   │   └── ProductsController.cs
│   ├── Models/
│   │   ├── User.cs
│   │   ├── Product.cs
│   │   ├── Cart.cs
│   │   ├── Order.cs
│   │   ├── OrderItem.cs
│   │   └── DTOs/
│   │       ├── UserDto.cs
│   │       ├── ProductDto.cs
│   │       ├── CartDto.cs
│   │       └── OrderDto.cs
│   ├── Services/
│   │   ├── JwtService.cs
│   │   ├── AuthService.cs
│   │   └── ProductService.cs
│   ├── Data/
│   │   └── ShoppingMartDbContext.cs
│   ├── Program.cs
│   └── appsettings.json
│
├── libs/                        # Password-Protected DLL
│   ├── ProductManager.cs        # Main DLL with CRUD operations
│   └── ShoppingLib.csproj
│
├── frontend/                    # React Application
│   ├── src/
│   │   ├── components/         # React components
│   │   ├── pages/              # Page components
│   │   ├── context/            # React context for state
│   │   ├── services/           # API service layer
│   │   └── App.jsx
│   └── package.json
│
├── database/                    # SQL Scripts
│   └── init_schema.sql         # Database initialization
│
├── context.md                   # Project context and requirements
└── README.md                    # This file
```

## 🔐 Security Features

### 1. Password-Protected DLL
The `ProductManager` class in `libs/ProductManager.cs` requires authentication before any CRUD operation:

```csharp
// Initialize with password
var manager = new ProductManager(connectionString, "YourSecurePassword");

// Must authenticate before using
bool isAuth = manager.Authenticate("YourSecurePassword");

// Now can perform CRUD operations
int productId = manager.CreateProduct("Laptop", "Description", 999.99m, 50);
```

**Key Features:**
- BCrypt password hashing for secure password storage
- Authentication required before every operation
- Throws `UnauthorizedAccessException` if not authenticated
- Full CRUD operations: Create, Read, Update, Delete, Search

### 2. JWT Authentication
- Token-based authentication with 24-hour expiration
- Role-based claims (admin/user)
- Secure token validation and refresh

### 3. Database Security
- Parameterized queries prevent SQL injection
- Password hashing with BCrypt
- Foreign key constraints ensure data integrity
- Check constraints validate data ranges

## 🚀 Setup Instructions

### Prerequisites
- .NET 8 SDK or later
- PostgreSQL 16+ installed and running
- Node.js 18+ and npm
- VS Code or Visual Studio

### 1. Database Setup

#### Install PostgreSQL
Download and install from [postgresql.org](https://www.postgresql.org/download/)

#### Create Database
```sql
-- Connect to PostgreSQL
psql -U postgres

-- Create database
CREATE DATABASE ShoppingMartDB;

-- Connect to the database
\c ShoppingMartDB

-- Run the schema script
\i 'path/to/database/init_schema.sql'
```

**Or** run the SQL script directly:
```powershell
cd "D:\Projects\baray projects\Online Shopping Mart\database"
psql -U postgres -d ShoppingMartDB -f init_schema.sql
```

### 2. Backend Setup

#### Update Connection String
Edit `backend/appsettings.Development.json`:
```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Host=localhost;Database=ShoppingMartDB;Username=postgres;Password=YOUR_PASSWORD"
  }
}
```

#### Build and Run
```powershell
cd "D:\Projects\baray projects\Online Shopping Mart\backend"
dotnet restore
dotnet build
dotnet run
```

The API will be available at:
- **HTTP**: http://localhost:5000
- **HTTPS**: https://localhost:5001
- **Swagger UI**: https://localhost:5001 (or http://localhost:5000)

### 3. DLL Build
```powershell
cd "D:\Projects\baray projects\Online Shopping Mart\libs"
dotnet build
```

The DLL will be built to: `libs/bin/Debug/net9.0/ShoppingLib.dll`

### 4. Frontend Setup

#### Install Dependencies
```powershell
cd "D:\Projects\baray projects\Online Shopping Mart\frontend"

# Create package.json if not exists
npm init -y

# Install dependencies
npm install react react-dom react-router-dom axios
npm install -D vite @vitejs/plugin-react tailwindcss postcss autoprefixer
npm install @headlessui/react @heroicons/react
```

#### Create Vite Config
Create `frontend/vite.config.js`:
```javascript
import { defineConfig } from 'vite'
import react from '@vitejs/plugin-react'

export default defineConfig({
  plugins: [react()],
  server: {
    port: 5173,
    proxy: {
      '/api': {
        target: 'http://localhost:5000',
        changeOrigin: true
      }
    }
  }
})
```

#### Run Frontend
```powershell
npm run dev
```

Frontend will be available at: http://localhost:5173

## 📡 API Endpoints

### Authentication
| Method | Endpoint | Description | Auth Required |
|--------|----------|-------------|---------------|
| POST | `/api/auth/register` | Register new user | No |
| POST | `/api/auth/login` | Login user | No |

### Products
| Method | Endpoint | Description | Auth Required |
|--------|----------|-------------|---------------|
| GET | `/api/products` | Get all products | No |
| GET | `/api/products/{id}` | Get product by ID | No |
| POST | `/api/products` | Create product | Admin only |
| PUT | `/api/products/{id}` | Update product | Admin only |
| DELETE | `/api/products/{id}` | Delete product | Admin only |
| GET | `/api/products/search?q={term}` | Search products | No |
| GET | `/api/products/category/{category}` | Get by category | No |

## 🧪 Testing the DLL

### Sample Test Code
```csharp
using ShoppingLib;

// Initialize with connection string and password
var connString = "Host=localhost;Database=ShoppingMartDB;Username=postgres;Password=admin123";
var manager = new ProductManager(connString, "SecurePassword123");

// Authenticate
if (manager.Authenticate("SecurePassword123"))
{
    // Create a product
    int id = manager.CreateProduct(
        name: "Gaming Laptop",
        description: "High-performance gaming laptop",
        price: 1499.99m,
        stock: 25,
        category: "Electronics",
        imageUrl: "https://example.com/laptop.jpg"
    );
    Console.WriteLine($"Product created with ID: {id}");
    
    // Read product
    var product = manager.GetProductById(id);
    Console.WriteLine($"Product: {product["name"]} - ${product["price"]}");
    
    // Update product
    manager.UpdateProduct(id, price: 1399.99m, stock: 30);
    
    // Search products
    var results = manager.SearchProducts("gaming");
    Console.WriteLine($"Found {results.Count} products");
    
    // Delete product
    manager.DeleteProduct(id);
}
```

## 🔑 Default Credentials

### Admin User (Pre-seeded in database)
- **Username**: admin
- **Email**: admin@shoppingmart.com
- **Password**: Admin@123 (Note: hashed in database)

### DLL Access Password
Configure in `appsettings.json` or use in code:
```csharp
var manager = new ProductManager(connectionString, "YourSecureDLLPassword");
```

## 🛠️ Development

### Build All Projects
```powershell
# From project root
cd "D:\Projects\baray projects\Online Shopping Mart"

# Build backend
cd backend
dotnet build

# Build DLL
cd ../libs
dotnet build

# Install frontend dependencies
cd ../frontend
npm install
```

### Run All Components
```powershell
# Terminal 1: Backend API
cd backend
dotnet run

# Terminal 2: Frontend
cd frontend
npm run dev
```

## 📊 Database Schema

### Users Table
- `id` (SERIAL PRIMARY KEY)
- `username` (VARCHAR(50) UNIQUE NOT NULL)
- `email` (VARCHAR(100) UNIQUE NOT NULL)
- `hashed_password` (VARCHAR(255) NOT NULL)
- `role` (VARCHAR(10) CHECK: 'admin' or 'user')
- `created_at`, `updated_at` (TIMESTAMP)

### Products Table
- `id` (SERIAL PRIMARY KEY)
- `name` (VARCHAR(100) NOT NULL)
- `description` (TEXT)
- `price` (DECIMAL(10,2) NOT NULL)
- `stock` (INT NOT NULL)
- `category` (VARCHAR(50))
- `image_url` (VARCHAR(255))
- `created_at`, `updated_at` (TIMESTAMP)

### Cart Table
- `id` (SERIAL PRIMARY KEY)
- `user_id` (INT FOREIGN KEY)
- `product_id` (INT FOREIGN KEY)
- `quantity` (INT CHECK > 0)
- `created_at` (TIMESTAMP)

### Orders Table
- `id` (SERIAL PRIMARY KEY)
- `user_id` (INT FOREIGN KEY)
- `order_total` (DECIMAL(10,2))
- `status` (VARCHAR(20))
- `shipping_address` (TEXT)
- `timestamp` (TIMESTAMP)

### OrderItems Table
- `id` (SERIAL PRIMARY KEY)
- `order_id` (INT FOREIGN KEY)
- `product_id` (INT FOREIGN KEY)
- `quantity` (INT CHECK > 0)
- `price` (DECIMAL(10,2))
- `created_at` (TIMESTAMP)

## 🎨 Frontend Pages (To Be Implemented)

1. **Login/Register Page** - User authentication
2. **Product Listing** - Browse all products
3. **Product Details** - View single product
4. **Shopping Cart** - Manage cart items
5. **Checkout** - Place orders
6. **Admin Dashboard** - Manage products (admin only)
7. **Order History** - View past orders

## 📝 Environment Variables

Create `.env` file in backend:
```env
ConnectionStrings__DefaultConnection=Host=localhost;Database=ShoppingMartDB;Username=postgres;Password=your_password
Jwt__SecretKey=YourSuperSecretJWTKey
Jwt__Issuer=ShoppingMartAPI
Jwt__Audience=ShoppingMartClient
```

## 🚨 Important Notes

1. **Security**: Change all default passwords before production
2. **CORS**: Frontend origin is configured for localhost:5173
3. **DLL Password**: Store securely, never commit to source control
4. **Database**: Backup regularly
5. **JWT Secret**: Use strong, random secret key

## 📦 Dependencies

### Backend (.NET 8)
- Microsoft.EntityFrameworkCore (8.0.0)
- Microsoft.EntityFrameworkCore.Design (8.0.0)
- Npgsql.EntityFrameworkCore.PostgreSQL (8.0.0)
- Microsoft.AspNetCore.Authentication.JwtBearer (8.0.0)
- BCrypt.Net-Next (4.0.3)
- System.IdentityModel.Tokens.Jwt (8.0.0)

### DLL (.NET 9)
- Npgsql (8.0.0)
- BCrypt.Net-Next (4.0.3)

### Frontend (React 18)
- react & react-dom
- react-router-dom
- axios
- @headlessui/react
- @heroicons/react
- tailwindcss

## 🚀 DevOps Implementation (CSC483 Assignment 3)

### Automated Testing with Selenium

**📊 Test Suite Statistics**:
- **Total Tests**: 17
- **Coverage**: Authentication, Products, Cart, Checkout, Admin, Navigation
- **Framework**: Selenium 4.15.2 + Pytest 7.4.3
- **Browser**: Chrome (Headless)
- **Language**: Python 3.11

**Test Categories**:
- Authentication (4 tests): Registration, Login, Invalid credentials
- Product Browsing (3 tests): Page load, Search, Details display
- Shopping Cart (5 tests): Add, Remove, Update quantity, View cart
- Checkout (2 tests): Valid checkout, Empty cart prevention
- Admin Panel (1 test): Add product
- Navigation (2 tests): Navbar links, Logout

**Location**: `/tests/test_shopping_mart.py`  
**Documentation**: `/tests/README.md` (500+ lines)

### CI/CD Pipeline with Jenkins

**🔧 Pipeline Architecture**:
1. **Trigger**: GitHub push webhook
2. **Checkout**: Clone code from GitHub
3. **Build**: Create Docker image with test environment
4. **Test**: Execute 17 Selenium tests in headless Chrome
5. **Report**: Generate HTML test report
6. **Notify**: Email results to committer (✅ Pass / ❌ Fail)
7. **Archive**: Store artifacts for review

**Features**:
- ✅ Automatic trigger on GitHub push
- ✅ Email notifications with detailed results
- ✅ HTML test report generation
- ✅ Docker containerized test execution
- ✅ Multi-stage build optimization
- ✅ Artifact archival

**Files**:
- `Jenkinsfile`: Complete pipeline definition
- `JENKINS_SETUP.md`: 500+ line setup guide for AWS EC2

### Docker Containerization

**🐳 Containerized Services**:

1. **Test Container** (`tests/Dockerfile`)
   - Python 3.11 + Selenium + Chrome
   - Multi-stage build for optimization
   - Headless Chrome for CI/CD
   - HTML report generation

2. **Backend Container** (`backend/Dockerfile`)
   - ASP.NET Core 9
   - Multi-stage build
   - Health check endpoints
   - Database migration on startup

3. **Frontend Container** (`frontend/Dockerfile`)
   - Node.js 20 build stage
   - Nginx static file server
   - Gzip compression
   - SPA routing support

4. **Database Container** (PostgreSQL 16)
   - Automatic schema initialization
   - Seed data loading
   - Volume persistence

**Orchestration**: `docker-compose.yml`
- Manages all services
- Environment variable injection
- Health checks on all containers
- Network isolation

**Quick Start**:
```bash
# Build and run complete stack
docker-compose up -d

# Run with tests included
docker-compose --profile test up -d

# View logs
docker-compose logs -f backend

# Stop all services
docker-compose down
```

### Infrastructure & Deployment

**AWS EC2 Setup Guide** (`JENKINS_SETUP.md`):
- Step-by-step EC2 instance launch
- Docker installation and configuration
- Jenkins installation and plugins
- Email notification setup (SMTP)
- GitHub Personal Access Token generation
- Webhook configuration
- Security best practices
- Troubleshooting guide

**Local Development** (`QUICKSTART.md`):
- Environment setup instructions
- Running tests locally
- Running tests in Docker
- Debugging tips
- Common commands reference

## 🏆 DevOps & Competition Highlights

### DevOps Achievements:
1. ✅ **17 Comprehensive Selenium Tests** - Full application coverage
2. ✅ **Automated CI/CD Pipeline** - Jenkins with GitHub integration
3. ✅ **Containerized Testing** - Docker with headless Chrome
4. ✅ **Email Notifications** - Automated test result delivery
5. ✅ **Infrastructure as Code** - Docker Compose + Dockerfiles
6. ✅ **Complete Documentation** - 1000+ lines of setup guides
7. ✅ **Health Monitoring** - Health endpoints + Docker healthchecks
8. ✅ **Multi-Stage Builds** - Optimized container images

### Original Competition Features:
1. ✅ **Secure DLL with Password Protection**
2. ✅ **Full CRUD Operations via DLL**
3. ✅ **JWT Authentication System**
4. ✅ **Role-Based Authorization**
5. ✅ **Clean Architecture & Separation of Concerns**
6. ✅ **Production-Ready Error Handling**
7. ✅ **Database Constraints & Data Integrity**
8. ✅ **RESTful API Design**
9. ✅ **Modern Tech Stack**
10. ✅ **Security Best Practices**

## 📖 Documentation Guide

| Document | Purpose | Size |
|----------|---------|------|
| `ASSIGNMENT_REPORT.md` | Complete assignment report with rubric, evidence, architecture | 500+ lines |
| `JENKINS_SETUP.md` | Step-by-step Jenkins + EC2 infrastructure setup | 500+ lines |
| `QUICKSTART.md` | Quick start guide for local dev, Docker, and Jenkins | 400+ lines |
| `tests/README.md` | Test suite documentation and reference | 500+ lines |
| `tests/.gitignore` | Git ignore rules for test artifacts | 40 lines |
| `tests/conftest.py` | Pytest fixtures and configuration | 80 lines |
| `tests/pytest.ini` | Pytest settings and markers | 30 lines |
| `tests/requirements.txt` | Python dependencies | 10 lines |
| `tests/.env.example` | Environment variables template | 15 lines |

## 📄 License
This project is created for educational/competition purposes.

## 👨‍💻 Author
Competition Participant - November 2025

---
**Time Remaining**: < 2.5 hours  
**Status**: Backend ✅ | DLL ✅ | Frontend 🚧 | Database ✅
