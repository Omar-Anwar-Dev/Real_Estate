# 🏠 Real Estate Platform

<div align="center">

![.NET](https://img.shields.io/badge/.NET-10.0-512BD4?style=for-the-badge&logo=dotnet&logoColor=white)
![C#](https://img.shields.io/badge/C%23-239120?style=for-the-badge&logo=c-sharp&logoColor=white)
![SQL Server](https://img.shields.io/badge/SQL_Server-CC2927?style=for-the-badge&logo=microsoft-sql-server&logoColor=white)
![License](https://img.shields.io/badge/License-MIT-yellow?style=for-the-badge)

**A comprehensive real estate platform built with ASP.NET Core, featuring a RESTful API and MVC frontend.**

[Features](#-features) • [Tech Stack](#-tech-stack) • [Getting Started](#-getting-started) • [API Documentation](#-api-documentation) • [Project Structure](#-project-structure)

</div>

---

## ✨ Features

### 🔐 User Management
- **Secure Authentication** - Login & registration with password hashing
- **User Profiles** - Profile photos, contact details, and personal information
- **Favorites** - Save and manage favorite properties

### 🏡 Property Management
- **Advanced Filtering** - Filter by price, location, bedrooms, bathrooms, and amenities
- **Property Details** - Comprehensive listing information including images, descriptions, and amenities
- **Sorting & Pagination** - Sort by date, price, and more with paginated results

### 💬 Communication
- **Inquiry System** - Send and receive messages about properties
- **Property Owner Contact** - Direct communication with property owners

### 🛠️ RESTful API
- Full CRUD operations for Users, Properties, Cities, Favorites, and Inquiries
- Proper HTTP status codes (200, 401, 404, 500)
- Filter and search endpoints

---

## 🔧 Tech Stack

<table>
<tr>
<td align="center" width="96">
<img src="https://cdn.jsdelivr.net/gh/devicons/devicon/icons/csharp/csharp-original.svg" width="48" height="48" alt="C#" />
<br>C#
</td>
<td align="center" width="96">
<img src="https://cdn.jsdelivr.net/gh/devicons/devicon/icons/dotnetcore/dotnetcore-original.svg" width="48" height="48" alt=".NET" />
<br>.NET 10
</td>
<td align="center" width="96">
<img src="https://cdn.jsdelivr.net/gh/devicons/devicon/icons/microsoftsqlserver/microsoftsqlserver-plain.svg" width="48" height="48" alt="SQL Server" />
<br>SQL Server
</td>
<td align="center" width="96">
<img src="https://cdn.jsdelivr.net/gh/devicons/devicon/icons/html5/html5-original.svg" width="48" height="48" alt="HTML5" />
<br>HTML5
</td>
<td align="center" width="96">
<img src="https://cdn.jsdelivr.net/gh/devicons/devicon/icons/css3/css3-original.svg" width="48" height="48" alt="CSS3" />
<br>CSS3
</td>
<td align="center" width="96">
<img src="https://cdn.jsdelivr.net/gh/devicons/devicon/icons/javascript/javascript-original.svg" width="48" height="48" alt="JavaScript" />
<br>JavaScript
</td>
</tr>
</table>

| Layer | Technology |
|-------|------------|
| **Backend API** | ASP.NET Core Web API |
| **Frontend** | ASP.NET Core MVC + Razor Pages |
| **ORM** | Entity Framework Core |
| **Database** | Microsoft SQL Server |
| **Authentication** | ASP.NET Core Identity |
| **API Client** | HttpClient with DI |

---

## 🚀 Getting Started

### Prerequisites
- [.NET 10 SDK](https://dotnet.microsoft.com/download)
- [SQL Server](https://www.microsoft.com/sql-server) (or SQL Server Express)
- [Visual Studio 2022](https://visualstudio.microsoft.com/) or VS Code

### Installation

1. **Clone the repository**
   ```bash
   git clone https://github.com/Omar-Anwar-Dev/Real_Estate.git
   cd Real_Estate
   ```

2. **Update connection strings** in:
   - `DataAccess/DataContext/AppDbContext.cs`
   - `MVC_Project/appsettings.json`

3. **Apply database migrations**
   ```bash
   dotnet ef database update --project DataAccess
   ```

4. **Run the API project**
   ```bash
   dotnet run --project Project_API/API_Project.csproj
   ```
   API will be available at: `http://localhost:5298`

5. **Run the MVC project** (in a separate terminal)
   ```bash
   dotnet run --project MVC_Project/MVC_Project.csproj
   ```
   Website will be available at: `http://localhost:5106`

---

## 📚 API Documentation

Once the API is running, access Swagger UI at: `http://localhost:5298/swagger`

### Available Endpoints

| Controller | Endpoint | Method | Description |
|------------|----------|--------|-------------|
| **City** | `/api/City` | GET | Get all cities |
| **City** | `/api/City/{id}` | GET | Get city by ID |
| **Property** | `/api/Property` | GET | Get all properties |
| **Property** | `/api/Property/{id}` | GET | Get property by ID |
| **Property** | `/api/Property/GetPropertiesWithFilter` | GET | Filter properties |
| **User** | `/api/User/{id}` | GET | Get user by ID |
| **User** | `/api/User/authenticate` | POST | Authenticate user |
| **Inquiry** | `/api/Inquiry` | GET/POST | Manage inquiries |
| **Favorite** | `/api/Favorite/user/{userId}/property/{propertyId}` | POST/DELETE | Manage favorites |

---

## 📁 Project Structure

```
Real_Estate/
├── 📂 DataAccess/          # Data access layer
│   ├── DataContext/        # DbContext and configurations
│   ├── Entities/           # Entity models
│   └── Repositories/       # Repository implementations
│
├── 📂 Services/            # Business logic layer
│   ├── Contracts/          # Service interfaces
│   ├── Services/           # Service implementations
│   └── Mapping/            # AutoMapper profiles
│
├── 📂 Project_API/         # Web API project
│   └── Controllers/        # API controllers
│
├── 📂 MVC_Project/         # MVC frontend project
│   ├── Controllers/        # MVC controllers
│   ├── Views/              # Razor views
│   ├── API_Services/       # API client services
│   └── wwwroot/            # Static files
│
└── 📄 Real_Estate_V4.sln   # Solution file
```

---

## 🏗️ Architecture

The application follows a **Clean Architecture** pattern with separation of concerns:

```
┌─────────────────────────────────────────────────────────┐
│                    Presentation Layer                    │
│         (MVC_Project + Project_API)                      │
├─────────────────────────────────────────────────────────┤
│                    Business Layer                        │
│                     (Services)                           │
├─────────────────────────────────────────────────────────┤
│                   Data Access Layer                      │
│                    (DataAccess)                          │
├─────────────────────────────────────────────────────────┤
│                      Database                            │
│                   (SQL Server)                           │
└─────────────────────────────────────────────────────────┘
```

---

## 👥 Authors

<table>
<tr>
<td align="center">
<a href="https://github.com/Omar-Anwar-Dev">
<img src="https://github.com/Omar-Anwar-Dev.png" width="100px;" alt="Omar Anwar"/><br />
<sub><b>Omar Anwar</b></sub>
</a>
</td>
<td align="center">
<a href="https://github.com/AnasAlamir">
<img src="https://github.com/AnasAlamir.png" width="100px;" alt="Anas Alamir"/><br />
<sub><b>Anas Alamir</b></sub>
</a>
</td>
<td align="center">
<a href="https://github.com/Mo3gz">
<img src="https://github.com/Mo3gz.png" width="100px;" alt="Ayman Ashraf"/><br />
<sub><b>Ayman Ashraf</b></sub>
</a>
</td>
</tr>
</table>

---

## 📄 License

This project is licensed under the MIT License - see the [LICENSE](LICENSE) file for details.

---

<div align="center">

⭐ **Star this repository if you find it helpful!** ⭐

</div>
