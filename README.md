#  Hospital Management System (HMS)

> **ASP.NET Core 8 MVC | SQLite | Entity Framework Core | Docker**
> 
> Open-Ended Lab Project 

---

##  Project Overview

A web-based **Hospital Management System** built with ASP.NET Core 8 MVC that automates patient registration, doctor management, and appointment scheduling. Replaces manual, paper-based hospital workflows with a centralized digital solution.

---

##  Quick Start

### Option 1 — Normal Run (dotnet)
```bash
# 1. Clone or extract the project
cd HospitalManagementSystem

# 2. Install dependencies
dotnet restore

# 3. Run the application
dotnet run

# 4. Open in browser
# http://localhost:5080
# https://localhost:7263
```
>`hms.db` file automatically created on first run — no migration commands needed!**

---

### Option 2 — Docker (Single Container)
```bash
# Build image
docker build -t hms-app .

# Run container
docker run -p 8080:80 hms-app

# Open browser
# http://localhost:8080
```

---

### Option 3 — Docker Compose (Recommended)
```bash
# Build and run
docker-compose up --build

# Stop
docker-compose down

# Open browser
# http://localhost:8080
```

---

## 📁 Project Structure

```
HospitalManagementSystem/
├── Controllers/
│   ├── HomeController.cs          ← Dashboard (stats + recent records)
│   ├── PatientController.cs       ← Patient CRUD operations
│   ├── DoctorController.cs        ← Doctor CRUD operations
│   └── AppointmentController.cs   ← Appointment CRUD operations
│
├── Models/
│   ├── Patient.cs                 ← Patient entity (OOP: Encapsulation)
│   ├── Doctor.cs                  ← Doctor entity (OOP: Encapsulation)
│   ├── Appointment.cs             ← Appointment entity
│   └── AppDbContext.cs            ← EF Core DbContext + Seed data (Inheritance)
│
├── Views/
│   ├── Home/
│   │   └── Index.cshtml           ← Dashboard view
│   ├── Patient/
│   │   ├── Index.cshtml           ← Patient list table
│   │   ├── Create.cshtml          ← Add patient form
│   │   └── Delete.cshtml          ← Delete confirmation
│   ├── Doctor/
│   │   ├── Index.cshtml           ← Doctor card grid
│   │   ├── Create.cshtml          ← Add doctor form
│   │   └── Delete.cshtml          ← Delete confirmation
│   ├── Appointment/
│   │   ├── Index.cshtml           ← Appointments table
│   │   ├── Create.cshtml          ← Book appointment form
│   │   └── Delete.cshtml          ← Cancel confirmation
│   └── Shared/
│       └── _Layout.cshtml         ← Master layout (Navbar + Footer)
│
├── wwwroot/
│   └── css/site.css               ← Custom professional CSS
│
├── Program.cs                     ← App entry point + auto DB creation
├── appsettings.json               ← App configuration
├── HospitalManagementSystem.csproj
├── Dockerfile                     ← Multi-stage Docker build
├── docker-compose.yml             ← Container orchestration
└── hms.db                         ← SQLite database (auto-generated)
```

---

## 🏗️ Architecture

```
┌─────────────────────────────────────────────────────┐
│                   BROWSER / CLIENT                   │
└───────────────────────┬─────────────────────────────┘
                        │ HTTP Request
┌───────────────────────▼─────────────────────────────┐
│              ASP.NET Core MVC Application            │
│                                                      │
│  ┌──────────────┐  ┌──────────────┐  ┌───────────┐  │
│  │   MODELS     │  │ CONTROLLERS  │  │   VIEWS   │  │
│  │              │◄─┤              ├─►│           │  │
│  │ Patient.cs   │  │ PatientCtrl  │  │ .cshtml   │  │
│  │ Doctor.cs    │  │ DoctorCtrl   │  │ Razor     │  │
│  │ Appointment  │  │ ApptCtrl     │  │ Bootstrap │  │
│  │ AppDbContext │  │ HomeCtrl     │  │           │  │
│  └──────┬───────┘  └──────────────┘  └───────────┘  │
│         │                                            │
│  ┌──────▼───────────────────────────────────────┐   │
│  │      Entity Framework Core (ORM)             │   │
│  └──────┬───────────────────────────────────────┘   │
│         │                                            │
│  ┌──────▼───────┐                                   │
│  │  hms.db      │  ← SQLite Database (auto-created) │
│  │  (SQLite)    │                                   │
│  └──────────────┘                                   │
└─────────────────────────────────────────────────────┘
```

---

## 🧬 OOP Concepts Used

| Concept | Where Applied |
|---|---|
| **Encapsulation** | `Patient`, `Doctor`, `Appointment` classes with private data + public properties |
| **Inheritance** | `PatientController : Controller`, `AppDbContext : DbContext` |
| **Polymorphism** | `IActionResult` — returns `View()`, `RedirectToAction()`, or other types at runtime |
| **Abstraction** | `AppDbContext` abstracts database; Controllers hide business logic from Views |
| **Dependency Injection** | `AppDbContext` injected via constructor in all controllers |

---

##  Database

- **Type:** SQLite (serverless, file-based)
- **File:** `hms.db` (auto-created on first run)
- **ORM:** Entity Framework Core 8.0
- **No migration commands needed** — `db.Database.EnsureCreated()` in `Program.cs`

### Tables

| Table | Columns |
|---|---|
| `Patients` | Id, Name, Age, Gender, Disease, Phone, Address, AdmissionDate |
| `Doctors` | Id, Name, Specialization, Phone, Email, Qualification, IsAvailable |
| `Appointments` | Id, PatientName, DoctorName, Date, Reason, Status |

### Seed Data
3 default doctors are pre-loaded automatically:
- Dr. Ahmed Raza — Cardiologist
- Dr. Sara Qureshi — Neurologist  
- Dr. Imran Shah — Pediatrician

---

## 🐳 Docker

### Dockerfile (Multi-Stage)
```dockerfile
# Build Stage
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src
COPY . .
RUN dotnet publish -c Release -o /app/publish

# Runtime Stage (smaller image)
FROM mcr.microsoft.com/dotnet/aspnet:8.0
WORKDIR /app
COPY --from=build /app/publish .
EXPOSE 80
ENTRYPOINT ["dotnet", "HospitalManagementSystem.dll"]
```

### Docker Commands
```bash
docker build -t hms-app .              # Build image
docker run -p 8080:80 hms-app          # Run container
docker-compose up --build              # Run with compose
docker-compose down                    # Stop
docker ps                              # List containers
docker logs hms-hospital-app           # View logs
```

---

##  Features

- **Dashboard** — Real-time stats (patients, doctors, appointments count) + recent records
- **Patient Management** — Register, view all, delete with confirmation page
- **Doctor Directory** — Card-based layout with specialization, availability status
- **Appointment Booking** — Patient/Doctor dropdowns, date picker, status tracking
- **Auto Database** — SQLite hms.db created automatically, no setup required
- **TempData Alerts** — Success/error messages after every operation
- **Delete Confirmation** — Confirmation page showing record details before deletion
- **Responsive Design** — Works on desktop and mobile browsers
- **Docker Ready** — Single container + Docker Compose support

---

## 🛠️ Tech Stack

| Technology | Version |
|---|---|
| ASP.NET Core MVC | .NET 8.0 |
| C# | 12 |
| Entity Framework Core | 8.0.0 |
| SQLite | via EF Core |
| Bootstrap | 5.3.2 |
| Font Awesome | 6.5.0 |
| Docker | Latest |

---

## ❗ Troubleshooting

### SQLite Exception (no such column)
```bash
# Delete old database and restart
del hms.db        # Windows
rm hms.db         # Mac/Linux
dotnet run        # New DB will be created


### Port already in use
```bash
# Change port in launchSettings.json or use:
dotnet run --urls "http://localhost:5090"


### Docker build fails
```bash
# Make sure you are in the project folder (where Dockerfile is)
cd HospitalManagementSystem
docker build -t hms-app .


---

*Hospital Management System — Open-Ended Lab Project | ASP.NET Core 8 | SQLite | Docker*
