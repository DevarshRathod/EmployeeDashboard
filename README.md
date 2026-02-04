Employee Dashboard – ASP.NET Core

A full-stack Employee Dashboard application built using ASP.NET Core Web API and
ASP.NET Core MVC. The project demonstrates real-world dashboard features such as
charts, drill-down views, pagination, search, sorting, and PDF export.

This project is designed for learning, interviews, and portfolio showcase.

--------------------------------------------------

FEATURES

- Department summary using Donut Chart (Chart.js)
- Drill-down from department to employee list
- Server-side pagination, search, and sorting
- Export employees data to PDF (QuestPDF)
- Clean UI using Bootstrap
- Configuration-driven API base URL
- Configuration-based CORS setup
- Clean architecture with MediatR and Dapper

--------------------------------------------------

TECH STACK

Backend (API):
- ASP.NET Core Web API
- MediatR (CQRS pattern)
- Dapper
- SQL Server
- QuestPDF

Frontend (UI):
- ASP.NET Core MVC
- JavaScript
- Chart.js
- Bootstrap

--------------------------------------------------

PROJECT STRUCTURE

EmployeeDashboard
|
|-- EmployeeDashboard.Api
|-- EmployeeDashboard.Mvc
|-- EmployeeDashboard.Application
|-- EmployeeDashboard.Domain
|-- EmployeeDashboard.Infrastructure
|
|-- database
|   |-- 01_Create_Tables.sql
|   |-- 02_Seed_Departments.sql
|   |-- 03_Seed_Employees.sql
|   |-- README.txt
|
|-- screenshots
|-- EmployeeDashboard.sln
|-- README.md

--------------------------------------------------

CONFIGURATION

API Base URL (MVC UI):

Defined in MVC appsettings.json:

ApiSettings:
  BaseUrl: https://localhost:7208

This value is injected into JavaScript dynamically. No hardcoded URLs are used.

--------------------------------------------------

CORS CONFIGURATION (API)

Defined in API appsettings.json:

Cors:
  AllowedOrigins:
    - https://localhost:7034

CORS configuration is fully configuration-driven.

--------------------------------------------------

DATABASE CONFIGURATION

Update the connection string in API appsettings.json:

ConnectionStrings:
  DefaultConnection: Server=YOUR_SERVER;
                     Database=EmployeeDashboardDB;
                     Trusted_Connection=True

--------------------------------------------------

REDIS CONFIGURATION (REQUIRED)

This project requires Redis to be running.
If Redis is not available, the API will throw runtime errors.

Update Redis connection string in API appsettings.json:

ConnectionStrings:
  Redis: localhost:6379

Make sure Redis is running before starting the API.

--------------------------------------------------

DATABASE SETUP

Database scripts are available inside the /database folder.

Steps to set up database:
1. Run 01_Create_Tables.sql
2. Run 02_Seed_Departments.sql
3. Run 03_Seed_Employees.sql

This will create departments and 100 dummy employee records.

--------------------------------------------------

IMPORTANT NOTES

- Redis is mandatory for this project
- Start Redis before running the API
- Database and Redis must both be configured correctly

--------------------------------------------------

HOW TO RUN THE PROJECT

1. Clone the repository
2. Configure database connection string
3. Run database scripts
4. Run EmployeeDashboard.Api project
5. Run EmployeeDashboard.Mvc project
6. Open browser at https://localhost:7034

--------------------------------------------------

PDF EXPORT

- Employees can be exported to PDF
- Implemented using QuestPDF
- Clean table layout with collapsed-style borders
- Salary and dates are formatted properly

--------------------------------------------------

NOTES

- This project uses Dapper (no Entity Framework)
- Designed to demonstrate real-world dashboard patterns

--------------------------------------------------

AUTHOR

Devarsh Rathod
Software Developer

--------------------------------------------------
