             HospitalManagementSystem
A full-stack web-based Hospital Management System developed using ASP.NET Core 8 MVC, SQLite, and Docker.
Project Description
HospitalManagementSystem is a web application designed to manage hospital operations digitally.
It replaces manual record systems with a centralized, efficient solution.
Key Features
•	Patient Management (Add, View, Delete)
•	Doctor Management (Add, View, Availability)
•	Appointment Booking System
•	Dashboard with statistics
•	SQLite auto database creation
•	Docker container support
Architecture
This project follows MVC (Model-View-Controller) pattern:
•	Models → Data & business logic
•	Views → UI (.cshtml pages)
•	Controllers → Request handling
Project Structure
HospitalManagementSystem/
│
├── Controllers/
├── Models/
├── Views/
├── wwwroot/
├── Program.cs
├── Dockerfile
├── docker-compose.yml
└── hms.db
Technologies Used
•	C# (.NET 8)
•	ASP.NET Core MVC
•	SQLite
•	Entity Framework Core
•	Bootstrap 5
•	Docker
How to Run (Without Docker)
Step 1
Open project in Visual Studio
Step 2
Run command:
dotnet run
Step 3
Open browser:
http://localhost:5080
Run Using Docker
Build Image
docker build -t hospitalmanagementsystem .
Run Container
docker run -p 8080:80 hospitalmanagementsystem
Access
http://localhost:8080
Docker Compose
docker-compose up --build
Database
•	Database: SQLite
•	File: hms.db
•	Auto-created on first run
OOP Concepts Used
•	Encapsulation → Models (Patient, Doctor)
•	Inheritance → AppDbContext → DbContext
•	Abstraction → Controllers (IActionResult)
•	Polymorphism → Method behavior (GET/POST)
•	Dependency Injection → Constructor Injection
•	Composition → DbSet relationships
Future Improvements
•	Login system
•	Edit features
•	Search functionality
•	Charts & analytics
•	Cloud deployment

