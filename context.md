# Project Context: Secure Online Shopping Mart
**Competition Task:** Build a secure shopping app with a Password-Protected DLL for CRUD operations.
**Time Remaining:** < 2.5 Hours.
**Strict Constraint:** ALL Code must be production-ready, secure, and follow the folder structure defined below.

## 1. Tech Stack
- **Backend:** ASP.NET Core 8 Web API (C#).
- **DLL:** .NET Core Class Library (C#) located in `/libs`.
- **Frontend:** React (Vite) + Tailwind CSS.
- **Database:** PostgreSQL.
- **IDE:** VS Code.

## 2. Project Structure & Marking Criteria
- `/backend`: Web API, handles Auth (JWT), Logging, and calls the DLL.
- `/frontend`: React app with Admin Panel and User Shopping view.
- `/libs`: Contains the `ShoppingLib` project (The DLL).
- `/database`: Contains SQL scripts.

## 3. Database Schema (PostgreSQL)
*Strictly enforce these types and constraints.*

```sql
CREATE TABLE Users (
    id SERIAL PRIMARY KEY,
    username VARCHAR(50) NOT NULL,
    email VARCHAR(100) UNIQUE NOT NULL,
    hashed_password VARCHAR(255) NOT NULL,
    role VARCHAR(10) CHECK (role IN ('admin', 'user')) NOT NULL
);

CREATE TABLE Products (
    id SERIAL PRIMARY KEY,
    name VARCHAR(100) NOT NULL,
    description TEXT,
    price DECIMAL(10,2) NOT NULL,
    stock INT NOT NULL
);

CREATE TABLE Cart (
    id SERIAL PRIMARY KEY,
    user_id INT REFERENCES Users(id),
    product_id INT REFERENCES Products(id),
    quantity INT NOT NULL CHECK (quantity > 0)
);

CREATE TABLE Orders (
    id SERIAL PRIMARY KEY,
    user_id INT REFERENCES Users(id),
    order_total DECIMAL(10,2) NOT NULL,
    status VARCHAR(20) DEFAULT 'Pending',
    timestamp TIMESTAMP DEFAULT CURRENT_TIMESTAMP
);